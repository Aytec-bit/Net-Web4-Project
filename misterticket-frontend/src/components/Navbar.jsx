import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';
import './Navbar.css';

function Navbar() {
  const { user, logout, isAuthenticated } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/');
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/" className="navbar-logo">
          🎫 MisterTicket
        </Link>

        <ul className="navbar-menu">
          <li>
            <Link to="/">Événements</Link>
          </li>

          {isAuthenticated ? (
            <>
              {user.role === 2 && (
                <li>
                  <Link to="/admin" className="btn-admin">
                    🎯 Admin
                  </Link>
                </li>
              )}
              {user.role === 1 && (
                <li>
                  <Link to="/organizer" className="btn-admin">
                    🎭 Organisateur
                  </Link>
                </li>
              )}
              <li>
                <Link to="/profile">Mon Profil</Link>
              </li>
              <li>
                <span className="user-name">Bonjour, {user.firstName}</span>
              </li>
              <li>
                <button onClick={handleLogout} className="btn-logout">
                  Déconnexion
                </button>
              </li>
            </>
          ) : (
            <>
              <li>
                <Link to="/login" className="btn-login">
                  Connexion
                </Link>
              </li>
              <li>
                <Link to="/register" className="btn-register">
                  Inscription
                </Link>
              </li>
            </>
          )}
        </ul>
      </div>
    </nav>
  );
}

export default Navbar;
