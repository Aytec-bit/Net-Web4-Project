import axios from 'axios';

const API_BASE_URL = 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Intercepteur pour ajouter le token JWT
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Services d'authentification
export const authService = {
  login: async (email, password) => {
    const response = await api.post('/Auth/login', { email, password });
    if (response.data.token) {
      localStorage.setItem('token', response.data.token);
      localStorage.setItem('user', JSON.stringify(response.data));
    }
    return response.data;
  },

  register: async (userData) => {
    const response = await api.post('/Auth/register', userData);
    if (response.data.token) {
      localStorage.setItem('token', response.data.token);
      localStorage.setItem('user', JSON.stringify(response.data));
    }
    return response.data;
  },

  logout: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  },

  getCurrentUser: () => {
    const userStr = localStorage.getItem('user');
    return userStr ? JSON.parse(userStr) : null;
  },
};

// Services des événements
export const eventService = {
  getAll: () => api.get('/Events'),
  getById: (id) => api.get(`/Events/${id}`),
  getByCategory: (category) => api.get(`/Events/category/${category}`),
  getMyEvents: () => api.get('/Events/my-events'),
  create: (eventData) => api.post('/Events', eventData),
  update: (id, eventData) => api.put(`/Events/${id}`, eventData),
  delete: (id) => api.delete(`/Events/${id}`),
};

// Services des sièges
export const seatService = {
  getAvailability: (eventId) => api.get(`/Seats/event/${eventId}`),
  getAvailableSeats: (eventId) => api.get(`/Seats/event/${eventId}/available`),
  temporaryReserve: (seatIds) => api.post('/Seats/temporary-reserve', seatIds),
};

// Services des réservations
export const reservationService = {
  create: (reservationData) => api.post('/Reservations', reservationData),
  getById: (id) => api.get(`/Reservations/${id}`),
  getByCode: (code) => api.get(`/Reservations/code/${code}`),
  getMyReservations: () => api.get('/Reservations/my-reservations'),
  cancel: (id) => api.post(`/Reservations/${id}/cancel`),
};

// Services de paiement
export const paymentService = {
  process: (paymentData) => api.post('/Payments', paymentData),
  getById: (id) => api.get(`/Payments/${id}`),
  getByReference: (reference) => api.get(`/Payments/reference/${reference}`),
};

// Services des billets
export const ticketService = {
  getByCode: (ticketCode) => api.get(`/Tickets/${ticketCode}`),
  downloadPdf: (ticketId) => api.get(`/Tickets/${ticketId}/pdf`, { responseType: 'blob' }),
  validate: (ticketCode) => api.post(`/Tickets/${ticketCode}/validate`),
};

// Services des stades
export const stadiumService = {
  getAll: () => api.get('/Stadiums'),
  getById: (id) => api.get(`/Stadiums/${id}`),
  create: (stadiumData) => api.post('/Stadiums', stadiumData),
  update: (id, stadiumData) => api.put(`/Stadiums/${id}`, stadiumData),
  delete: (id) => api.delete(`/Stadiums/${id}`),
};

export default api;
