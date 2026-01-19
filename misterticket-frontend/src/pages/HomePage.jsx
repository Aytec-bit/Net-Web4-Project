import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { eventService } from '../services/api';
import './HomePage.css';

function HomePage() {
  const [events, setEvents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadEvents();
  }, []);

  const loadEvents = async () => {
    try {
      setLoading(true);
      const response = await eventService.getAll();
      setEvents(response.data);
    } catch (err) {
      setError('Erreur lors du chargement des événements');
      console.error(err);
    } finally {
      setLoading(false);
    }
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
      'Autre': '🎫'
    };
    return emojis[category] || '🎫';
  };

  if (loading) return <div className="loading">Chargement...</div>;
  if (error) return <div className="error">{error}</div>;

  return (
    <div className="home-page">
      <div className="hero">
        <h1>🎫 Bienvenue sur MisterTicket</h1>
        <p>Réservez vos places pour les meilleurs événements !</p>
      </div>

      <div className="events-container">
        <h2>Événements à venir</h2>
        <div className="events-grid">
          {events.map((event) => (
            <Link to={`/events/${event.id}`} key={event.id} className="event-card">
              {/* ✅ Pas d'image, juste un grand emoji */}
              <div className="event-icon">
                <span className="category-emoji">{getCategoryEmoji(event.category)}</span>
              </div>
              <div className="event-info">
                <h3>{event.name}</h3>
                <p className="event-category">{event.category}</p>
                <p className="event-date">
                  📅 {new Date(event.eventDate).toLocaleDateString('fr-FR', {
                    day: 'numeric',
                    month: 'long',
                    year: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit'
                  })}
                </p>
                <p className="event-location">📍 {event.stadiumName}</p>
                <button className="btn-reserve">Réserver</button>
              </div>
            </Link>
          ))}
        </div>

        {events.length === 0 && (
          <div className="no-events">
            <p>Aucun événement disponible pour le moment</p>
          </div>
        )}
      </div>
    </div>
  );
}

export default HomePage;