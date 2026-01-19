import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import { eventService, stadiumService } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './CreateEvent.css';

const EditEvent = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { user } = useAuth();
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [loadingData, setLoadingData] = useState(true);
  const [stadiums, setStadiums] = useState([]);

  const [formData, setFormData] = useState({
    title: '',
    description: '',
    category: 'Football',
    date: '',
    doorsOpenTime: '',
    stadiumId: '',
  });

  // Vérifier si l'utilisateur est admin ou organisateur
  if (!user || (user.role !== 2 && user.role !== 1)) {
    return (
      <div className="create-event">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être administrateur ou organisateur pour accéder à cette page.</p>
        </div>
      </div>
    );
  }

  useEffect(() => {
    loadStadiums();
    loadEvent();
  }, [id]);

  const loadStadiums = async () => {
    try {
      const response = await stadiumService.getAll();
      setStadiums(response.data);
    } catch (err) {
      setError('Erreur lors du chargement des stades');
    }
  };

  const loadEvent = async () => {
    try {
      setLoadingData(true);
      const response = await eventService.getById(id);
      const event = response.data;
      
      // Convertir les dates au format datetime-local
      const eventDate = new Date(event.eventDate);
      const formattedEventDate = eventDate.toISOString().slice(0, 16);
      
      let formattedDoorsOpenTime = '';
      if (event.doorsOpenTime) {
        const doorsDate = new Date(event.doorsOpenTime);
        formattedDoorsOpenTime = doorsDate.toISOString().slice(0, 16);
      }

      setFormData({
        title: event.name || '',
        description: event.description || '',
        category: event.category || 'Football',
        date: formattedEventDate,
        doorsOpenTime: formattedDoorsOpenTime,
        stadiumId: event.stadiumId || ''
      });
    } catch (err) {
      console.error('Erreur chargement événement:', err);
      setError('Erreur lors du chargement de l\'événement');
    } finally {
      setLoadingData(false);
    }
  };

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      if (!formData.title || !formData.date || !formData.stadiumId) {
        setError('Veuillez remplir tous les champs obligatoires');
        setLoading(false);
        return;
      }

      const eventData = {
        name: formData.title,
        description: formData.description || '',
        category: formData.category,
        eventDate: new Date(formData.date).toISOString(),
        doorsOpenTime: formData.doorsOpenTime ? new Date(formData.doorsOpenTime).toISOString() : null,
        stadiumId: parseInt(formData.stadiumId),
        imageUrl: null
      };

      console.log('Données envoyées à l\'API:', eventData);

      await eventService.update(id, eventData);
      alert('Événement modifié avec succès !');
      navigate('/admin/events');
    } catch (err) {
      console.error('Erreur complète:', err);
      setError(err.response?.data?.message || err.message || 'Erreur lors de la modification de l\'événement');
    } finally {
      setLoading(false);
    }
  };

  const categories = [
    'Football',
    'Basketball',
    'Tennis',
    'Rugby',
    'Concert',
    'Théâtre',
    'Comédie',
    'Festival',
    'Conférence',
    'Autre'
  ];

  if (loadingData) {
    return (
      <div className="create-event">
        <div className="loading">Chargement de l'événement...</div>
      </div>
    );
  }

  return (
    <div className="create-event">
      <div className="form-container">
        <h1>✏️ Modifier l'Événement</h1>

        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="form-section">
            <h3>Informations générales</h3>

            <div className="form-group">
              <label htmlFor="title">Titre de l'événement *</label>
              <input
                type="text"
                id="title"
                name="title"
                value={formData.title}
                onChange={handleChange}
                placeholder="Ex: PSG vs Marseille - Finale de Coupe"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="description">Description</label>
              <textarea
                id="description"
                name="description"
                value={formData.description}
                onChange={handleChange}
                placeholder="Décrivez l'événement..."
                rows="4"
              />
            </div>

            <div className="form-row">
              <div className="form-group">
                <label htmlFor="category">Catégorie *</label>
                <select
                  id="category"
                  name="category"
                  value={formData.category}
                  onChange={handleChange}
                  required
                >
                  {categories.map(cat => (
                    <option key={cat} value={cat}>{cat}</option>
                  ))}
                </select>
              </div>

              <div className="form-group">
                <label htmlFor="date">Date et heure de l'événement *</label>
                <input
                  type="datetime-local"
                  id="date"
                  name="date"
                  value={formData.date}
                  onChange={handleChange}
                  required
                />
              </div>
            </div>

            <div className="form-row">
              <div className="form-group">
                <label htmlFor="doorsOpenTime">Ouverture des portes (optionnel)</label>
                <input
                  type="datetime-local"
                  id="doorsOpenTime"
                  name="doorsOpenTime"
                  value={formData.doorsOpenTime}
                  onChange={handleChange}
                />
                <small>Heure d'ouverture des portes (généralement 1-2h avant l'événement)</small>
              </div>

              <div className="form-group">
                <label htmlFor="stadiumId">Stade / Salle *</label>
                <select
                  id="stadiumId"
                  name="stadiumId"
                  value={formData.stadiumId}
                  onChange={handleChange}
                  required
                >
                  <option value="">-- Sélectionnez un stade --</option>
                  {stadiums.map(stadium => (
                    <option key={stadium.id} value={stadium.id}>
                      {stadium.name} - {stadium.city} (Capacité: {stadium.capacity?.toLocaleString()})
                    </option>
                  ))}
                </select>
              </div>
            </div>
          </div>

          <div className="form-actions">
            <Link to="/admin/events" className="btn-cancel">
              Annuler
            </Link>
            <button
              type="submit"
              className="btn-submit"
              disabled={loading}
            >
              {loading ? 'Modification en cours...' : 'Modifier l\'événement'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default EditEvent;
