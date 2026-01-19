import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import api from '../services/api';
import './UserList.css';

const UserList = () => {
  const { user } = useAuth();
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Vérifier si l'utilisateur est admin
  if (!user || user.role !== 2) {
    return (
      <div className="user-list-page">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être administrateur pour accéder à cette page.</p>
          <Link to="/" className="btn-primary">Retour à l'accueil</Link>
        </div>
      </div>
    );
  }

  useEffect(() => {
    loadUsers();
  }, []);

  const loadUsers = async () => {
    try {
      setLoading(true);
      const response = await api.get('/Users');
      setUsers(response.data);
      setError('');
    } catch (err) {
      console.error('Erreur chargement utilisateurs:', err);
      setError('Erreur lors du chargement des utilisateurs');
    } finally {
      setLoading(false);
    }
  };

  const handleChangeRole = async (userId, currentRole) => {
    const roles = ['Client', 'Organisateur', 'Admin'];
    const roleValues = [0, 1, 2];
    
    const currentIndex = roleValues.indexOf(currentRole);
    const newRoleName = prompt(
      `Nouveau rôle pour cet utilisateur ?\nRôle actuel: ${roles[currentIndex]}\n\nChoisissez:\n0 = Client\n1 = Organisateur\n2 = Admin`,
      currentRole
    );

    if (newRoleName === null) return;

    const newRole = parseInt(newRoleName);
    if (![0, 1, 2].includes(newRole)) {
      alert('Rôle invalide. Utilisez 0, 1 ou 2.');
      return;
    }

    try {
      await api.put(`/Users/${userId}/role`, { role: newRole });
      alert('Rôle modifié avec succès !');
      loadUsers();
    } catch (err) {
      alert(err.response?.data?.message || 'Erreur lors de la modification du rôle');
    }
  };

  const handleDelete = async (userId, userName) => {
    if (!window.confirm(`Êtes-vous sûr de vouloir supprimer l'utilisateur "${userName}" ?`)) {
      return;
    }

    try {
      await api.delete(`/Users/${userId}`);
      setUsers(users.filter(u => u.id !== userId));
      alert('Utilisateur supprimé avec succès !');
    } catch (err) {
      console.error('Erreur suppression:', err);
      if (err.response?.status === 400) {
        alert(err.response.data.message || 'Cet utilisateur a des réservations. Impossible de le supprimer.');
      } else {
        alert('Erreur lors de la suppression de l\'utilisateur');
      }
    }
  };

  const getRoleBadge = (role) => {
    const badges = {
      0: { text: 'Client', class: 'role-client' },
      1: { text: 'Organisateur', class: 'role-organizer' },
      2: { text: 'Admin', class: 'role-admin' }
    };
    return badges[role] || badges[0];
  };

  if (loading) return <div className="loading">Chargement...</div>;

  return (
    <div className="user-list-page">
      <div className="users-container">
        <div className="users-header">
          <h1>👥 Gestion des Utilisateurs</h1>
          <Link to="/admin" className="btn-back">← Retour au tableau de bord</Link>
        </div>

        {error && <div className="error-message">{error}</div>}

        <div className="users-stats">
          <div className="stat-card">
            <h3>Total Utilisateurs</h3>
            <p className="stat-number">{users.length}</p>
          </div>
          <div className="stat-card">
            <h3>Clients</h3>
            <p className="stat-number">{users.filter(u => u.role === 0).length}</p>
          </div>
          <div className="stat-card">
            <h3>Organisateurs</h3>
            <p className="stat-number">{users.filter(u => u.role === 1).length}</p>
          </div>
          <div className="stat-card">
            <h3>Admins</h3>
            <p className="stat-number">{users.filter(u => u.role === 2).length}</p>
          </div>
        </div>

        {users.length === 0 ? (
          <div className="no-data">
            <p>Aucun utilisateur trouvé</p>
          </div>
        ) : (
          <div className="users-table-container">
            <table className="users-table">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Nom</th>
                  <th>Email</th>
                  <th>Rôle</th>
                  <th>Réservations</th>
                  <th>Total dépensé</th>
                  <th>Inscrit le</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {users.map((u) => {
                  const roleBadge = getRoleBadge(u.role);
                  return (
                    <tr key={u.id}>
                      <td>{u.id}</td>
                      <td>{u.firstName} {u.lastName}</td>
                      <td>{u.email}</td>
                      <td>
                        <span className={`role-badge ${roleBadge.class}`}>
                          {roleBadge.text}
                        </span>
                      </td>
                      <td>{u.reservationCount}</td>
                      <td>{u.totalSpent.toFixed(2)}€</td>
                      <td>{new Date(u.createdAt).toLocaleDateString('fr-FR')}</td>
                      <td className="actions-cell">
                        <button
                          onClick={() => handleChangeRole(u.id, u.role)}
                          className="btn-edit-small"
                          title="Changer le rôle"
                        >
                          🔄
                        </button>
                        <button
                          onClick={() => handleDelete(u.id, `${u.firstName} ${u.lastName}`)}
                          className="btn-delete-small"
                          title="Supprimer"
                        >
                          🗑️
                        </button>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
};

export default UserList;