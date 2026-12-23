# Karnel Travel Guide – Project Review and Monitoring Report

**Batch:** ______ · **Group:** ______ · **Review date:** 24/11/2026 · **Updated:** 10/12/2026 (phase 7)

## 1. Schedule: planned against actual

The Actual column uses the dates of the Git commits for each phase (see `git log`).

| Phase | Planned | Actual | Note |
| --- | --- | --- | --- |
| 1. Analysis and planning | 29 – 31 Oct | 30 Oct | Assignment, CRS, PRD and plan committed together |
| 2. Design | 1 – 5 Nov | 30 Oct | ERD, SQL scripts, algorithms, sitemap, GUI and interface documents |
| 3. Build: layout and information | 6 – 13 Nov | 30 Oct – 3 Nov | Pages on 30 Oct; build, LocalDB and hosts-script fixes on 2 Nov; photos on 3 Nov |
| 4. Build: search, contact, admin | 14 – 20 Nov | 30 Oct | Search, Contact Us and admin pages |
| 5. Testing | 21 – 24 Nov | 30 Oct – 10 Dec | Review fixes 30 Oct; full test run 2 Dec (57/59 passed, UT-95 fixed); new tests for each later feature |
| 6. Documents and ZIP | 25 – 27 Nov | 10 Dec (documents) | Documents updated; backup, report assembly, ZIP and submission still to do |
| 7. Added features (not in the first plan) | – | 30 Nov – 10 Dec | More places and photos, automatic database setup, booking email, photo galleries, dashboard links, List your business |

## 2. Requirements coverage

| Requirement | Where it is met | Tested by |
| --- | --- | --- |
| FR-01 URL | `scripts/setup-hosts.ps1`, launch profile `karneltravelguide.com` | UT-01 |
| FR-02, FR-03 Menu | `Views/Shared/_Layout.cshtml` | UT-02 – UT-04 |
| FR-10, FR-11 Home | `HomeController.Index` | UT-10 – UT-12 |
| FR-20, FR-21 About Us | `HomeController.About` | UT-20, UT-21 |
| FR-30 – FR-35 Search | `SearchController` | UT-30 – UT-42 |
| FR-40 – FR-47 Information | `InformationController` | UT-50 – UT-57 |
| FR-50 – FR-54 Contact Us | `ContactController` | UT-60 – UT-71 |
| FR-49 Photo gallery | `InformationController.GalleryOf`, `Views/Information/Detail.cshtml`, `site.js` | UT-99 |
| FR-57 Booking confirmation email | `BookingsController.UpdateStatus`, `Services/EmailSender.cs`, `BookingEmails.cs` | UT-88 |
| FR-60 – FR-63 Admin | `Areas/Admin` | UT-80 – UT-92 |
| FR-64 Photos in admin | `PlaceImagesController`, `PlacePhotoStore`, PlacePhotos view component | UT-97, UT-98, UT-100, UT-101 |
| FR-65 Dashboard links | `Areas/Admin/Views/Dashboard/Index.cshtml` | UT-110 |
| FR-66 Review listing requests | `Areas/Admin/Controllers/BusinessListingsController.cs` | UT-106, UT-107, UT-109 |
| FR-67 – FR-69 Low feedback, star filter, alert and replies | `FeedbacksController`, `ContactController`, `FeedbackEmails.cs`, dashboard tiles | UT-111 – UT-115 |
| FR-70 – FR-74 List your business | `ListYourBusinessController`, `Views/ListYourBusiness` | UT-102 – UT-105, UT-108 |
| NFR-01 Comments | all source files | UT-95 |
| NFR-07 Parameterised queries, hashed password | EF Core, `PasswordHasher` | UT-96, UT-81 |

## 3. Test summary

| Area | Tests | Passed | Failed | Fixed and re-tested |
| --- | --- | --- | --- | --- |
| Navigation and layout | 6 | 6 | 0 | – (UT-01 run on 10/12 after the hosts script) |
| Home and About Us | 5 | 5 | 0 | – |
| Search | 13 | 13 | 0 | – |
| Information | 8 | 8 | 0 | – |
| Contact Us | 12 | 12 | 0 | – |
| Admin (incl. photos, List your business and feedback) | 33 | 33 | 0 | UT-93 (login page links), UT-106 (link after approval) |
| Code standards | 2 | 2 | 0 | UT-95 (missing comments) |
| **Total** | **79** | **79** | **0** | – (UT-115 alert email confirmed in the staff mailbox on 16/12) |

### 3.1 Extended test run (21 – 23/12/2026)

After the checklist above, the test cases were extended to **2,008** and all of them were run by hand in the browser on the PC (`http://localhost:5080`). They are kept in `Docs/Testing/Karnel_Test_Cases.xlsx` (sheets *Summary*, *Test Cases*, *Bugs*, *Requirements*), numbered UT-0001 – UT-2008; the column *Old ID* links them to the 79 tests above.

What was added: wrong-input tests on every form field (empty, too short, too long, limits such as 0 / 1 / 50 / 51), attacks (secret files, path traversal, admin pages without login, SQL injection, XSS, CSRF, open redirect, mass assignment, upload attacks, email header injection, flooding), and data-driven checks over every place, city, route pair, link and image (prices, rooms left and stars on each detail page match Admin; every link opens; every picture loads).

| Module | Tests | Pass | Fail | Blocked |
| --- | --- | --- | --- | --- |
| Navigation and layout | 325 | 325 | 0 | 0 |
| Home and About Us | 10 | 10 | 0 | 0 |
| Search | 383 | 380 | 3 | 0 |
| Information pages | 702 | 702 | 0 | 0 |
| Contact Us | 294 | 292 | 2 | 0 |
| Admin | 169 | 166 | 2 | 1 |
| Code standards | 28 | 25 | 0 | 3 |
| Security (attacks) | 97 | 93 | 4 | 0 |
| **Total** | **2,008** | **1,993 (99.5 %)** | **11** | **4** |

The extended run found **32 bugs**. The 21 that matter (2 High, 8 Medium, 11 Low) were fixed in commit `de076bc` and re-tested on 23/12/2026; they are marked *Pass after fix*. The 11 tests that still fail are Low bugs kept as known limitations (section 4, items 14 – 15). The 4 blocked tests need SQL Server Management Studio or Visual Studio on the PC (or a case the website cannot create).

## 4. Issues and decisions

| # | Issue | Decision | Owner |
| --- | --- | --- | --- |
| 1 | The assignment lists old versions (J2SDK 1.4, SQL Server 2000) | Use ASP.NET Core 8 and SQL Server 2019 as the permitted .NET and SQL Server options | A |
| 2 | One booking can point to five service tables | Store ServiceType + ServiceId; check in code (A5) | B |
| 3 | When to reduce availability | Only when staff mark a booking Contacted (A8) | A |
| 4 | Photo licences | Use free-licence photos; placeholder image when missing | C |
| 5 | A new PC has no database | The site creates `KarnelTravelDB` from the scripts on first run; scripts 04 – 07 run on every start and only add what is missing | A |
| 6 | Confirmation email needs an SMTP password | Keep it in `appsettings.local.json`, which Git ignores; without SMTP the email is saved as an `.eml` file | A |
| 7 | One photo per place was not enough | Table PlaceImages (PlaceType + PlaceId, like Bookings); main photo stays in ImageUrl | B |
| 8 | Gallery photos first showed the city, not the place | Replaced with photos of each hotel, restaurant or resort; sources in `Docs/Image_Credits.md` | C |
| 9 | Owners want to add their own business | "List your business" form + admin review; nothing is public until approved | A |
| 10 | Photos supplied by the team have no recorded source or licence | Noted in `Docs/Image_Credits.md`; check or replace before real publishing | C |
| 11 | Link after approving a request opened a 404 page | Found by UT-106; the detail action is `Information/Hotel/{id}`, link fixed | A |
| 12 | Low ratings were easy to miss among other feedback | Low ratings not read yet go first with a red border; dashboard tile; staff reply by email and the reply is kept (A12) | A |
| 13 | The extended test run (section 3.1) found 32 bugs | Fixed the 2 High, 8 Medium and 11 of the Low ones (commit `de076bc`): search keyword cut to 100 characters (a 4,000-character keyword gave an error page); stricter email check; form text trimmed before it is checked; names, subject and address on one line; a visitor can no longer change a customer's name or phone just by using their email; a place with open bookings cannot be deleted and a booking for a deleted place cannot be confirmed; admin login locked for 5 minutes after 5 wrong passwords; security headers added and the server name hidden; admin tables scroll inside their box on phones | A |
| 14 | Known limitations (Low, not fixed) | No limit on how often a form can be sent; travel dates have no upper limit (e.g. 2100); a price or quantity too big to read is ignored instead of refused; the duplicate-name check does not see double spaces; Image URL in the admin forms accepts any text; a file that only starts like a GIF is accepted as a photo; a city name typed as a keyword finds nothing | A |
| 15 | Requests changed by hand (browser tools) | Sending a city id that does not exist, or an id on *Add*, gives an error page instead of a message; nothing is saved. Run the site with the **Production** profile for the demo so error details are never shown (in Development the full error is displayed) | A |

## 5. Lessons learned

- Writing the test cases with each feature (UT-97 – UT-109) found two problems before users did: the 404 link after approving a request, and the menu wrapping onto two lines on 1024 px screens.
- Real content takes longer than code: every photo had to be checked so that it shows the place itself, and its source recorded.
- Testing wrong input and attacks, not only the normal path, found the bugs that mattered most: a 4,000-character search keyword crashed the search page, and a customer's details could be overwritten by anyone who knew their email. Data-driven checks (every place, link and picture) found none, which shows the content itself was consistent.
- Keep secrets out of Git from the start (`appsettings.local.json`), and create the database automatically so the site runs straight after cloning on another PC.

## 6. Sign-off

| Role | Name | Signature | Date |
| --- | --- | --- | --- |
| Team leader (A) | | | |
| Member B | | | |
| Member C | | | |
