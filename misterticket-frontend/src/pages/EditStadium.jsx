import { useState, useEffect } from 'react';
import { useParams, useNavigate, Link } from 'react-router-dom';
import api from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './CreateStadium.css';

const EditStadium = () => {
    const { id } = useParams();
    const navigate = useNavigate();
    const { user } = useAuth();
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const [loadingData, setLoadingData] = useState(true);

    const [formData, setFormData] = useState({
        name: '',
        address: '',
        city: '',
        country: '',
        capacity: '',
        description: '',
        imageUrl: '',
        priceZones: []
    });

    // Vérifier si l'utilisateur est admin
    if (!user || user.role !== 2) {
        return (
            <div className="create-stadium">
                <div className="access-denied">
                    <h2>⛔ Accès Refusé</h2>
                    <p>Vous devez être administrateur pour accéder à cette page.</p>
                </div>
            </div>
        );
    }

    useEffect(() => {
        loadStadium();
    }, [id]);

    const loadStadium = async () => {
        try {
            setLoadingData(true);
            console.log('🔍 Chargement du stade ID:', id);

            const response = await api.get(`/Stadiums/${id}`);
            const stadium = response.data;

            console.log('📊 Stade reçu:', stadium);
            console.log('💰 Zones tarifaires:', stadium.priceZones);

            setFormData({
                name: stadium.name || '',
                address: stadium.address || '',
                city: stadium.city || '',
                country: stadium.country || 'France',
                capacity: stadium.capacity || '',
                description: stadium.description || '',
                imageUrl: stadium.imageUrl || '',
                priceZones: stadium.priceZones ? stadium.priceZones.map(pz => ({
                    id: pz.id || null,
                    name: pz.name || '',
                    colorCode: pz.colorCode || '#3498db',
                    basePrice: pz.basePrice || 0,
                    description: pz.description || ''
                })) : []
            });

            console.log('✅ FormData initialisé');
        } catch (err) {
            console.error('❌ Erreur chargement stade:', err);
            setError('Erreur lors du chargement du stade: ' + (err.response?.data?.message || err.message));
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

    const handlePriceZoneChange = (index, field, value) => {
        console.log(`🔧 Modification zone ${index}, champ ${field}:`, value);

        const newPriceZones = [...formData.priceZones];

        if (field === 'basePrice') {
            newPriceZones[index][field] = parseFloat(value) || 0;
        } else {
            newPriceZones[index][field] = value;
        }

        setFormData({ ...formData, priceZones: newPriceZones });
        console.log('📝 Zones mises à jour:', newPriceZones);
    };

    const addPriceZone = () => {
        console.log('➕ Ajout d\'une zone tarifaire');
        setFormData({
            ...formData,
            priceZones: [
                ...formData.priceZones,
                { id: null, name: '', colorCode: '#3498db', basePrice: 0, description: '' }
            ]
        });
    };

    const removePriceZone = (index) => {
        console.log('🗑️ Suppression de la zone', index);
        const newPriceZones = formData.priceZones.filter((_, i) => i !== index);
        setFormData({ ...formData, priceZones: newPriceZones });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setLoading(true);

        try {
            if (!formData.name || !formData.address || !formData.city || !formData.capacity) {
                setError('Veuillez remplir tous les champs obligatoires');
                setLoading(false);
                return;
            }

            if (formData.priceZones.length === 0) {
                setError('Veuillez ajouter au moins une zone tarifaire');
                setLoading(false);
                return;
            }

            // Vérifier que toutes les zones ont un nom et un prix
            const invalidZone = formData.priceZones.find(pz => !pz.name || pz.basePrice <= 0);
            if (invalidZone) {
                setError('Toutes les zones doivent avoir un nom et un prix valide');
                setLoading(false);
                return;
            }

            const stadiumData = {
                name: formData.name,
                address: formData.address,
                city: formData.city,
                country: formData.country || 'France',
                capacity: parseInt(formData.capacity),
                description: formData.description || '',
                imageUrl: formData.imageUrl || null,
                priceZones: formData.priceZones.map(pz => ({
                    id: pz.id || 0,  // 0 si nouvelle zone, sinon garde l'ID
                    name: pz.name,
                    colorCode: pz.colorCode,
                    basePrice: parseFloat(pz.basePrice),
                    description: pz.description || ''
                }))
            };

            console.log('📤 Envoi des données:', stadiumData);

            await api.put(`/Stadiums/${id}`, stadiumData);

            console.log('✅ Stade modifié avec succès');
            alert('Stade modifié avec succès !');
            navigate('/admin/stadiums');
        } catch (err) {
            console.error('❌ Erreur complète:', err);
            console.error('❌ Réponse:', err.response?.data);
            setError(err.response?.data?.message || err.message || 'Erreur lors de la modification du stade');
        } finally {
            setLoading(false);
        }
    };

    if (loadingData) {
        return (
            <div className="create-stadium">
                <div className="loading">Chargement du stade...</div>
            </div>
        );
    }

    return (
        <div className="create-stadium">
            <div className="form-container">
                <h1>✏️ Modifier le Stade</h1>

                {error && <div className="error-message">{error}</div>}

                <form onSubmit={handleSubmit}>
                    <div className="form-section">
                        <h3>Informations générales</h3>

                        <div className="form-group">
                            <label htmlFor="name">Nom du stade *</label>
                            <input
                                type="text"
                                id="name"
                                name="name"
                                value={formData.name}
                                onChange={handleChange}
                                placeholder="Ex: Stade de France"
                                required
                            />
                        </div>

                        <div className="form-row">
                            <div className="form-group">
                                <label htmlFor="address">Adresse *</label>
                                <input
                                    type="text"
                                    id="address"
                                    name="address"
                                    value={formData.address}
                                    onChange={handleChange}
                                    placeholder="Ex: 93200 Saint-Denis"
                                    required
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="city">Ville *</label>
                                <input
                                    type="text"
                                    id="city"
                                    name="city"
                                    value={formData.city}
                                    onChange={handleChange}
                                    placeholder="Ex: Paris"
                                    required
                                />
                            </div>
                        </div>

                        <div className="form-row">
                            <div className="form-group">
                                <label htmlFor="country">Pays</label>
                                <input
                                    type="text"
                                    id="country"
                                    name="country"
                                    value={formData.country}
                                    onChange={handleChange}
                                    placeholder="Ex: France"
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="capacity">Capacité *</label>
                                <input
                                    type="number"
                                    id="capacity"
                                    name="capacity"
                                    value={formData.capacity}
                                    onChange={handleChange}
                                    placeholder="Ex: 80000"
                                    required
                                />
                            </div>
                        </div>

                        <div className="form-group">
                            <label htmlFor="description">Description</label>
                            <textarea
                                id="description"
                                name="description"
                                value={formData.description}
                                onChange={handleChange}
                                placeholder="Description du stade..."
                                rows="4"
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="imageUrl">URL de l'image</label>
                            <input
                                type="url"
                                id="imageUrl"
                                name="imageUrl"
                                value={formData.imageUrl}
                                onChange={handleChange}
                                placeholder="https://exemple.com/image.jpg"
                            />
                        </div>
                    </div>

                    <div className="form-section">
                        <div className="section-header">
                            <h3>Zones tarifaires ({formData.priceZones.length})</h3>
                            <button
                                type="button"
                                onClick={addPriceZone}
                                className="btn-add-zone"
                            >
                                + Ajouter une zone
                            </button>
                        </div>

                        {formData.priceZones.length === 0 ? (
                            <p className="no-zones">Aucune zone tarifaire. Ajoutez-en au moins une.</p>
                        ) : (
                            <div className="price-zones-list">
                                {formData.priceZones.map((zone, index) => (
                                    <div key={index} className="price-zone-item">
                                        <div className="zone-header">
                                            <h4>Zone {index + 1} {zone.id ? `(ID: ${zone.id})` : '(Nouvelle)'}</h4>
                                            <button
                                                type="button"
                                                onClick={() => removePriceZone(index)}
                                                className="btn-remove-zone"
                                                title="Supprimer cette zone"
                                            >
                                                ✕
                                            </button>
                                        </div>

                                        <div className="form-row">
                                            <div className="form-group">
                                                <label>Nom de la zone *</label>
                                                <input
                                                    type="text"
                                                    value={zone.name}
                                                    onChange={(e) => handlePriceZoneChange(index, 'name', e.target.value)}
                                                    placeholder="Ex: Tribune VIP"
                                                    required
                                                />
                                            </div>

                                            <div className="form-group">
                                                <label>Prix de base (€) *</label>
                                                <input
                                                    type="number"
                                                    step="0.01"
                                                    min="0"
                                                    value={zone.basePrice}
                                                    onChange={(e) => handlePriceZoneChange(index, 'basePrice', e.target.value)}
                                                    placeholder="50.00"
                                                    required
                                                />
                                            </div>

                                            <div className="form-group">
                                                <label>Couleur</label>
                                                <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                                                    <input
                                                        type="color"
                                                        value={zone.colorCode}
                                                        onChange={(e) => handlePriceZoneChange(index, 'colorCode', e.target.value)}
                                                        style={{ width: '60px', height: '40px' }}
                                                    />
                                                    <span>{zone.colorCode}</span>
                                                </div>
                                            </div>
                                        </div>

                                        <div className="form-group">
                                            <label>Description</label>
                                            <input
                                                type="text"
                                                value={zone.description}
                                                onChange={(e) => handlePriceZoneChange(index, 'description', e.target.value)}
                                                placeholder="Description de la zone..."
                                            />
                                        </div>
                                    </div>
                                ))}
                            </div>
                        )}
                    </div>

                    <div className="form-actions">
                        <Link to="/admin/stadiums" className="btn-cancel">
                            Annuler
                        </Link>
                        <button
                            type="submit"
                            className="btn-submit"
                            disabled={loading}
                        >
                            {loading ? 'Modification...' : 'Modifier le stade'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default EditStadium;