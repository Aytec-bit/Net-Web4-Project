import { Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import './AdminDashboard.css';

const OrganizerDashboard = () => {
  const { user } = useAuth();

  // Vérifier si l'utilisateur est organisateur (role = 1)
  if (!user || user.role !== 1) {
    return (
      <div className="admin-dashboard">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être organisateur pour accéder à cette page.</p>
          <Link to="/" className="btn-primary">Retour à l'accueil</Link>
        </div>
      </div>
    );
  }

  return (
    <div className="admin-dashboard">
      <div className="dashboard-header">
        <h1>🎭 Tableau de Bord Organisateur</h1>
        <p>Bienvenue, {user.firstName} {user.lastName}</p>
      </div>

      <div className="admin-cards">
        <div className="admin-card">
          <div className="card-icon">🎫</div>
          <h3>Mes Événements</h3>
          <p>Créer et gérer vos événements</p>
          <div className="card-actions">
            <Link to="/admin/events/create" className="btn-primary">
              + Créer un Événement
            </Link>
            <Link to="/admin/events" className="btn-secondary">
              Voir mes événements
            </Link>
          </div>
        </div>

        <div className="admin-card">
          <div className="card-icon">👤</div>
          <h3>Mon Profil</h3>
          <p>Gérer vos informations personnelles</p>
          <div className="card-actions">
            <Link to="/profile" className="btn-secondary">
              Voir mon profil
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default OrganizerDashboard;
