import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { eventService, seatService, reservationService } from '../services/api';
import './ReservationPage.css';

function ReservationPage() {
  const { eventId } = useParams();
  const navigate = useNavigate();

  const [event, setEvent] = useState(null);
  const [seats, setSeats] = useState([]);
  const [selectedSeats, setSelectedSeats] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [reserving, setReserving] = useState(false);

  useEffect(() => {
    loadData();
  }, [eventId]);

  const loadData = async () => {
    try {
      setLoading(true);
      const [eventRes, seatsRes] = await Promise.all([
        eventService.getById(eventId),
        seatService.getAvailability(eventId),
      ]);

      setEvent(eventRes.data);
      setSeats(seatsRes.data.seats || []);
      
      console.log('🎨 Données des sièges:', seatsRes.data.seats.slice(0, 3)); // Debug
    } catch (err) {
      setError('Erreur lors du chargement des données');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const toggleSeat = (seat) => {
    if (seat.status !== 0) return; // Seulement les sièges disponibles

    const isSelected = selectedSeats.find((s) => s.id === seat.id);

    if (isSelected) {
      setSelectedSeats(selectedSeats.filter((s) => s.id !== seat.id));
    } else {
      setSelectedSeats([...selectedSeats, seat]);
    }
  };

  // Fonction pour obtenir la classe CSS selon le statut
  const getSeatClass = (seat) => {
    const baseClass = 'seat';
    
    if (selectedSeats.find((s) => s.id === seat.id)) {
      return `${baseClass} selected`;
    }
    
    if (seat.status === 0) {
      return `${baseClass} available`;
    }
    
    if (seat.status === 1) {
      return `${baseClass} temporary-reserved`;
    }
    
    if (seat.status === 2) {
      return `${baseClass} reserved`;
    }
    
    return `${baseClass} blocked`;
  };

  // ✅ Fonction pour obtenir la couleur de fond du siège selon sa zone
  const getSeatStyle = (seat) => {
    // Si le siège est sélectionné, on garde la couleur de sélection (CSS)
    if (selectedSeats.find((s) => s.id === seat.id)) {
      return {};
    }
    
    // ✅ Si le siège est disponible, utiliser la couleur de la zone (colorCode, pas priceZoneColor)
    if (seat.status === 0 && seat.colorCode) {
      return {
        backgroundColor: seat.colorCode,
        borderColor: seat.colorCode
      };
    }
    
    // Sinon, laisser le CSS gérer (réservé, temporaire, etc.)
    return {};
  };

  const getTotalPrice = () => {
    return selectedSeats.reduce((sum, seat) => sum + seat.price, 0).toFixed(2);
  };

  const handleReserve = async () => {
    if (selectedSeats.length === 0) {
      alert('Veuillez sélectionner au moins un siège');
      return;
    }

    setReserving(true);
    setError(null);

    try {
      // D'abord réserver temporairement les sièges
      await seatService.temporaryReserve(selectedSeats.map((s) => s.id));

      // Puis créer la réservation
      const response = await reservationService.create({
        eventId: parseInt(eventId),
        seatIds: selectedSeats.map((s) => s.id),
      });

      // Rediriger vers la page de paiement
      navigate(`/payment/${response.data.id}`);
    } catch (err) {
      setError(err.response?.data?.message || 'Erreur lors de la réservation');
    } finally {
      setReserving(false);
    }
  };

  if (loading) return <div className="loading">Chargement...</div>;
  if (error) return <div className="error">{error}</div>;

  // Grouper les sièges par zone tarifaire (VIP, Tribune, etc.)
  const seatsByZone = seats.reduce((acc, seat) => {
    const zoneName = seat.priceZoneName || `Section ${seat.section}`;
    if (!acc[zoneName]) acc[zoneName] = [];
    acc[zoneName].push(seat);
    return acc;
  }, {});
  return (
    <div className="reservation-page">
      <div className="reservation-header">
        <h1>Réservation pour {event?.name}</h1>
        <p>📅 {new Date(event?.eventDate).toLocaleDateString('fr-FR')}</p>
      </div>

      <div className="reservation-container">
        <div className="seat-map">
          <h2>Sélectionnez vos places</h2>

          <div className="legend">
            <div className="legend-item">
              <div className="seat available" style={{ backgroundColor: '#10b981' }}></div>
              <span>Disponible</span>
            </div>
            <div className="legend-item">
              <div className="seat selected"></div>
              <span>Sélectionné</span>
            </div>
            <div className="legend-item">
              <div className="seat reserved"></div>
              <span>Réservé</span>
            </div>
          </div>

          <div className="sections">
            {Object.entries(seatsByZone).map(([zoneName, zoneSeats]) => (
              <div key={zoneName} className="section">
                <h3>🎫 {zoneName}</h3>
                <div className="seats-grid">
                  {zoneSeats.map((seat) => (
                    <div
                      key={seat.id}
                      className={getSeatClass(seat)}
                      style={getSeatStyle(seat)} // ✅ Appliquer la couleur de la zone
                      onClick={() => toggleSeat(seat)}
                      title={`${seat.priceZoneName} - Siège ${seat.seatNumber} - Rangée ${seat.row} - ${seat.price}€`}
                    >
                      {seat.seatNumber}
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>
        </div>

        <div className="reservation-summary">
          <h2>Récapitulatif</h2>

          {selectedSeats.length === 0 ? (
            <p className="no-selection">Aucun siège sélectionné</p>
          ) : (
            <>
              <div className="selected-seats-list">
                {selectedSeats.map((seat) => (
                  <div key={seat.id} className="selected-seat-item">
                    <div>
                      <strong>Siège {seat.seatNumber}</strong>
                      <p>Rangée {seat.row} - Section {seat.section}</p>
                      <p className="zone-name">{seat.priceZoneName}</p>
                    </div>
                    <div className="seat-price">{seat.price}€</div>
                  </div>
                ))}
              </div>

              <div className="total">
                <strong>Total</strong>
                <strong className="total-price">{getTotalPrice()}€</strong>
              </div>

              <button
                onClick={handleReserve}
                disabled={reserving}
                className="btn-confirm"
              >
                {reserving ? 'Réservation...' : 'Confirmer la réservation'}
              </button>

              <p className="reservation-note">
                ⏰ Vous aurez 15 minutes pour finaliser votre paiement
              </p>
            </>
          )}
        </div>
      </div>
    </div>
  );
}

export default ReservationPage;