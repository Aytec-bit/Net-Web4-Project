import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { eventService, seatService } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './EventDetailPage.css';

function EventDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();

  const [event, setEvent] = useState(null);
  const [seatAvailability, setSeatAvailability] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadEventDetails();
  }, [id]);

  const loadEventDetails = async () => {
    try {
      setLoading(true);
      const [eventRes, seatsRes] = await Promise.all([
        eventService.getById(id),
        seatService.getAvailability(id),
      ]);

      setEvent(eventRes.data);
      setSeatAvailability(seatsRes.data);
    } catch (err) {
      setError('Erreur lors du chargement de l\'événement');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleReserve = () => {
    if (!isAuthenticated) {
      navigate('/login');
      return;
    }
    navigate(`/reservation/${id}`);
  };

  const getCategoryEmoji = (category) => {
    const emojis = {
      'Football': '⚽',
      'Basketball': '🏀',
      'Tennis': '🎾',
      'Rugby': '🏉',
      'Concert': '🎵',
      'Théâtre': '🎭',
      'Comédie': '😂',
      'Festival': '🎪',
      'Conférence': '🎤',
      'Sport': '🏆',
      'Autre': '🎫'
    };
    return emojis[category] || '🎫';
  };

  if (loading) return <div className="loading">Chargement...</div>;
  if (error) return <div className="error">{error}</div>;
  if (!event) return <div>Événement non trouvé</div>;

  return (
    <div className="event-detail-page">
      <div className="event-header">
        {/* ✅ Emoji au lieu de l'image - garde le même style */}
        <div className="event-image-large">
          <div className="event-placeholder-large">{getCategoryEmoji(event.category)}</div>
        </div>

        <div className="event-main-info">
          <h1>{event.name}</h1>
          <p className="event-category-large">{event.category}</p>

          <div className="event-details">
            <div className="detail-item">
              <span className="icon">📅</span>
              <div>
                <strong>Date</strong>
                <p>{new Date(event.eventDate).toLocaleDateString('fr-FR', {
                  weekday: 'long',
                  day: 'numeric',
                  month: 'long',
                  year: 'numeric',
                  hour: '2-digit',
                  minute: '2-digit'
                })}</p>
              </div>
            </div>

            <div className="detail-item">
              <span className="icon">📍</span>
              <div>
                <strong>Lieu</strong>
                <p>{event.stadium?.name || event.stadiumName}</p>
                <p className="secondary">{event.stadium?.city}</p>
              </div>
            </div>

            <div className="detail-item">
              <span className="icon">🎫</span>
              <div>
                <strong>Disponibilité</strong>
                <p>{event.availableSeats || 0} / {event.totalSeats || 0} places</p>
              </div>
            </div>
          </div>

          <p className="event-description">{event.description}</p>

          <button onClick={handleReserve} className="btn-reserve-large">
            🎫 Réserver mes places
          </button>
        </div>
      </div>

      {/* ✅ GARDE TOUT LE RESTE - Zones tarifaires */}
      {seatAvailability && (
        <div className="seat-zones">
          <h2>Zones tarifaires</h2>
          <div className="zones-grid">
            {Object.values(seatAvailability.sections || {}).map((section) => (
              section.priceZones.map((zone) => (
                <div key={zone.priceZoneId} className="zone-card">
                  <div
                    className="zone-color"
                    style={{ backgroundColor: zone.colorCode }}
                  ></div>
                  <div className="zone-info">
                    <h3>{zone.name}</h3>
                    <p className="zone-price">{zone.price}€</p>
                    <p className="zone-availability">
                      {zone.availableSeats} / {zone.totalSeats} places disponibles
                    </p>
                  </div>
                </div>
              ))
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

export default EventDetailPage;