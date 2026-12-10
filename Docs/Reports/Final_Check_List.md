# Karnel Travel Guide – Final Check List

Tick every line before uploading. **Only one submission is allowed per group**, so nothing can be added afterwards.

## Website

- [ ] `Database/01_create_schema.sql`, `02_seed_data.sql` and `04` to `07` run without errors on a clean SQL Server
- [ ] The site builds with no errors (`dotnet build`)
- [ ] http://www.karneltravelguide.com opens the Home Page (hosts script + port 80 profile)
- [ ] Every menu link works; no 404 from the menu or footer
- [ ] All tests in `Docs/Testing/Unit_Testing_Checklist.md` are Pass
- [ ] Admin login works with the credentials in the setup guide
- [ ] Photos are in `wwwroot/images/` with the names from the database; every hotel, restaurant and resort shows its gallery
- [ ] A confirmed booking and a "List your business" request each produce an email (sent, or saved in `App_Data/OutgoingMail`)
- [ ] A "List your business" request can be approved and the place appears on the website
- [ ] Every code file has comments

## Project Report (in this order)

- [ ] Certificate of Completion
- [ ] Table of Contents
- [ ] Problem Definition (`Docs/Requirements/CRS.md`, section 2)
- [ ] Customer Requirement Specification (`Docs/Requirements/CRS.docx`)
- [ ] Project Plan (`Docs/Planning/Project_Plan_and_Task_Sheet.docx`)
- [ ] E-R Diagrams (`Docs/Design/ERD.png`, drawn from `ERD.dot`; `Database_Design.md`) – 14 tables
- [ ] Algorithms (`Docs/Design/Algorithms.md`)
- [ ] GUI Standards Document (`Docs/Design/GUI_Standards.md`)
- [ ] Interface Design Document (`Docs/Design/Interface_Design.md`, `Sitemap_and_Wireframes.md`)
- [ ] Task Sheet (`Docs/Planning/Project_Plan_and_Task_Sheet.docx`)
- [ ] Project Review and Monitoring Report (`Docs/Reports/Project_Review_and_Monitoring_Report.md`)
- [ ] Unit Testing Check List, filled in (`Docs/Testing/Unit_Testing_Checklist.md`)
- [ ] Final Check List (this file, ticked)

## ZIP file

- [ ] Database backup made with `Database/03_backup_database.sql` → `KarnelTravelDB.bak`
- [ ] Setup guide with login credentials (`Docs/Reports/Setup_Guide.md`)
- [ ] eProjects Feedback Form filled in
- [ ] Screenshots of every page in `Screenshots/`
- [ ] `bin/`, `obj/` and `.vs/` folders removed
- [ ] ZIP named `<Batch>_<Group>_KarnelTravelGuide.zip`
- [ ] ZIP unzipped and run on another PC
- [ ] Email subject starts with `PROJECT SUBMISSION:`
