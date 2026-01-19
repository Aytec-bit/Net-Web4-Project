import { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { stadiumService } from '../services/api';
import { useAuth } from '../contexts/AuthContext';
import './StadiumList.css';

const StadiumList = () => {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [stadiums, setStadiums] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Vérifier si l'utilisateur est admin
  if (!user || user.role !== 2) {
    return (
      <div className="stadium-list">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être administrateur pour accéder à cette page.</p>
        </div>
      </div>
    );
  }

  useEffect(() => {
    loadStadiums();
  }, []);

  const loadStadiums = async () => {
    try {
      setLoading(true);
      setError('');
      const response = await stadiumService.getAll();
      setStadiums(response.data);
    } catch (err) {
      console.error('Erreur chargement stades:', err);
      setError('Erreur lors du chargement des stades');
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id, name) => {
    if (!window.confirm(`Êtes-vous sûr de vouloir supprimer le stade "${name}" ?`)) {
      return;
    }

    try {
      setError('');
      await stadiumService.delete(id);
      
      // Supprimer de la liste locale
      setStadiums(stadiums.filter(s => s.id !== id));
      alert('Stade supprimé avec succès !');
    } catch (err) {
      console.error('Erreur suppression:', err);
      
      // Gérer les différents codes d'erreur
      if (err.response?.status === 400) {
        // Stade avec événements associés
        alert(err.response.data.message || 'Impossible de supprimer ce stade car il contient des événements. Veuillez d\'abord supprimer les événements associés.');
        setError('Impossible de supprimer ce stade car il contient des événements.');
      } else if (err.response?.status === 404) {
        alert('Stade non trouvé');
        setError('Stade non trouvé');
      } else if (err.response?.status === 500) {
        // Erreur serveur - probablement un stade avec événements mais le backend ne gère pas l'exception
        alert('Impossible de supprimer ce stade. Il contient probablement des événements. Veuillez d\'abord supprimer tous les événements de ce stade.');
        setError('Ce stade contient probablement des événements. Supprimez d\'abord les événements.');
      } else {
        alert(err.response?.data?.message || 'Erreur lors de la suppression du stade');
        setError(err.response?.data?.message || 'Erreur lors de la suppression');
      }
    }
  };

  if (loading) {
    return (
      <div className="stadium-list">
        <div className="loading">Chargement des stades...</div>
      </div>
    );
  }

  return (
    <div className="stadium-list">
      <div className="list-header">
        <h1>🏟️ Gestion des Stades</h1>
        <Link to="/admin/stadiums/create" className="btn-create">
          + Créer un Stade
        </Link>
      </div>

      {error && <div className="error-message">{error}</div>}

      {stadiums.length === 0 ? (
        <div className="empty-state">
          <p>Aucun stade enregistré</p>
          <Link to="/admin/stadiums/create" className="btn-create">
            Créer le premier stade
          </Link>
        </div>
      ) : (
        <div className="stadiums-grid">
          {stadiums.map(stadium => (
            <div key={stadium.id} className="stadium-card">
              <div className="stadium-header">
                <h3>{stadium.name}</h3>
                <span className="capacity-badge">
                  Capacité: {stadium.capacity?.toLocaleString()}
                </span>
              </div>

              <div className="stadium-info">
                <p>📍 {stadium.address}</p>
                <p>🏙️ {stadium.city}</p>
              </div>

              <div className="price-zones">
                <h4>Zones de prix:</h4>
                {stadium.priceZones && stadium.priceZones.length > 0 ? (
                  <div className="zones-list">
                    {stadium.priceZones.map((zone, index) => (
                      <div key={index} className="zone-badge">
                        <span
                          className="zone-color"
                          style={{ backgroundColor: zone.color }}
                        ></span>
                        <span>{zone.name}</span>
                        <span className="zone-price">{zone.basePrice}€</span>
                      </div>
                    ))}
                  </div>
                ) : (
                  <p className="no-zones">Aucune zone de prix définie</p>
                )}
              </div>

              <div className="stadium-actions">
                <button
                  onClick={() => navigate(`/admin/stadiums/edit/${stadium.id}`)}
                  className="btn-edit"
                >
                  ✏️ Modifier
                </button>
                <button
                  onClick={() => handleDelete(stadium.id, stadium.name)}
                  className="btn-delete"
                >
                  🗑️ Supprimer
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      <div className="back-link">
        <Link to="/admin">← Retour au tableau de bord</Link>
      </div>
    </div>
  );
};

export default StadiumList;