# 🎫 MisterTicket

Système moderne de réservation de billets pour événements sportifs et culturels.

## 🚀 Tech Stack

**Backend**
- .NET 8 + Entity Framework Core + SQL Server
- JWT Authentication + SignalR (temps réel)
- BCrypt, QRCoder, iTextSharp

**Frontend**
- React 18 + Vite
- React Router + Axios
- Context API

## ⚡ Démarrage rapide

### Backend

```bash
cd MisterTicket.API
dotnet restore
dotnet ef database update
dotnet run
```

📍 API : `http://localhost:5000` | Swagger : `http://localhost:5000/swagger`

### Frontend

```bash
cd misterticket-frontend
npm install
npm run dev
```

📍 App : `http://localhost:5173`

## 🔑 Comptes de test

| Email | Password | Rôle |
|-------|----------|------|
| `admin@misterticket.com` | `Admin123!` | Admin |
| `organizer@misterticket.com` | `Organizer123!` | Organisateur |
| `client@misterticket.com` | `Client123!` | Client |

## ✨ Fonctionnalités

- 🔐 **Authentification** : JWT avec 3 rôles (Admin, Organisateur, Client)
- 🏟️ **Gestion** : Stades, événements, zones tarifaires
- 🪑 **Réservation** : Sélection de sièges avec blocage temporaire (15 min)
- ⚡ **Temps réel** : Mise à jour instantanée via SignalR
- 💳 **Paiement** : Simulation de paiement fictif
- 🎟️ **Billets** : Génération PDF + QR Code

## 📂 Structure

```
Net-Web4-Project/
├── MisterTicket.API/              # Backend .NET 8
├── MisterTicket.Domain/           # Entités métier
├── MisterTicket.Application/      # DTOs & Interfaces
├── MisterTicket.Infrastructure/   # Services & Data
└── misterticket-frontend/         # Frontend React
```

## 🛠️ Configuration

**appsettings.json** (Backend)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MisterTicketDb;..."
  },
  "Jwt": {
    "SecretKey": "YourSecretKey123...",
    "ExpirationMinutes": "43200"
  }
}
```

## 🎨 Interface

- **Thème** : Anime Harmony (palettes douces inspirées J-Pop/Anime)
- **Fond** : Dégradé blanc/bleu léger
- **Sièges** : Colorés selon leur zone tarifaire
- **Design** : Cartes propres avec ombres légères

## 📱 Pages

- 🏠 Accueil : Liste des événements
- 🔐 Login/Register : Authentification
- 🎭 Événements : Gestion CRUD (Admin/Organisateur)
- 🏟️ Stades : Gestion des salles (Admin)
- 🪑 Réservation : Sélection interactive de sièges
- 💳 Paiement : Simulation de paiement
- 👤 Profil : Historique des réservations
- 📊 Dashboard : Statistiques (Admin/Organisateur)

## 🔗 API Endpoints

**Auth** : `/api/Auth/login`, `/api/Auth/register`  
**Events** : `/api/Events`, `/api/Events/{id}`, `/api/Events/my-events`  
**Stadiums** : `/api/Stadiums`, `/api/Stadiums/{id}`  
**Seats** : `/api/Seats/availability/{eventId}`  
**Reservations** : `/api/Reservations`, `/api/Reservations/my-reservations`  
**Payments** : `/api/Payments`  
**Tickets** : `/api/Tickets/{ticketCode}/pdf`

## 📄 Licence

Projet éducatif - .NET IV & Web IV

---

**MisterTicket** - La billetterie en toute simplicité ✨
