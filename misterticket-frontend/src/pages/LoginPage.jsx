import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import './AuthPages.css';

function LoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      await login(email, password);
      navigate('/');
    } catch (err) {
      setError(err.response?.data?.message || 'Erreur de connexion');
    } finally {
      setLoading(false);
    }
  };

  const fillTestCredentials = (role) => {
    const credentials = {
      client: { email: 'client@misterticket.com', password: 'Client123!' },
      organizer: { email: 'organizer@misterticket.com', password: 'Organizer123!' },
      admin: { email: 'admin@misterticket.com', password: 'Admin123!' },
    };
    setEmail(credentials[role].email);
    setPassword(credentials[role].password);
  };

  return (
    <div className="auth-page">
      <div className="auth-container">
        <h2>🔐 Connexion</h2>

        {error && <div className="error-message">{error}</div>}

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="form-group">
            <label>Email</label>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              placeholder="votre@email.com"
            />
          </div>

          <div className="form-group">
            <label>Mot de passe</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              placeholder="••••••••"
            />
          </div>

          <button type="submit" disabled={loading} className="btn-submit">
            {loading ? 'Connexion...' : 'Se connecter'}
          </button>
        </form>

        <div className="test-accounts">
          <p>Comptes de test :</p>
          <button onClick={() => fillTestCredentials('client')} className="btn-test">
            Client
          </button>
          <button onClick={() => fillTestCredentials('organizer')} className="btn-test">
            Organisateur
          </button>
          <button onClick={() => fillTestCredentials('admin')} className="btn-test">
            Admin
          </button>
        </div>

        <div className="auth-footer">
          <p>
            Pas encore de compte ? <Link to="/register">Inscrivez-vous</Link>
          </p>
        </div>
      </div>
    </div>
  );
}

export default LoginPage;
