# Karnel Travel Guide – Final Check List

Tick every line before uploading. **Only one submission is allowed per group**, so nothing can be added afterwards.

## Website

- [ ] `Database/01_create_schema.sql`, `02_seed_data.sql` and `04` to `07` run without errors on a clean SQL Server
- [x] The site builds with no errors (`dotnet build`)
- [x] http://www.karneltravelguide.com opens the Home Page (hosts script + port 80 profile)
- [x] Every menu link works; no 404 from the menu or footer
- [x] All tests in `Docs/Testing/Unit_Testing_Checklist.md` are Pass (79 of 79)
- [x] Extended test cases in `Docs/Testing/Karnel_Test_Cases.xlsx` run: 1,993 of 2,008 Pass; the 11 failing ones are known Low limitations and 4 are blocked (Review report 3.1)
- [ ] For the demo, run the site with the **Production** profile (no error details shown)
- [x] Admin login works with the credentials in the setup guide
- [x] Photos are in `wwwroot/images/` with the names from the database; every hotel, restaurant and resort shows its gallery
- [x] A confirmed booking and a "List your business" request each produce an email (sent, or saved in `App_Data/OutgoingMail`)
- [x] A "List your business" request can be approved and the place appears on the website
- [x] Every code file has comments

## Project Report (in this order)

All parts below are assembled in `Docs/Reports/Project_Report.docx` and `Project_Report.pdf` (107 pages, rebuilt 23/12/2026). Fill in the names, Batch, Group and signatures on the cover and the Certificate page before printing.

- [ ] Certificate of Completion (page 2: names, enrollment numbers and signatures still to fill in)
- [x] Table of Contents
- [x] Problem Definition (`Docs/Requirements/CRS.md`, section 2)
- [x] Customer Requirement Specification (`Docs/Requirements/CRS.docx`)
- [x] Project Plan (`Docs/Planning/Project_Plan_and_Task_Sheet.docx`)
- [x] E-R Diagrams (`Docs/Design/ERD.png`, drawn from `ERD.dot`; `Database_Design.md`) – 14 tables
- [x] Algorithms (`Docs/Design/Algorithms.md`)
- [x] GUI Standards Document (`Docs/Design/GUI_Standards.md`)
- [x] Interface Design Document (`Docs/Design/Interface_Design.md`, `Sitemap_and_Wireframes.md`)
- [x] Task Sheet (`Docs/Planning/Project_Plan_and_Task_Sheet.docx`)
- [x] Project Review and Monitoring Report (`Docs/Reports/Project_Review_and_Monitoring_Report.md`)
- [x] Unit Testing Check List, filled in (`Docs/Testing/Unit_Testing_Checklist.md`)
- [ ] Final Check List (this file, ticked)

## ZIP file

Double-click `scripts\make-zip.cmd`: it asks for Batch and Group, copies the source code (without `bin`, `obj`, `.vs`, `.git`, `App_Data` and `appsettings.local.json`), the database backup, all documents with `LoginCredentials.txt`, the screenshots and the Feedback Form, checks that no password is inside, and saves `<Batch>_<Group>_KarnelTravelGuide.zip` next to the project folder.


- [x] Database backup made with `Database/03_backup_database.sql` → `KarnelTravelDB.bak` (10/12/2026)
- [x] Setup guide with login credentials (`Docs/Reports/Setup_Guide.md`)
- [ ] eProjects Feedback Form filled in
- [x] Screenshots of every page in `Screenshots/` (35 pictures: public pages, admin pages, mobile; taken 10/12/2026)
- [ ] `bin/`, `obj/` and `.vs/` folders removed (done by `make-zip.cmd`)
- [ ] ZIP named `<Batch>_<Group>_KarnelTravelGuide.zip`
- [ ] ZIP unzipped and run on another PC
- [ ] Email subject starts with `PROJECT SUBMISSION:`
