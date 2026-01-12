# Visual__Basic__Demo — Case & Invoice Manager (VB.NET / WinForms / SQL)

Kleines Demo-Projekt, das eine typische interne Desktop-Anwendung im operativen Umfeld simuliert:
**datenbanknahe Bearbeitung**, **Status-Workflow**, **Audit-Trail** und **robustes Fehler-Logging** – mit Fokus auf Wartung/Support.

## Features
- 🔎 **Suche & Filter** (Customer, InvoiceNo, Status)
- 🧾 **Listenansicht** (DataGridView) mit relevanten Feldern
- ✏️ **Bearbeiten** eines Falls (Note + Statuswechsel)
- 🔁 **Status-Workflow**: `Draft → Checked → Released` (Released kann nicht zurückgesetzt werden)
- 🧾 **AuditLog** in der DB (StatusChange/Update/Error inkl. User & Timestamp)
- 🪵 **Fehler-Logging**: DB (AuditLog) + lokale Log-Datei
- 📤 **CSV-Export** der aktuellen Trefferliste

## Tech Stack
- **VB.NET** + **WinForms** (.NET Framework 4.8)
- **SQL Server LocalDB** (oder SQL Server)
- **ADO.NET** (parametrisierte Queries)
- Schichtenstruktur: **UI → Service → Data/Repository → Logging**

## Projektstruktur
