<div align="center">

# NMU EMMS

### Emergency Maintenance Management System

**A desktop application for organizing campus maintenance requests at New Mansoura University.**

<img src="docs/assets/dashboard-preview.svg" alt="Illustrative preview of the NMU EMMS dashboard" width="860">

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-512BD4?logo=windows&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4?logo=windows&logoColor=white)

</div>

## Overview

NMU EMMS helps university staff follow a maintenance request from submission through review, assignment, and completion. Separate administrator and technician workspaces make it easier to review incoming issues, coordinate work, and track progress across campus buildings.

The interface is built with Windows Forms and uses a navy-and-crimson visual theme. The image above is an original illustrative preview of the application, not a captured runtime screenshot.

## Features

- **Request tracking:** Follow requests through pending, approved, rejected, assigned, in-progress, and completed states.
- **Administrator workspace:** Review requests, assign technicians, browse and filter requests, and manage users and categories.
- **Building overview:** See maintenance request summaries grouped by building.
- **Technician workspace:** View assigned work and track task progress.
- **Queue and history support:** Organize review and technician work queues, with an undo option for the latest supported action.
- **Local persistence:** Store application data as JSON files alongside the running application.
- **First-run setup:** Create the initial administrator account when starting with an empty data folder; there are no default credentials.

## Technology

- C# and .NET 8
- Windows Forms
- JSON file storage
- Custom data structures for request lookup, sets, review and technician queues, and undo history

## Getting started

### Requirements

- Windows
- .NET 8 SDK

### Run from source

```powershell
git clone https://github.com/Mohamed-shakerr/EMMS.git
cd EMMS
dotnet run --project EMMS/EMMS.csproj
```

On the first launch, follow the in-app prompts to create an administrator account. Application data is created in a `DataFiles` directory next to the executable; keep that runtime data out of source control.

### Build

```powershell
dotnet build EMMS.sln --configuration Release
```

## Project layout

```text
EMMS/
├── Controls/         Reusable WinForms controls
├── Data/             JSON persistence and sample request data
├── DataStructures/   Collections and work-queue implementations
├── Forms/            Administrator, technician, and request screens
├── Helpers/          Styling, session, and formatting helpers
├── Models/           Request, user, and status models
└── Services/         Application and request workflows
```

## Contributors

- Mohamed Shaker Nasr
- Abdelsalam Mohamed Gouda
- Osama Mohamed Gouda
- Omar Mohamed Mostafa
- Omar Abdelrahim Mabrouk

---

Developed as a Data Structures (CSE111) practical project at the Faculty of Computer Science and Engineering, New Mansoura University.
