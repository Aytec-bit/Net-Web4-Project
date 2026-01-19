import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { AuthProvider } from './contexts/AuthContext';
import Navbar from './components/Navbar';
import HomePage from './pages/HomePage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import EventDetailPage from './pages/EventDetailPage';
import ReservationPage from './pages/ReservationPage';
import PaymentPage from './pages/PaymentPage';
import ProfilePage from './pages/ProfilePage';
import AdminDashboard from './pages/AdminDashboard';
import OrganizerDashboard from './pages/OrganizerDashboard';
import CreateStadium from './pages/CreateStadium';
import CreateEvent from './pages/CreateEvent';
import StadiumList from './pages/StadiumList';
import EventList from './pages/EventList';
import UserList from './pages/UserList';
import EditStadium from './pages/EditStadium';
import EditEvent from './pages/EditEvent';
import Stats from './pages/Stats';
import './App.css';

function App() {
  return (
    <AuthProvider>
      <Router>
        <div className="App">
          <Navbar />
          <Routes>
            <Route path="/" element={<HomePage />} />
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />
            <Route path="/events/:id" element={<EventDetailPage />} />
            <Route path="/reservation/:eventId" element={<ReservationPage />} />
            <Route path="/payment/:reservationId" element={<PaymentPage />} />
            <Route path="/profile" element={<ProfilePage />} />

            {/* Routes Admin */}
            <Route path="/admin" element={<AdminDashboard />} />
            <Route path="/admin/stadiums" element={<StadiumList />} />
            <Route path="/admin/stadiums/create" element={<CreateStadium />} />
            <Route path="/admin/stadiums/edit/:id" element={<EditStadium />} />
            <Route path="/admin/events" element={<EventList />} />
            <Route path="/admin/events/create" element={<CreateEvent />} />
            <Route path="/admin/events/edit/:id" element={<EditEvent />} />
            <Route path="/admin/users" element={<UserList />} />
            <Route path="/admin/stats" element={<Stats />} />

            {/* Routes Organisateur */}
            <Route path="/organizer" element={<OrganizerDashboard />} />
          </Routes>
        </div>
      </Router>
    </AuthProvider>
  );
}

export default App;
