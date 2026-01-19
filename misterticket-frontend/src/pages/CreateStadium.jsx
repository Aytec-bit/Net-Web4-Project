import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { stadiumService } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './CreateStadium.css';

const CreateStadium = () => {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const [formData, setFormData] = useState({
    name: '',
    address: '',
    city: '',
    capacity: '',
    priceZones: [
      { name: 'VIP', color: '#FFD700', basePrice: '' },
      { name: 'Standard', color: '#4CAF50', basePrice: '' },
      { name: 'Économique', color: '#2196F3', basePrice: '' }
    ]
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

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handlePriceZoneChange = (index, field, value) => {
    const newPriceZones = [...formData.priceZones];
    newPriceZones[index][field] = value;
    setFormData({
      ...formData,
      priceZones: newPriceZones
    });
  };

  const addPriceZone = () => {
    setFormData({
      ...formData,
      priceZones: [...formData.priceZones, { name: '', color: '#808080', basePrice: '' }]
    });
  };

  const removePriceZone = (index) => {
    const newPriceZones = formData.priceZones.filter((_, i) => i !== index);
    setFormData({
      ...formData,
      priceZones: newPriceZones
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      // Valider les données
      if (!formData.name || !formData.address || !formData.city || !formData.capacity) {
        setError('Veuillez remplir tous les champs obligatoires');
        setLoading(false);
        return;
      }

      if (formData.priceZones.some(z => !z.name || !z.basePrice)) {
        setError('Veuillez remplir toutes les zones de prix');
        setLoading(false);
        return;
      }

      const stadiumData = {
        name: formData.name,
        address: formData.address,
        city: formData.city,
        capacity: parseInt(formData.capacity),
        priceZones: formData.priceZones.map(z => ({
          name: z.name,
          color: z.color,
          basePrice: parseFloat(z.basePrice)
        }))
      };

      await stadiumService.create(stadiumData);
      navigate('/admin/stadiums');
    } catch (err) {
      setError(err.response?.data?.message || 'Erreur lors de la création du stade');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="create-stadium">
      <div className="form-container">
        <h1>🏟️ Créer un Nouveau Stade</h1>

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

            <div className="form-group">
              <label htmlFor="address">Adresse *</label>
              <input
                type="text"
                id="address"
                name="address"
                value={formData.address}
                onChange={handleChange}
                placeholder="Ex: Avenue du Président Wilson"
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
                placeholder="Ex: Saint-Denis"
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="capacity">Capacité totale *</label>
              <input
                type="number"
                id="capacity"
                name="capacity"
                value={formData.capacity}
                onChange={handleChange}
                placeholder="Ex: 80000"
                min="1"
                required
              />
            </div>
          </div>

          <div className="form-section">
            <div className="section-header">
              <h3>Zones de prix</h3>
              <button type="button" onClick={addPriceZone} className="btn-add-zone">
                + Ajouter une zone
              </button>
            </div>

            {formData.priceZones.map((zone, index) => (
              <div key={index} className="price-zone-item">
                <div className="zone-header">
                  <h4>Zone {index + 1}</h4>
                  {formData.priceZones.length > 1 && (
                    <button
                      type="button"
                      onClick={() => removePriceZone(index)}
                      className="btn-remove-zone"
                    >
                      ✕
                    </button>
                  )}
                </div>

                <div className="zone-fields">
                  <div className="form-group">
                    <label>Nom de la zone *</label>
                    <input
                      type="text"
                      value={zone.name}
                      onChange={(e) => handlePriceZoneChange(index, 'name', e.target.value)}
                      placeholder="Ex: VIP"
                      required
                    />
                  </div>

                  <div className="form-group">
                    <label>Couleur</label>
                    <input
                      type="color"
                      value={zone.color}
                      onChange={(e) => handlePriceZoneChange(index, 'color', e.target.value)}
                    />
                  </div>

                  <div className="form-group">
                    <label>Prix de base (€) *</label>
                    <input
                      type="number"
                      value={zone.basePrice}
                      onChange={(e) => handlePriceZoneChange(index, 'basePrice', e.target.value)}
                      placeholder="Ex: 150"
                      min="0"
                      step="0.01"
                      required
                    />
                  </div>
                </div>
              </div>
            ))}
          </div>

          <div className="form-actions">
            <button
              type="button"
              onClick={() => navigate('/admin')}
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
              {loading ? 'Création...' : 'Créer le stade'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default CreateStadium;
