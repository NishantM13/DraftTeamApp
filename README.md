# Draft Team App

This project is a monorepo containing both the **frontend** (React + Vite) and **backend** (.NET) for the Draft Team application.

---

## Project Structure
- `/DraftTeamFrontend` → React + Vite client
- `/DraftTeam` → .NET backend API

---

## Getting Started

### Frontend
```bash
cd DraftTeamFrontend
npm install
npm run dev
```
Runs the React app locally.

### Backend
```bash
cd DraftTeam
dotnet restore
dotnet run
```
Runs the .NET API.

---

## Environment Variables
- Place secrets in `.env` files (ignored by Git).

```env
ConnectionStrings__DefaultConnection=
Jwt__Key=
Frontend__Url=

```

---


