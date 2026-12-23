# Karnel Travel Guide

Aptech eProject: a travel information website for **Karnel Travels**, served at `http://www.karneltravelguide.com`.

Built with **ASP.NET Core MVC 8 (C#)**, **Entity Framework Core** and **Microsoft SQL Server**.

## Folder layout

| Folder | Contents |
| --- | --- |
| `Docs/Assignment` | The original eProject brief and student guide |
| `Docs/Requirements` | PRD (Vietnamese) and Customer Requirement Specification |
| `Docs/Planning` | Workflow page, to-do checklist, Project Plan & Task Sheet |
| `Docs/Design` | ERD, database design, algorithms, GUI standards, interface design |
| `Docs/Testing` | Unit testing checklist (79 main tests) and `Karnel_Test_Cases.xlsx` (2,008 test cases with results) |
| `Docs/Reports` | Project Report (Word and PDF), status reports, review report, final checklist, setup guide |
| `scripts` | `setup-hosts.ps1` (www.karneltravelguide.com on this PC) and `make-zip.cmd` (builds the final submission ZIP) |
| `Screenshots` | Pictures of every page (public, admin and mobile) for the Project Report |
| `Database` | SQL Server scripts: `01` schema, `02` sample data, `03` backup, `04` more places, `05` photo table, `06` gallery photos, `07` business listing requests |
| `src/KarnelTravelGuide` | The website source code |

## Quick start

1. Database: on first run the site creates `KarnelTravelDB` itself from the scripts in `Database/` (needs SQL Server LocalDB, installed with Visual Studio). Scripts `04` to `07` run again on every start and only add what is missing. To do it by hand instead, run `Database/01_create_schema.sql`, `02_seed_data.sql`, `04_more_places.sql`, `05_place_images.sql`, `06_more_place_photos.sql` and `07_business_listings.sql` in SQL Server Management Studio, in that order.
2. Check the connection string in `src/KarnelTravelGuide/appsettings.json`.
3. Open `KarnelTravelGuide.sln` in Visual Studio 2022 and press F5, or run `dotnet run --project src/KarnelTravelGuide`.
4. To use the real domain locally, follow `Docs/Reports/Setup_Guide.md`.

Admin area: `/Admin` — demo login `admin` / `Admin@123`.

## Main features

- Information pages for tourist spots, transport, hotels, restaurants, resorts and packages, with search and advanced search
- Photo galleries for hotels, restaurants and resorts (arrows, ← → keys, small photos); photos managed in the admin area
- Contact Us: booking and feedback forms; confirming a booking in the admin area emails the customer
- List your business (`/ListYourBusiness`): owners send their hotel, restaurant or resort with photos; an admin approves or rejects it under **Business requests**

Emails need an SMTP server: see `Docs/Reports/Setup_Guide.md`, section 7. Without one, they are saved in `src/KarnelTravelGuide/App_Data/OutgoingMail/`. Photo sources are listed in `Docs/Image_Credits.md`.

## Team

| Member | Role |
| --- | --- |
| A | Team leader, back-end lead |
| B | Database and content lead |
| C | Front-end and QA lead |
