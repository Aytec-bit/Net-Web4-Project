namespace MisterTicket.Application.DTOs.Stadium;

public class StadiumDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public List<PriceZoneDto> PriceZones { get; set; } = new();
}

public class PriceZoneDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorCode { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public string? Description { get; set; }
}

public class CreateStadiumDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public List<CreatePriceZoneDto> PriceZones { get; set; } = new();
}

public class CreatePriceZoneDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorCode { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public string? Description { get; set; }
}
