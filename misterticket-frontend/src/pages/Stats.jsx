import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import api from '../services/api';
import './Stats.css';

const Stats = () => {
  const { user } = useAuth();
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Vérifier si l'utilisateur est admin
  if (!user || user.role !== 2) {
    return (
      <div className="stats-page">
        <div className="access-denied">
          <h2>⛔ Accès Refusé</h2>
          <p>Vous devez être administrateur pour accéder à cette page.</p>
          <Link to="/" className="btn-primary">Retour à l'accueil</Link>
        </div>
      </div>
    );
  }

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      setLoading(true);
      const response = await api.get('/Statistics/dashboard');
      setStats(response.data);
      setError('');
    } catch (err) {
      console.error('Erreur chargement statistiques:', err);
      setError('Erreur lors du chargement des statistiques');
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className="loading">Chargement des statistiques...</div>;
  if (error) return <div className="error-message">{error}</div>;
  if (!stats) return null;

  return (
    <div className="stats-page">
      <div className="stats-container">
        <div className="stats-header">
          <h1>📊 Statistiques et Rapports</h1>
          <Link to="/admin" className="btn-back">← Retour au tableau de bord</Link>
        </div>

        {/* Statistiques générales */}
        <section className="stats-section">
          <h2>📈 Vue d'ensemble</h2>
          <div className="stats-grid">
            <div className="stat-card big">
              <div className="stat-icon">👥</div>
              <div className="stat-content">
                <h3>Utilisateurs</h3>
                <p className="stat-number">{stats.totalUsers}</p>
              </div>
            </div>

            <div className="stat-card big">
              <div className="stat-icon">🏟️</div>
              <div className="stat-content">
                <h3>Stades</h3>
                <p className="stat-number">{stats.totalStadiums}</p>
              </div>
            </div>

            <div className="stat-card big">
              <div className="stat-icon">🎭</div>
              <div className="stat-content">
                <h3>Événements</h3>
                <p className="stat-number">{stats.totalEvents}</p>
                <p className="stat-detail">dont {stats.activeEvents} actifs</p>
              </div>
            </div>

            <div className="stat-card big success">
              <div className="stat-icon">💰</div>
              <div className="stat-content">
                <h3>Revenus Totaux</h3>
                <p className="stat-number">{stats.totalRevenue.toLocaleString('fr-FR', { minimumFractionDigits: 2 })}€</p>
              </div>
            </div>
          </div>
        </section>

        {/* Réservations */}
        <section className="stats-section">
          <h2>🎫 Réservations</h2>
          <div className="stats-grid">
            <div className="stat-card">
              <h3>Total</h3>
              <p className="stat-number">{stats.totalReservations}</p>
            </div>
            <div className="stat-card success">
              <h3>Confirmées</h3>
              <p className="stat-number">{stats.confirmedReservations}</p>
            </div>
            <div className="stat-card warning">
              <h3>En attente</h3>
              <p className="stat-number">{stats.pendingReservations}</p>
            </div>
          </div>
        </section>

        {/* Billets */}
        <section className="stats-section">
          <h2>🎟️ Billets</h2>
          <div className="stats-grid">
            <div className="stat-card">
              <h3>Total Générés</h3>
              <p className="stat-number">{stats.totalTickets}</p>
            </div>
            <div className="stat-card success">
              <h3>Utilisés</h3>
              <p className="stat-number">{stats.usedTickets}</p>
            </div>
            <div className="stat-card">
              <h3>Non utilisés</h3>
              <p className="stat-number">{stats.totalTickets - stats.usedTickets}</p>
            </div>
          </div>
        </section>

        {/* Utilisateurs par rôle */}
        <section className="stats-section">
          <h2>👥 Utilisateurs par Rôle</h2>
          <div className="stats-grid">
            {stats.usersByRole.map((roleData, index) => (
              <div key={index} className="stat-card">
                <h3>{roleData.role}</h3>
                <p className="stat-number">{roleData.count}</p>
              </div>
            ))}
          </div>
        </section>

        {/* Top 5 événements */}
        <section className="stats-section">
          <h2>🏆 Top 5 Événements</h2>
          <div className="top-events-list">
            {stats.topEvents.map((event, index) => (
              <div key={event.id} className="top-event-card">
                <div className="event-rank">#{index + 1}</div>
                <div className="event-info">
                  <h3>{event.name}</h3>
                  <p>{new Date(event.eventDate).toLocaleDateString('fr-FR')}</p>
                </div>
                <div className="event-stats">
                  <div className="event-stat">
                    <span className="stat-label">Réservations</span>
                    <span className="stat-value">{event.reservationCount}</span>
                  </div>
                  <div className="event-stat">
                    <span className="stat-label">Revenus</span>
                    <span className="stat-value success">{event.revenue.toLocaleString('fr-FR', { minimumFractionDigits: 2 })}€</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </section>

        {/* Réservations par mois */}
        <section className="stats-section">
          <h2>📅 Réservations par Mois (6 derniers mois)</h2>
          <div className="chart-container">
            {stats.reservationsByMonth.map((month) => (
              <div key={month.month} className="month-stat">
                <div className="month-label">{month.month}</div>
                <div className="month-bar" style={{ height: `${Math.max(month.count * 5, 20)}px` }}>
                  <span className="month-value">{month.count}</span>
                </div>
                <div className="month-revenue">{month.revenue.toLocaleString('fr-FR', { minimumFractionDigits: 2 })}€</div>
              </div>
            ))}
          </div>
        </section>
      </div>
    </div>
  );
};

export default Stats;