# MisterTicket Frontend - React

Frontend React pour l'application de réservation de billets MisterTicket.

## 🚀 Installation

```bash
# Installer les dépendances
npm install

# Lancer le serveur de développement
npm run dev

# Construire pour la production
npm run build
```

## 📝 Configuration

Assurez-vous que le backend API est lancé sur `http://localhost:5000`.

## 🎯 Fonctionnalités

- ✅ Authentification JWT (Login/Register)
- ✅ Liste des événements
- ✅ Détail d'un événement avec zones tarifaires
- ✅ Réservation de sièges avec carte interactive
- ✅ Paiement fictif
- ✅ Profil utilisateur avec historique des réservations
- ✅ Annulation de réservations

## 🔑 Comptes de test

- **Client** : `client@misterticket.com` / `Client123!`
- **Organisateur** : `organizer@misterticket.com` / `Organizer123!`
- **Admin** : `admin@misterticket.com` / `Admin123!`

## 🛠️ Technologies

- React 18
- React Router DOM
- Axios
- SignalR Client (pour temps réel)
- CSS moderne

## 📁 Structure

```
src/
├── components/     # Composants réutilisables
├── pages/          # Pages de l'application
├── services/       # Services API
├── contexts/       # Contextes React (Auth, etc.)
└── utils/          # Utilitaires
```
