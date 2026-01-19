import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { eventService, stadiumService } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './CreateEvent.css';

const CreateEvent = () => {
    const navigate = useNavigate();
    const { user } = useAuth();
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const [stadiums, setStadiums] = useState([]);

    const [formData, setFormData] = useState({
        title: '',
        description: '',
        category: 'Football',
        date: '',
        doorsOpenTime: '',
        stadiumId: ''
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
    }, []);

    const loadStadiums = async () => {
        try {
            const response = await stadiumService.getAll();
            setStadiums(response.data);
        } catch (err) {
            setError('Erreur lors du chargement des stades');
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
            // Valider les données
            if (!formData.title || !formData.date || !formData.stadiumId) {
                setError('Veuillez remplir tous les champs obligatoires');
                setLoading(false);
                return;
            }

            // Préparer les données pour l'API (SANS imageUrl)
            const eventData = {
                name: formData.title,
                description: formData.description || '',
                category: formData.category,
                eventDate: new Date(formData.date).toISOString(),
                doorsOpenTime: formData.doorsOpenTime ? new Date(formData.doorsOpenTime).toISOString() : null,
                stadiumId: parseInt(formData.stadiumId)
                // imageUrl supprimé complètement
            };

            console.log('Données envoyées à l\'API:', eventData);

            await eventService.create(eventData);
            alert('Événement créé avec succès !');
            navigate('/admin/events');
        } catch (err) {
            console.error('Erreur complète:', err);
            setError(err.response?.data?.message || err.message || 'Erreur lors de la création de l\'événement');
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

    return (
        <div className="create-event">
            <div className="form-container">
                <h1>🎫 Créer un Événement</h1>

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
                        <button
                            type="button"
                            onClick={() => navigate('/admin/events')}
                            className="btn-cancel"
                            disabled={loading}
                        >
                            Annuler
                        </button>
                        <button
                            type="submit"
                            className="btn-submit"
                            disabled={loading}
                        >
                            {loading ? 'Création en cours...' : 'Créer l\'événement'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default CreateEvent;