using Microsoft.EntityFrameworkCore;
using QRCoder;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Entities;
using MisterTicket.Infrastructure.Data;

namespace MisterTicket.Infrastructure.Services;

public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;

    public TicketService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GenerateTicketsForReservationAsync(int reservationId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.Event)
            .ThenInclude(e => e.Stadium)
            .Include(r => r.ReservationSeats)
            .ThenInclude(rs => rs.Seat)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
            throw new InvalidOperationException("Réservation non trouvée");

        var tickets = new List<Ticket>();

        foreach (var reservationSeat in reservation.ReservationSeats)
        {
            var ticketCode = GenerateTicketCode(reservation.Id, reservationSeat.SeatId);
            var qrData = GenerateQRData(ticketCode, reservation, reservationSeat.Seat);
            var qrImage = GenerateQRCode(qrData);
            var pdfDocument = GenerateTicketPdf(reservation, reservationSeat.Seat, ticketCode, qrImage);

            var ticket = new Ticket
            {
                ReservationId = reservation.Id,
                SeatId = reservationSeat.SeatId,
                TicketCode = ticketCode,
                QRCodeData = qrData,
                QRCodeImage = qrImage,
                PdfDocument = pdfDocument,
                GeneratedAt = DateTime.UtcNow,
                IsUsed = false
            };

            _context.Tickets.Add(ticket);
            tickets.Add(ticket);
        }

        await _context.SaveChangesAsync();

        return tickets;
    }

    public async Task<Ticket?> GetTicketByCodeAsync(string ticketCode)
    {
        return await _context.Tickets
            .Include(t => t.Reservation)
            .ThenInclude(r => r.Event)
            .Include(t => t.Seat)
            .FirstOrDefaultAsync(t => t.TicketCode == ticketCode);
    }

    public async Task<byte[]> GenerateTicketPdfAsync(int ticketId)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Reservation)
            .ThenInclude(r => r.Event)
            .ThenInclude(e => e.Stadium)
            .Include(t => t.Seat)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
            throw new InvalidOperationException("Billet non trouvé");

        return ticket.PdfDocument ?? throw new InvalidOperationException("PDF non généré");
    }

    public async Task<bool> ValidateAndUseTicketAsync(string ticketCode)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Reservation)
            .ThenInclude(r => r.Event)
            .FirstOrDefaultAsync(t => t.TicketCode == ticketCode);

        if (ticket == null)
            return false;

        if (ticket.IsUsed)
            throw new InvalidOperationException("Ce billet a déjà été utilisé");

        if (ticket.Reservation.Event.EventDate < DateTime.UtcNow.AddHours(-2))
            throw new InvalidOperationException("Cet événement est terminé");

        ticket.IsUsed = true;
        ticket.UsedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private static string GenerateTicketCode(int reservationId, int seatId)
    {
        var random = Guid.NewGuid().ToString()[..6].ToUpper();
        return $"TKT-{reservationId:D6}-{seatId:D4}-{random}";
    }

    private static string GenerateQRData(string ticketCode, Reservation reservation, Seat seat)
    {
        return $"{ticketCode}|{reservation.Event.Name}|{reservation.Event.EventDate:yyyy-MM-dd HH:mm}|{seat.SeatNumber}|{seat.Row}|{seat.Section}";
    }

    private static byte[] GenerateQRCode(string data)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(20);
    }

    private static byte[] GenerateTicketPdf(Reservation reservation, Seat seat, string ticketCode, byte[] qrImage)
    {
        using var memoryStream = new MemoryStream();
        var document = new Document(PageSize.A4, 50, 50, 50, 50);
        var writer = PdfWriter.GetInstance(document, memoryStream);

        document.Open();

        // Titre
        var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 24, new BaseColor(0, 0, 0));
        var title = new Paragraph("MisterTicket - Billet Électronique", titleFont)
        {
            Alignment = Element.ALIGN_CENTER,
            SpacingAfter = 20
        };
        document.Add(title);

        // Ligne de séparation
        var line = new Paragraph("_______________________________________")
        {
            Alignment = Element.ALIGN_CENTER,
            SpacingAfter = 20
        };
        document.Add(line);

        // Informations de l'événement
        var eventFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
        var eventName = new Paragraph(reservation.Event.Name, eventFont)
        {
            Alignment = Element.ALIGN_CENTER,
            SpacingAfter = 10
        };
        document.Add(eventName);

        var detailFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

        document.Add(new Paragraph($"Date: {reservation.Event.EventDate:dddd, dd MMMM yyyy à HH:mm}", detailFont)
        { SpacingAfter = 5 });
        document.Add(new Paragraph($"Lieu: {reservation.Event.Stadium.Name}", detailFont)
        { SpacingAfter = 5 });
        document.Add(new Paragraph($"Adresse: {reservation.Event.Stadium.Address}, {reservation.Event.Stadium.City}", detailFont)
        { SpacingAfter = 20 });

        // Informations du siège
        var seatFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
        document.Add(new Paragraph("Informations du siège", seatFont) { SpacingAfter = 10 });

        document.Add(new Paragraph($"Section: {seat.Section}", detailFont) { SpacingAfter = 5 });
        document.Add(new Paragraph($"Rangée: {seat.Row}", detailFont) { SpacingAfter = 5 });
        document.Add(new Paragraph($"Siège: {seat.SeatNumber}", detailFont) { SpacingAfter = 20 });

        // QR Code
        var qrCodeImage = Image.GetInstance(qrImage);
        qrCodeImage.ScaleToFit(200f, 200f);
        qrCodeImage.Alignment = Element.ALIGN_CENTER;
        document.Add(qrCodeImage);

        // Code du billet
        var codeFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
        var codePara = new Paragraph($"Code: {ticketCode}", codeFont)
        {
            Alignment = Element.ALIGN_CENTER,
            SpacingBefore = 10,
            SpacingAfter = 20
        };
        document.Add(codePara);

        // Informations supplémentaires
        var infoFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, new BaseColor(128, 128, 128));
        document.Add(new Paragraph($"Réservation: {reservation.ReservationCode}", infoFont)
        { SpacingAfter = 5 });
        document.Add(new Paragraph($"Client: {reservation.User.FirstName} {reservation.User.LastName}", infoFont)
        { SpacingAfter = 5 });
        document.Add(new Paragraph($"Généré le: {DateTime.UtcNow:dd/MM/yyyy HH:mm}", infoFont)
        { SpacingAfter = 20 });

        // Avertissement
        var warningFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, new BaseColor(255, 0, 0));
        var warning = new Paragraph(
            "Ce billet est personnel et non transférable. Veuillez le présenter à l'entrée avec une pièce d'identité.",
            warningFont)
        {
            Alignment = Element.ALIGN_CENTER
        };
        document.Add(warning);

        document.Close();
        writer.Close();

        return memoryStream.ToArray();
    }
}