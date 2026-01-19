import { useState, useEffect } from 'react';
import { useAuth } from '../contexts/AuthContext';
import { reservationService } from '../services/api';
import api from '../services/api';
import './ProfilePage.css';

function ProfilePage() {
  const { user } = useAuth();
  const [reservations, setReservations] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [downloading, setDownloading] = useState(false);

  useEffect(() => {
    loadReservations();
  }, []);

  const loadReservations = async () => {
    try {
      setLoading(true);
      const response = await reservationService.getMyReservations();
      setReservations(response.data);
    } catch (err) {
      setError('Erreur lors du chargement des réservations');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleCancelReservation = async (reservationId) => {
    if (!window.confirm('Êtes-vous sûr de vouloir annuler cette réservation ?')) {
      return;
    }

    try {
      await reservationService.cancel(reservationId);
      alert('Réservation annulée avec succès');
      loadReservations();
    } catch (err) {
      alert(err.response?.data?.message || 'Erreur lors de l\'annulation');
    }
  };

  const handleDownloadTickets = async (reservation) => {
    try {
      setDownloading(true);

      // Récupérer la liste des tickets pour cette réservation
      const ticketsResponse = await api.get(`/Tickets/reservation/${reservation.id}`);
      const tickets = ticketsResponse.data;

      if (!tickets || tickets.length === 0) {
        alert('Aucun billet trouvé pour cette réservation');
        return;
      }

      // Télécharger le PDF pour chaque ticket
      for (const ticket of tickets) {
        try {
          const pdfResponse = await api.get(`/Tickets/${ticket.id}/pdf`, {
            responseType: 'blob'
          });

          // Créer un lien de téléchargement
          const blob = new Blob([pdfResponse.data], { type: 'application/pdf' });
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `Billet_${reservation.eventName.replace(/[^a-z0-9]/gi, '_')}_Siege_${ticket.seatNumber}.pdf`;
          document.body.appendChild(link);
          link.click();
          document.body.removeChild(link);
          window.URL.revokeObjectURL(url);

          // Petit délai entre chaque téléchargement
          await new Promise(resolve => setTimeout(resolve, 500));
        } catch (err) {
          console.error(`Erreur téléchargement ticket ${ticket.id}:`, err);
        }
      }

      alert(`${tickets.length} billet(s) téléchargé(s) avec succès !`);
    } catch (err) {
      console.error('Erreur téléchargement:', err);
      alert('Erreur lors du téléchargement des billets. Assurez-vous que le paiement a été effectué.');
    } finally {
      setDownloading(false);
    }
  };

  const getStatusBadge = (status) => {
    const badges = {
      0: { text: 'En attente', class: 'status-pending' },
      1: { text: 'Payée', class: 'status-paid' },
      2: { text: 'Annulée', class: 'status-cancelled' },
      3: { text: 'Expirée', class: 'status-expired' },
    };
    return badges[status] || badges[0];
  };

  if (loading) return <div className="loading">Chargement...</div>;

  return (
    <div className="profile-page">
      <div className="profile-container">
        <div className="profile-header">
          <h1>👤 Mon Profil</h1>
          <div className="user-info">
            <p><strong>Nom :</strong> {user.firstName} {user.lastName}</p>
            <p><strong>Email :</strong> {user.email}</p>
            <p><strong>Rôle :</strong> {['Client', 'Organisateur', 'Admin'][user.role]}</p>
          </div>
        </div>

        <div className="reservations-section">
          <h2>🎫 Mes Réservations</h2>

          {error && <div className="error-message">{error}</div>}

          {reservations.length === 0 ? (
            <div className="no-reservations">
              <p>Vous n'avez pas encore de réservations</p>
            </div>
          ) : (
            <div className="reservations-list">
              {reservations.map((reservation) => {
                const statusBadge = getStatusBadge(reservation.status);

                return (
                  <div key={reservation.id} className="reservation-card">
                    <div className="reservation-header-card">
                      <h3>{reservation.eventName}</h3>
                      <span className={`status-badge ${statusBadge.class}`}>
                        {statusBadge.text}
                      </span>
                    </div>

                    <div className="reservation-details">
                      <p>📅 {new Date(reservation.eventDate).toLocaleDateString('fr-FR', {
                        day: 'numeric',
                        month: 'long',
                        year: 'numeric',
                        hour: '2-digit',
                        minute: '2-digit'
                      })}</p>
                      <p>📍 {reservation.stadiumName}</p>
                      <p>🎫 {reservation.seats.length} place(s)</p>
                      <p>💰 {reservation.totalAmount}€</p>
                      <p><strong>Code :</strong> {reservation.reservationCode}</p>
                    </div>

                    <div className="seats-info">
                      <strong>Places :</strong>
                      {reservation.seats.map((seat, index) => (
                        <span key={seat.seatId} className="seat-tag">
                          Siège {seat.seatNumber} (Rangée {seat.row})
                        </span>
                      ))}
                    </div>

                    <div className="reservation-actions">
                      {reservation.status === 0 && (
                        <>
                          <button
                            onClick={() => handleCancelReservation(reservation.id)}
                            className="btn-cancel"
                          >
                            Annuler
                          </button>
                          <p className="expires-info">
                            Expire le {new Date(reservation.expiresAt).toLocaleTimeString('fr-FR')}
                          </p>
                        </>
                      )}

                      {reservation.status === 1 && (
                        <button 
                          onClick={() => handleDownloadTickets(reservation)}
                          className="btn-download"
                          disabled={downloading}
                        >
                          {downloading ? '⏳ Téléchargement...' : '📥 Télécharger les billets'}
                        </button>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export default ProfilePage;