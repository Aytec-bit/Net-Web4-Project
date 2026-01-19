import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { eventService } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './EventList.css';

const EventList = () => {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [events, setEvents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Vérifier si l'utilisateur est admin ou organisateur
  const isAdmin = user?.role === 2;
  const isOrganizer = user?.role === 1;

  if (!user || (!isAdmin && !isOrganizer)) {
    return (
      <div className="event-list">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être administrateur ou organisateur pour accéder à cette page.</p>
        </div>
      </div>
    );
  }

  useEffect(() => {
    loadEvents();
  }, []);

  const loadEvents = async () => {
    try {
      setLoading(true);
      console.log('🔍 Chargement des événements...');
      console.log('👤 User:', user);
      console.log('🎯 isAdmin:', isAdmin, 'isOrganizer:', isOrganizer);
      
      const response = isAdmin
        ? await eventService.getAll()
        : await eventService.getMyEvents();
      
      console.log('📊 Événements reçus:', response.data);
      setEvents(response.data);
    } catch (err) {
      console.error('❌ Erreur:', err);
      setError('Erreur lors du chargement des événements');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id, name) => {
    if (!window.confirm(`Êtes-vous sûr de vouloir supprimer l'événement "${name}" ?`)) {
      return;
    }

    try {
      await eventService.delete(id);
      setEvents(events.filter(e => e.id !== id));
      alert('Événement supprimé avec succès !');
    } catch (err) {
      console.error('❌ Erreur suppression:', err);
      alert(err.response?.data?.message || 'Erreur lors de la suppression');
    }
  };

  const formatDate = (dateString) => {
    if (!dateString) return 'Date non définie';
    const date = new Date(dateString);
    if (isNaN(date.getTime())) return 'Date invalide';
    return new Intl.DateTimeFormat('fr-FR', {
      dateStyle: 'long',
      timeStyle: 'short'
    }).format(date);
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

  if (loading) {
    return (
      <div className="event-list">
        <div className="loading">Chargement des événements...</div>
      </div>
    );
  }

  return (
    <div className="event-list">
      <div className="list-header">
        <h1>🎫 {isAdmin ? 'Gestion des Événements' : 'Mes Événements'}</h1>
        <Link to="/admin/events/create" className="btn-create">
          + Créer un Événement
        </Link>
      </div>

      {error && <div className="error-message">{error}</div>}

      {events.length === 0 ? (
        <div className="empty-state">
          <p>Aucun événement enregistré</p>
          <Link to="/admin/events/create" className="btn-create">
            Créer le premier événement
          </Link>
        </div>
      ) : (
        <div className="events-grid">
          {events.map(event => (
            <div key={event.id} className="event-card">
              {/* ✅ Pas d'image, juste un badge avec emoji */}
              <div className="event-header">
                <span className="category-icon">{getCategoryEmoji(event.category)}</span>
                <span className="category-badge">{event.category}</span>
              </div>

              <div className="event-content">
                <h3>{event.name}</h3>

                <div className="event-info">
                  <p className="event-date">
                    📅 {formatDate(event.eventDate)}
                  </p>
                  <p className="event-stadium">
                    🏟️ {event.stadiumName || 'Stade non défini'}
                  </p>
                  {event.description && (
                    <p className="event-description">{event.description}</p>
                  )}
                </div>

                <div className="event-stats">
                  <div className="stat">
                    <span className="stat-label">Organisateur</span>
                    <span className="stat-value">
                      {event.organizerName || 'N/A'}
                    </span>
                  </div>
                  {event.totalSeats > 0 && (
                    <div className="stat">
                      <span className="stat-label">Places</span>
                      <span className="stat-value">
                        {event.availableSeats} / {event.totalSeats}
                      </span>
                    </div>
                  )}
                </div>

                <div className="event-actions">
                  <button
                    onClick={() => navigate(`/events/${event.id}`)}
                    className="btn-view"
                  >
                    👁️ Voir
                  </button>
                  <button
                    onClick={() => navigate(`/admin/events/edit/${event.id}`)}
                    className="btn-edit"
                  >
                    ✏️ Modifier
                  </button>
                  <button
                    onClick={() => handleDelete(event.id, event.name)}
                    className="btn-delete"
                  >
                    🗑️ Supprimer
                  </button>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}

      <div className="back-link">
        <Link to={isAdmin ? "/admin" : "/organizer"}>← Retour au tableau de bord</Link>
      </div>
    </div>
  );
};

export default EventList;