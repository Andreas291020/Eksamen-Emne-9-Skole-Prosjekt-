## Oppsett for utvikling

1. Kopier `appsettings.json` → `appsettings.Development.json`.
2. Kjør "DATABASE QUERY.html" i en query til databasen.
3. Legg inn din egen connection string + Google-nøkler.
4. Kjør prosjektet med MySQL på port 3066 (eller endre port).
5. Første gang du starter prosjektet vil databasen bli migrert og roller opprettes automatisk.
6. Logg inn med en admin-epost for å få tildelt rollen som admin og vanlig bruker for å få user. 


# 📅 Kalender2025 – Blazor Server App

Et semesterprosjekt laget med ❤️ av Joachim, Jan-Roger & Andreas. En moderne kalender- og oppgaveapplikasjon med:
- Google-innlogging via ASP.NET Core Identity
- Rollebasert tilgang (Admin / Bruker)
- SignalR-varsler
- SendGrid-integrasjon (valgfritt)
- MySQL som database

---

## 🔧 Krav for å kjøre prosjektet

Før du starter, sørg for at følgende er installert:

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) (brukes med port `3066`)
- Visual Studio / Rider / VS Code
- **Google-konto** for å logge inn

---

## 🚀 Kom i gang

### 1. Klon prosjektet

```bash
git clone https://github.com/DinBruker/Eksamen-Emne-9-Skole-Prosjekt-.git
cd Kalender2025
