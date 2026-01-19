import { Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import './AdminDashboard.css';

const AdminDashboard = () => {
  const { user } = useAuth();

  // Vérifier si l'utilisateur est admin (role = 2)
  if (!user || user.role !== 2) {
    return (
      <div className="admin-dashboard">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être administrateur pour accéder à cette page.</p>
          <Link to="/" className="btn-primary">Retour à l'accueil</Link>
        </div>
      </div>
    );
  }

  return (
    <div className="admin-dashboard">
      <div className="dashboard-header">
        <h1>🎯 Tableau de Bord Administrateur</h1>
        <p>Bienvenue, {user.firstName} {user.lastName}</p>
      </div>

      <div className="admin-cards">
        <div className="admin-card">
          <div className="card-icon">🏟️</div>
          <h3>Gestion des Stades</h3>
          <p>Créer et gérer les stades et salles</p>
          <div className="card-actions">
            <Link to="/admin/stadiums/create" className="btn-primary">
              + Créer un Stade
            </Link>
            <Link to="/admin/stadiums" className="btn-secondary">
              Voir tous les stades
            </Link>
          </div>
        </div>

        <div className="admin-card">
          <div className="card-icon">🎫</div>
          <h3>Gestion des Événements</h3>
          <p>Créer et gérer les événements</p>
          <div className="card-actions">
            <Link to="/admin/events/create" className="btn-primary">
              + Créer un Événement
            </Link>
            <Link to="/admin/events" className="btn-secondary">
              Voir tous les événements
            </Link>
          </div>
        </div>

        <div className="admin-card">
          <div className="card-icon">👥</div>
          <h3>Gestion des Utilisateurs</h3>
          <p>Voir et gérer les utilisateurs</p>
          <div className="card-actions">
            <Link to="/admin/users" className="btn-secondary">
              Voir tous les utilisateurs
            </Link>
          </div>
        </div>

        <div className="admin-card">
          <div className="card-icon">💰</div>
          <h3>Statistiques</h3>
          <p>Voir les statistiques et rapports</p>
          <div className="card-actions">
            <Link to="/admin/stats" className="btn-secondary">
              Voir les statistiques
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default AdminDashboard;
