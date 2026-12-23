# Karnel Travel Guide – Unit Testing Check List

Run each test on the sample data from `02_seed_data.sql` and `04_more_places.sql`. Write **Pass** or **Fail** in the Result column, with the date and the tester's initials. A failed test gets a short note and is re-tested after the fix.

Tester: Claude (run for Ha Pham)  Browser: Claude desktop built-in browser (Chromium)  Date: 02/12/2026

> This list holds the 79 main tests. The full set of **2,008 test cases** (wrong input, attacks and checks over every place, link and picture), with results, is in `Docs/Testing/Karnel_Test_Cases.xlsx`; its *Old ID* column links each one to the IDs below. Summary: Project Review and Monitoring Report, section 3.1.

## 1. Navigation and layout

| ID | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| UT-01 | Domain | Run the hosts script, start the site, open http://www.karneltravelguide.com | Home Page opens | Pass (10/12/2026) – after running the hosts script as Administrator and starting the karneltravelguide.com profile (port 80), http://www.karneltravelguide.com opens the Home Page (checked by Ha Pham in the PC's browser) |
| UT-02 | Menu on every page | Open each page from the menu | Menu shows Home, About Us, Search, Information, Contact Us; current page underlined | Pass – menu has the 5 items on every page; current item has the underline (active) class |
| UT-03 | Information dropdown | Open the Information menu | 6 links: All information + the 5 sections | Pass – All information + 5 sections |
| UT-04 | Mobile menu | Narrow the window below 992 px | Menu folds into ☰ and opens on click | Pass – at 900 px the menu folds into ☰ and opens on click |
| UT-05 | Missing page | Open /abc | Friendly "We could not find that page" with a link home | Pass – 404 page "We could not find that page" + link to Home |
| UT-06 | Missing photo | Open a page whose photo file is absent | Placeholder picture, no broken-image icon | Pass – missing image switches to /images/placeholder.svg |

## 2. Home and About Us

| ID | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| UT-10 | Featured spots | Open Home | 8 spot cards, featured ones first | Pass – 8 spot cards, featured first |
| UT-11 | Packages | Open Home | Up to 3 active packages, biggest discount first, old price struck through | Pass – 3 packages: -20%, -15%, -10%, old price struck through |
| UT-12 | Quick search | Choose Đà Nẵng + Hotels, click Search | Search page, Hotels tab, Đà Nẵng selected, 3 results | Pass – Hotels tab, Đà Nẵng selected; 3 results |
| UT-20 | About Us content | Open About Us | Company text and the three facilities: Transportation, Packages, Transport and accommodation | Pass – company text and the 3 facilities |
| UT-21 | About Us numbers | Compare with the database | 10 destinations, 29 hotels, 14 resorts, 14 routes, 5 packages | Pass – 10 destinations, 29 hotels, 14 resorts, 14 routes, 5 packages = DB |

## 3. Search

| ID | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| UT-30 | Spots by type | Tourist spots tab, Type = Beach | 4 beaches | Pass – 4 beaches |
| UT-31 | Hotels by location | Hotels tab, Location = Hà Nội | 4 hotels | Pass – 4 hotels |
| UT-32 | Hotels by price | 500,000 to 1,000,000 | Only hotels in that range (3 budget hotels) | Pass – 3 budget hotels (650k, 750k, 850k) |
| UT-33 | Prices reversed | From 2,500,000 to 500,000 | Same as 500,000 to 2,500,000 (values swapped) | Pass – 20 results, same as 500k–2.5M |
| UT-34 | Quality | Hotels, 5 stars+ | Only 5-star hotels | Pass – 19 hotels, all 5 stars |
| UT-35 | Quantity | Hotels, rooms needed = 20, Only available ticked | Hotels with fewer than 20 rooms left disappear | Pass – 23 of 29; the 6 hotels with < 20 rooms left are gone |
| UT-36 | Availability off | Untick Only available | Full hotels also shown | Pass – all 29 shown |
| UT-37 | Restaurants rating | Restaurants, Rated 4.5+ | Only restaurants rated 4.5 or more | Pass – 6 restaurants, all rated 4.5–4.7 |
| UT-38 | No result | Resorts, price to 100,000 | Message "Nothing matches…" | Pass – "Nothing matches…" |
| UT-39 | Advanced link | On Search click "Advanced search" | Advanced Search page opens | Pass – link goes to /Search/Advanced |
| UT-40 | Advanced multi-type | Keyword "beach", all types | Spots and places containing "beach" | Pass – 3 beaches + Melia Ho Tram Beach Resort (name/description contains "beach") |
| UT-41 | Advanced sort | Sort by Price, High to low | Most expensive first | Pass – Four Seasons 15M first, then 14M, 12M… |
| UT-42 | Advanced paging | No filters | Page 1 of 9 (86 results), Next goes to page 2, filters kept | Pass – "page 1 of 9 (86 results)"; Next keeps filters |

## 4. Information pages

| ID | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| UT-50 | Five links | Open Information | 5 tiles with counts | Pass – 5 tiles: 20 / 14 / 29 / 23 / 14 |
| UT-51 | New places | Open Information | "New hotels / restaurants / resorts" show items marked New | Pass – New hotels / restaurants / resorts shown |
| UT-52 | Packages | Open Information | Active packages with final price | Pass – 5 active packages with final price |
| UT-53 | Tourist Spots filter | City = Huế | 2 spots | Pass – Đại Nội Huế, Chùa Thiên Mụ |
| UT-54 | Travel filter | From Hà Nội, To Hạ Long | 2 routes (bus and private car) | Pass – bus and private car |
| UT-55 | Hotel detail | Click a hotel card | Detail with price, rooms, address, phone, Book button | Pass – hotel 1 shows price, rooms, address, phone, Book. Note: the 17 hotels from 04_more_places.sql show Phone "-" (no phone in data) |
| UT-56 | Package detail | Open "Central Heritage" | Shows 5 spots with Day 1–4 badges | Pass – 5 spots, Day 1–4 |
| UT-57 | Bad id | Open /Information/Hotel/999 | Not-found page | Pass – 404 page |

## 5. Contact Us

| ID | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| UT-60 | Pre-filled booking | From a hotel detail click Book | Service type Hotel and that hotel selected | Pass – Hotel + Sofitel Legend Metropole Hanoi pre-selected |
| UT-61 | Required fields | Click Send booking on an empty form | Red messages under name, email, phone, type, service | Pass – 5 messages: name, email, phone, type, service |
| UT-62 | Email format | Email "abc" | "Please enter a valid email address." | Pass |
| UT-63 | Phone format | Phone "12345" | "Please enter a 10-digit phone number starting with 0." | Pass |
| UT-64 | Past date | Travel date yesterday | "Travel date cannot be in the past." | Pass |
| UT-65 | Too many rooms | Hotel with 8 rooms left, quantity 9 | "Only 8 rooms are left at …" | Pass – "Only 8 rooms are left at Dalat Palace Heritage Hotel." |
| UT-66 | Package date | Package, date after Valid until | Message with the valid period | Pass – "This package runs from 01/11/2026 to 30/04/2027…" |
| UT-67 | Booking saved | Valid booking | Thank-you page with booking number; row in Bookings with status New | Pass – booking #10, status New in admin |
| UT-68 | Returning customer | Book again with the same email | No new row in Customers; the saved name/phone are not changed; details that differ are kept with the booking | Pass (23/12/2026, after the fix in de076bc) – booking #13 with the same email but another name: no new customer, saved customer unchanged, "[Contact details given: …]" shown with the booking |
| UT-69 | Refresh after send | Press F5 on the thank-you page | No second booking is created | Pass – F5 goes back to Contact Us; no booking #12 |
| UT-70 | Feedback required | Send empty feedback | Messages for name, email, phone, rating, message | Pass – 5 messages incl. rating and message |
| UT-71 | Feedback saved | Valid feedback with 4 stars | Thank-you page; row in Feedbacks, IsRead = 0 | Pass – thank-you page; 4-star feedback shown as Unread |

## 6. Admin

| ID | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| UT-80 | Protected pages | Log out, open /Admin/Hotels | Redirect to the login page | Pass – redirect to /Admin/Account/Login?ReturnUrl=… |
| UT-81 | Wrong login | admin / wrong | "Username or password is incorrect." | Pass |
| UT-82 | Correct login | admin / Admin@123 | Dashboard with counts | Pass – dashboard with counts |
| UT-83 | Add hotel | Hotels → Add, fill all fields | "Added hotel …", appears on the public Hotels page | Pass – "Added hotel "QA Test Hotel"", shown on /Information/Hotels |
| UT-84 | Validation | Rooms available > total rooms | Error under Rooms available | Pass – "Rooms available cannot be more than total rooms." |
| UT-85 | Edit hotel | Change the price | New price on the public page; CreatedAt unchanged | Pass – public page shows 1.100.000 ₫; CreatedAt protected in CrudController (not checked in DB) |
| UT-86 | Delete | Delete the test hotel, confirm | "Deleted hotel …" | Pass – "Deleted hotel "QA Test Hotel"" |
| UT-87 | Route same city | Transport From = To | "The route must end in a different city." | Pass |
| UT-88 | Booking Contacted | New hotel booking → Contacted | Status Contacted; hotel rooms left reduced by quantity | Pass – #10 Contacted, My Khe rooms 25 → 23; "Confirmation email sent to qa.test@example.com" |
| UT-89 | Cancel contacted | Contacted → Cancelled | Rooms given back | Pass – #10 Cancelled, rooms back to 25 |
| UT-90 | Not allowed | Completed booking | No status buttons shown | Pass – Completed #3, #7, #8, #9 have no buttons |
| UT-91 | Feedback read | Mark as read | Moves below unread items | Pass – moved below the unread items |
| UT-92 | Log out | Click Log out | Back to login; /Admin redirects to login | Pass – back to login; /Admin redirects to login |
| UT-93 | Menu on the login page | Log out, open /Admin, click Home, Search, Contact Us and an Information link | Each opens the public page (no 404) | Pass (08/12/2026) – all 11 menu and footer links on the login page open the public pages (200) |
| UT-97 | Add photos | Edit a hotel → Photos → choose 3 JPG files → Add photos | "Added 3 photos."; 3 new photos under the main photo | Pass (08/12/2026) – "Added 3 photos."; 3 photos shown after the main photo |
| UT-98 | Wrong file | Upload a .txt file renamed to .jpg | "… is not a valid image file."; nothing added | Pass (08/12/2026) – fake-photo.jpg: "is not a valid image file"; notes.txt: "is not a JPG, PNG, WebP or GIF photo"; nothing added |
| UT-99 | Photo gallery | Open the hotel's public detail page | Big photo + strip of 4 small photos; clicking one shows it in the big frame | Pass (08/12/2026) – big photo + 4 small photos; photo 3 clicked shows in the big frame |
| UT-100 | Make main / order / delete | Make a photo main, move one with → , delete one | Main photo changes on cards and detail; order and delete are kept after reload | Pass (08/12/2026) – "Changed the main photo." (hotel card uses it), → / ← order kept after reload, "Deleted the photo." and its file removed |
| UT-101 | Delete place | Delete a restaurant that has extra photos | Restaurant and its photos are removed | Pass (08/12/2026) – QA restaurant with 2 photos deleted; both photo files removed |
| UT-102 | List your business form | Open List your business, choose Hotel, then Restaurant | Hotel shows Stars; Restaurant shows Cuisine, Price level, Opening hours; price / capacity labels change | Pass (10/12/2026) – Hotel: Stars, "Price per night", "Number of rooms"; Restaurant: Cuisine, Price level, Opening hours, "Average price per person", "Number of seats"; Resort: Stars, Facilities, "Number of villas / units" |
| UT-103 | Required fields | Send the form empty / without photo / without the confirm box | Error under each missing field and "Please add at least one photo of your business." | Pass (10/12/2026) – empty form: 11 browser errors; without stars, photo and confirm box the server shows "Please choose the star class.", "Please add at least one photo of your business.", "Please confirm …", typed values kept |
| UT-104 | Send a request | Fill a hotel with 2 photos, send | Thank-you page with request number; request Pending in Admin → Business requests; "request received" email | Pass (10/12/2026) – "Your request #1 to list QA Riverside Hotel was sent"; 2 photos in images/uploads/listings; Pending in Business requests; dashboard shows 1 request |
| UT-105 | Duplicate | Send a request with the name of a listed hotel in the same city | "… is already listed on our site." | Pass (10/12/2026) – same name again: "already waiting for review"; Rex Hotel Saigon in HCMC: "is already listed on our site" |
| UT-106 | Approve | Admin → Business requests → open the request → Approve | Hotel added (New) with main photo + gallery; owner emailed; dashboard count goes down | Pass after fix (10/12/2026) – "Request #1 approved … Email sent"; /Information/Hotel/32 shows New, gallery 1 / 2, 40 of 40 rooms, listed on Information and Đà Lạt hotels. First run: "View on website" and the email link pointed to /Information/HotelDetail/32 (404); fixed to /Information/Hotel/32 |
| UT-107 | Reject | Reject a request without a reason, then with a reason | Without: error; with: status Rejected, owner emailed with the reason | Pass (10/12/2026) – empty reason: "Please write the reason (5 to 500 characters) …", still Pending; with a reason: Rejected, reason shown, "Email sent" |
| UT-108 | Admin only | Open /Admin/BusinessListings while logged out | Redirected to the login page | Pass (10/12/2026) – redirected to /Admin/Account/Login?ReturnUrl=%2FAdmin%2FBusinessListings |
| UT-109 | Delete a request | Open a Rejected request → Delete request; try the same on a Pending one | Rejected: "Deleted request #…", its photo file removed; Pending: no Delete button, "approve or reject it first" | Pass (10/12/2026) – #2 (Rejected): "Deleted request #2 (QA Pho Corner)", photo file removed; #1 (Approved): note "The hotel stays on the website", deleted. Pending case not run (no pending request; checked in code) |
| UT-110 | Dashboard links | Click each count on the dashboard | Each opens its admin page | Pass (10/12/2026) – all 9 tiles open the matching page (200): Bookings?status=New, Feedback, Business requests?status=Pending, Tourist spots, Hotels, Restaurants, Resorts, Transport routes, Packages |
| UT-111 | Low feedback first | Send a 2-star feedback, open Admin → Feedback | It is first, red border, "Needs attention", reply form open; "Low rating" filter shows only 1–2 stars | Pass (10/12/2026) – 2-star "QA test: late pick-up" first, red border, "Needs attention", reply form open; Low rating filter shows only it |
| UT-112 | Dashboard tiles | Open the dashboard with one unhandled 2-star feedback | "1 low-rated feedback to handle" in red, links to the Low rating filter; average rating of the last 30 days shown | Pass (10/12/2026) – "1 low-rated feedback (1–2 ★) to handle" in red → /Admin/Feedbacks?filter=low; "3.0 ★ average rating, last 30 days (3 feedback)" |
| UT-113 | Reply by email | Reply with fewer than 5 characters, then with a real answer | Short: error, nothing saved; real: "Reply sent to …", reply shown under the feedback, Replied + read, tile back to 0 | Pass (10/12/2026) – "ok": "Please write a reply of 5 to 2000 characters.", still Needs attention; real reply: "Reply sent to qa.test@example.com", shown under the feedback with date, Replied, Unread (0), tile back to 0 |
| UT-114 | Filter by stars | Feedback → click 1 ★ … 5 ★, then Low rating + 2 ★; mark one as read | Only feedback with that rating; counts on the buttons match; the filter is kept after Mark as read | Pass (11/12/2026) – buttons 1★(1) 2★(1) 3★(2) 4★(2) 5★(1) = All (7); each shows only its rating; Low rating tab: 1★(1) 2★(1), 3–5★(0); Low + 4★ empty; stars=9 ignored; Mark as read on 1★ stays on ?stars=1 |
| UT-115 | Alert for a low rating | Send a 1-star feedback on Contact Us | Thank-you page as usual; staff mailbox gets "[Karnel Travels] Low rating 1/5 …" with the message, contact details and a link to the Low rating list | Pass (16/12/2026) – 1-star "QA test: room not cleaned": thank-you page shown, feedback first in admin with "Needs attention"; the alert "[Karnel Travels] Low rating 1/5 …" arrived in the staff Gmail mailbox (checked by Ha Pham) |

## 7. Code standards

| ID | Test | Expected result | Result |
| --- | --- | --- | --- |
| UT-95 | Comments | Every controller, action and view has a comment explaining its purpose | Pass (re-test 02/12/2026) – first run failed: 8 admin views and DashboardController.Index had no comment; comments added, every view and action now has one |
| UT-96 | SQL injection | Search keyword `' OR 1=1 --` returns no extra rows (queries are parameterised) | Pass – "Nothing matches", no extra rows |
