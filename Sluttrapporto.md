# 📚 Sluttrapport: Kalender2025

> 🚀 Backend-prosjekt innlevert 06.05.2025

---

## 1. 🎯 Tittel og Sammendrag

**Tittel:** Kalender2025 – Din digitale planlegger

**Sammendrag:**  
Kalender2025 er en webapplikasjon utviklet i Blazor og .NET 9.0 med MySQL som database.  
Målet var å lage et personlig planleggingsverktøy med støtte for kalenderhendelser, oppgavelister, varsler og brukerinnlogging via Google.  
Teknologier som Entity Framework, Identity og SignalR ble brukt.  
Hovedutfordringer inkluderte håndtering av brukere med roller og integrasjon av autentisering.  
Resultatet er en responsiv og moderne app med rom for videreutvikling (f.eks. mobiltilpasning).
Implementere signalR for å gi sanntidsvarsler til brukeren om kommende oppgaver og hendelser fra kalender og planningboard.

---

## 2. 🧠 Innledning

**Prosjektbeskrivelse:**  
Kalender2025 skal hjelpe studenter, lærere og travle mennesker å holde orden på hverdagen.

**Behov:**  
Ingen eksisterende løsning ga en kombinasjon av enkelhet, Google-pålogging og personlig oppgaveliste på Blazor.

**Mål:**  
Bygge en komplett backend/frontend-løsning som tilbyr brukerbasert kalenderstyring, varsler og oppgaver.

**Målgruppe:**  
Primært studenter og lærere ved en fagskole, sekundært alle som liker å være organisert.

---

## 3. 🛠️ Arbeidsmetodikk og Verktøy

- **Metodikk:** Kanban-ish ("gjør én ting ferdig før du starter på tre nye"™)
- **Versjonskontroll:** Git + GitHub
- **Testing:** xUnit for enhetstester (✅ Assert all the things!)
- **CI/CD:** Manuell deploy på lokal server (plan for fremtidig automatisering finnes)
- **Kommunikasjon:** Discord-gruppe, kaffe og store mengder Google-søk.

---

## 4. 🔧 Teknologistakk og Implementasjon

- **Språk:** C# (.NET 9.0)
- **Backend-rammeverk:** ASP.NET Core Web API + Blazor Server
- **Database:** MySQL (Pomelo.EntityFrameworkCore.MySql)
- **ORM:** Entity Framework Core
- **API-design:** RESTful endpoints
- **Autentisering:**  
  - Google OAuth2  
  - ASP.NET Identity med roller
- **Distribusjon:**  
  - Lokalt på IIS Express for utvikling  
  - Planlagt fremtidig Azure-oppsett 🌩️

---

## 5. 📈 Resultater og Evaluering

- **Fungerende funksjonalitet:**  
  - Registrering / pålogging (Google + lokal)
  - Personlige oppgaver og kalenderhendelser
  - WebSocket-varsler via SignalR
- **Kalenderfunksjonalitet:**
  - Kalenderen støtter opprettelse, redigering, sletting og visning av personlige hendelser per bruker. Vi har implementert gjentakende hendelser (hver uke, annenhver uke, osv.) og lagring av disse fysisk i databasen for fremtidige visninger.
- **Testing:**  
  - Enhetstester på tjenestelagene
- **Arkitektur:**  
  - Enkel monolitt, strukturert i mapper (Data, Services, Controllers, DTOs)
- **Erfaringer:**  
  - Entity Framework migrasjoner kan være både magiske og onde samtidig.  
  - God logging (Serilog!) sparer timer med feilsøking.

---

## 6. 🏁 Konklusjon og Videre Arbeid

- **Suksesser:**  
  - Komplett fungerende produkt
  - Brukerbasert datatilgang (ingen ser andres data!)
  - Integrasjon av Google-login i Blazor Server ✔️

- **Utfordringer:**  
  - Migreringer til databasen krevde forsiktighet
  - Google-login krever korrekt Redirect URI-config

- **Anbefalinger for fremtidig arbeid:**  
  - Bedre mobilstøtte (responsive layouts)
  - CI/CD-pipeline for Azure
  - Push-varsler til mobil
  - Enda bedre UX med f.eks. drag-and-drop i kalenderen

---

# 🛠️ Teknologistack

<p align="center">
  <img src="https://img.shields.io/badge/C%23-.NET%209.0-blue.svg" alt="C# .NET 9.0" />
  <img src="https://img.shields.io/badge/MySQL-8.0-blue.svg" alt="MySQL" />
  <img src="https://img.shields.io/badge/EntityFramework-Core-green.svg" alt="Entity Framework Core" />
  <img src="https://img.shields.io/badge/Blazor-WebAssembly-purple.svg" alt="Blazor" />
  <img src="https://img.shields.io/badge/Identity-Authentication-orange.svg" alt="Identity" />
  <img src="https://img.shields.io/badge/SignalR-Real--Time-red.svg" alt="SignalR" />
  <img src="https://img.shields.io/badge/GitHub-VersionControl-black.svg" alt="GitHub" />
  <img src="https://img.shields.io/badge/xUnit-Testing-lightgrey.svg" alt="xUnit" />
</p>

---

<p align="center">
  <img src="https://media.giphy.com/media/1BXa2alBjrCXC/giphy.gif" width="300" />
</p>

> **Kalender2025:** Organiser livet ditt... eller i det minste prøv 🗓️✨

