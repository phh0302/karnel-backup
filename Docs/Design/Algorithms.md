# Karnel Travel Guide – Algorithms

These algorithms describe the logic behind each feature in the Customer Requirement Specification. Table and column names match `01_create_schema.sql` (PlaceImages: `05_place_images.sql`, BusinessListings: `07_business_listings.sql`). Each algorithm lists its input, its output, and the steps in pseudo-code.

| ID | Algorithm | Requirement |
| --- | --- | --- |
| A1 | Show Information page (new places and packages) | FR-41, FR-42 |
| A2 | Search tourist spots | FR-30 |
| A3 | Search hotels, restaurants and resorts | FR-31 |
| A4 | Advanced search | FR-33, FR-34 |
| A5 | Place an order (booking) | FR-50, FR-51, FR-53, FR-54 |
| A6 | Send feedback | FR-52, FR-53, FR-54, FR-69 |
| A7 | Admin login | FR-60 |
| A8 | Update booking status (and email the confirmation) | FR-62, FR-57 |
| A9 | Add photos to a place | FR-64, FR-49 |
| A10 | Send a "List your business" request | FR-70 – FR-74 |
| A11 | Approve or reject a listing request | FR-66 |
| A12 | Handle feedback: order, filters, low-rating alert, reply | FR-63, FR-67 – FR-69 |

---

## A1. Show Information page

**Input:** none · **Output:** five section links, new places, active packages with their discounted price

```
BEGIN
  newHotels      ← SELECT TOP 4 FROM Hotels      WHERE IsNew = 1 ORDER BY CreatedAt DESC
  newRestaurants ← SELECT TOP 4 FROM Restaurants WHERE IsNew = 1 ORDER BY CreatedAt DESC
  newResorts     ← SELECT TOP 4 FROM Resorts     WHERE IsNew = 1 ORDER BY CreatedAt DESC
  packages       ← SELECT FROM Packages
                   WHERE IsActive = 1 AND ValidFrom ≤ TODAY AND ValidUntil ≥ TODAY
                   ORDER BY DiscountPercent DESC
  FOR EACH p IN packages
      p.FinalPrice ← p.Price × (100 − p.DiscountPercent) / 100
  END FOR
  DISPLAY links: Tourist Spots, Travel, Hotels, Restaurants, Resorts
  DISPLAY newHotels, newRestaurants, newResorts, packages
END
```

## A2. Search tourist spots

**Input:** category (optional), locationId (optional), keyword (optional) · **Output:** list of matching spots

```
BEGIN
  query ← all rows of TouristSpots joined with Locations
  IF category is not empty   THEN query ← query WHERE Category = category
  IF locationId is not empty THEN query ← query WHERE LocationId = locationId
  IF keyword is not empty    THEN
      keyword ← first 100 characters of TRIM(keyword)   // a 4,000-character keyword made SQL Server fail
      query ← query WHERE Name CONTAINS keyword OR Description CONTAINS keyword
  END IF
  results ← query ORDER BY IsFeatured DESC, Name
  IF results is empty THEN DISPLAY "No tourist spots match. Try another category or location."
  ELSE DISPLAY results
END
```

## A3. Search hotels, restaurants and resorts

The assignment asks for search by **location, price, quality, quantity and availability**. One algorithm serves all three types; only the columns change.

| Criterion | Hotels | Restaurants | Resorts |
| --- | --- | --- | --- |
| price | PricePerNight | AvgPricePerPerson | PricePerNight |
| quality | Stars | Rating | Stars |
| quantity / availability | RoomsAvailable | SeatsAvailable | UnitsAvailable |

**Input:** type, locationId, minPrice, maxPrice, minQuality, quantity (default 1), onlyAvailable (default true) · **Output:** list of matching places

```
BEGIN
  IF minPrice > maxPrice THEN SWAP(minPrice, maxPrice)          // user typed them the wrong way round
  IF quantity < 1 THEN quantity ← 1

  SELECT table, priceCol, qualityCol, availCol BY type
  query ← all rows of table joined with Locations

  IF locationId is not empty THEN query ← query WHERE LocationId = locationId
  IF minPrice is not empty   THEN query ← query WHERE priceCol ≥ minPrice
  IF maxPrice is not empty   THEN query ← query WHERE priceCol ≤ maxPrice
  IF minQuality is not empty THEN query ← query WHERE qualityCol ≥ minQuality
  IF onlyAvailable = true    THEN query ← query WHERE availCol ≥ quantity

  results ← query ORDER BY priceCol ASC
  IF results is empty THEN DISPLAY "Nothing matches. Try a wider price range or another location."
  ELSE DISPLAY results with a "Book" button for each row
END
```

## A4. Advanced search

Advanced search runs A3 on **several types at once**, adds a keyword, sorts and pages the results.

**Input:** types[] (any of Hotel, Restaurant, Resort, Spot), the A3 criteria, keyword, sortBy (price | quality | name), sortDir (asc | desc), page (default 1), pageSize = 10 · **Output:** one page of results and the total count

```
BEGIN
  IF types[] is empty THEN types[] ← [Hotel, Restaurant, Resort, Spot]
  all ← empty list

  FOR EACH t IN types[]
      IF t = Spot THEN rows ← A2(category = empty, locationId, keyword)
      ELSE             rows ← A3(t, locationId, minPrice, maxPrice, minQuality, quantity, onlyAvailable)
                       IF keyword is not empty THEN rows ← rows WHERE Name CONTAINS keyword
      FOR EACH r IN rows
          ADD {Type: t, Id, Name, City, Price, Quality, ImageUrl} TO all
      END FOR
  END FOR

  SORT all BY sortBy IN sortDir order
  total      ← COUNT(all)
  totalPages ← CEILING(total / pageSize)
  IF page < 1 THEN page ← 1
  IF page > totalPages AND totalPages > 0 THEN page ← totalPages
  pageRows   ← all SKIP (page − 1) × pageSize TAKE pageSize

  DISPLAY pageRows, "Showing page page of totalPages (total results)"
END
```

## A5. Place an order (booking)

**Input:** fullName, email, phone, serviceType, serviceId, travelDate, numberOfPeople, quantity, note · **Output:** saved booking and a confirmation, or a list of errors

```
BEGIN
  errors ← empty list
  // 1. Validate the form (every text is trimmed first, so "   A   " counts as one letter)
  IF fullName is shorter than 2 letters
     OR fullName has a line break          THEN ADD "Please enter your full name."              TO errors
  IF email does not match name@domain.tld
     (no spaces, a dot in the domain, no "..") THEN ADD "Please enter a valid email address."   TO errors
  IF phone is not 10 digits starting with 0 THEN ADD "Please enter a 10-digit phone number."   TO errors
  IF travelDate < TODAY                    THEN ADD "Travel date cannot be in the past."        TO errors
  IF numberOfPeople NOT BETWEEN 1 AND 50   THEN ADD "Number of people must be from 1 to 50."    TO errors
  IF errors is not empty THEN redisplay the form with errors; STOP

  // 2. Check that the chosen service exists (ServiceId has no foreign key)
  service ← find row serviceId in the table for serviceType
  IF service not found THEN redisplay the form with "This service is no longer available."; STOP

  // 3. Check availability
  IF serviceType = Hotel      AND service.RoomsAvailable  < quantity       THEN error "Not enough rooms"
  IF serviceType = Resort     AND service.UnitsAvailable  < quantity       THEN error "Not enough villas"
  IF serviceType = Restaurant AND service.SeatsAvailable  < numberOfPeople THEN error "Not enough seats"
  IF serviceType = Transport  AND service.SeatsAvailable  < numberOfPeople THEN error "Not enough seats"
  IF serviceType = Package    AND NOT (service.IsActive AND travelDate BETWEEN ValidFrom AND ValidUntil)
                                                                            THEN error "Package not offered on that date"
  IF any error THEN redisplay the form with it; STOP

  // 4. Find or create the customer (email identifies a returning customer)
  customer ← SELECT FROM Customers WHERE Email = LOWER(TRIM(email))
  IF customer not found THEN
      customer ← INSERT INTO Customers (fullName, LOWER(TRIM(email)), phone)
  ELSE IF fullName or phone differ from the saved customer THEN
      // Do NOT overwrite the saved customer: anyone who knows an email could otherwise
      // change that customer's name and phone on all their bookings.
      note ← "[Contact details given: fullName, phone] " + note
  END IF

  // 5. Save the booking; staff confirm and adjust availability later (A8)
  INSERT INTO Bookings (customer.CustomerId, serviceType, serviceId, travelDate,
                        numberOfPeople, quantity, note, Status = 'New')
  DISPLAY "Thank you! Your booking number is #BookingId. We will contact you within 24 hours."
END
```

## A6. Send feedback

**Input:** fullName, email, phone, rating (1–5), subject, message · **Output:** saved feedback and a thank-you message

```
BEGIN
  validate fullName, email, phone as in A5 step 1
  IF rating NOT BETWEEN 1 AND 5 THEN error "Please choose a rating from 1 to 5 stars."
  IF LENGTH(TRIM(message)) < 10 THEN error "Please write at least 10 characters."
  IF any error THEN redisplay the form; STOP

  customer ← find or create by email (A5 step 4)
  INSERT INTO Feedbacks (customer.CustomerId, rating, subject, message, IsRead = 0)
  IF rating <= 2 THEN email staff about the low rating (A12); a mail problem is only logged
  DISPLAY "Thank you for your feedback."
END
```

## A7. Admin login

**Input:** username, password · **Output:** signed-in admin session, or an error

```
BEGIN
  IF username or password is empty THEN error "Please enter username and password."; STOP
  failures ← wrong-password count for username (kept in memory for 5 minutes)
  IF failures ≥ 5 THEN error "Too many wrong passwords. Please wait 5 minutes and try again."; STOP
  admin ← SELECT FROM Admins WHERE Username = username
  IF admin not found
     OR PasswordHasher.VerifyHashedPassword(admin, admin.PasswordHash, password) = Failed THEN
      failures ← failures + 1
      error "Username or password is incorrect."            // same message for both cases
      STOP
  END IF
  clear the wrong-password count for username
  UPDATE admin SET LastLoginAt = NOW
  create authentication cookie with admin.AdminId and admin.FullName
  REDIRECT to /admin
END
```

Every page under `/admin` checks the cookie first. If there is no valid cookie, it redirects to the login page.

## A8. Update booking status

**Input:** bookingId, newStatus · **Output:** booking with its new status; availability adjusted; confirmation email when confirmed

Allowed changes: New → Contacted → Completed, and New or Contacted → Cancelled.

```
BEGIN
  booking ← SELECT FROM Bookings WHERE BookingId = bookingId
  IF booking not found THEN error "Booking not found"; STOP
  IF (booking.Status, newStatus) is not an allowed change THEN error "This status change is not allowed"; STOP
  IF newStatus = 'Contacted' AND the booked service no longer exists THEN
      error "Booking #… cannot be confirmed: its … no longer exists. Please cancel it and contact the customer."; STOP

  BEGIN TRANSACTION
    IF newStatus = 'Contacted' THEN            // staff confirmed with the customer: hold the capacity
        reduce the service's available rooms / seats / units by booking.Quantity
        (or by booking.NumberOfPeople for restaurants and transport;
         packages have no capacity column, so nothing is reduced)
        IF the result would go below 0 THEN ROLLBACK; error "Not enough availability left"; STOP
    IF newStatus = 'Cancelled' AND booking.Status = 'Contacted' THEN
        give the held rooms / seats / units back
    UPDATE booking SET Status = newStatus
  COMMIT

  // Confirmation email (FR-57). The status is already saved, so a mail problem only shows a warning.
  IF newStatus = 'Contacted' THEN
      IF customer has no email THEN warning "Booking confirmed, but the customer has no email address."
      ELSE send email FROM admin@karnel.com TO customer.Email
               subject "Booking #BookingId confirmed", body: service, travel date, people, quantity, note
           IF sending fails THEN warning "Booking confirmed, but the email could not be sent."
  END IF
END
```

Emails go through the SMTP server in the `Email` settings. When no SMTP server is set, the email is saved as an `.eml` file in `App_Data/OutgoingMail` so it can still be checked.

**Deleting a place.** Bookings have no foreign key to the service, so the admin pages check it in code: a hotel, restaurant, resort, route or package that still has bookings with status New or Contacted cannot be deleted ("… has n open booking(s) (New or Contacted). Complete or cancel them before deleting it.").

## A9. Add photos to a place

**Input:** placeType (Hotel, Restaurant or Resort), placeId, files (up to 10) · **Output:** saved photos, or a message for each refused file

```
BEGIN
  IF place not found THEN error "Place not found"; STOP
  IF number of files > 10 THEN error "Please upload at most 10 photos at a time."; STOP
  FOR EACH file IN files
      IF extension NOT IN (.jpg, .jpeg, .png, .webp, .gif) THEN refuse "… is not a JPG, PNG, WebP or GIF photo."; CONTINUE
      IF size = 0 OR size > 5 MB THEN refuse "… is empty / larger than 5 MB."; CONTINUE
      IF first bytes are not a JPG, PNG, GIF or WebP signature THEN refuse "… is not a valid image file."; CONTINUE
      save the file as wwwroot/images/uploads/{type}s/{type}-{placeId}-{random}.{ext}
      INSERT INTO PlaceImages (placeType, placeId, URL, SortOrder = last + 1)
  END FOR
  DISPLAY "Added n photos." and the refused files
END
```

On the **Add** form of a new place the same checks run after the place is saved; if Image URL was left empty, the first accepted photo becomes the main photo (`ImageUrl`) and the others go to PlaceImages. On the Edit page, **Make main** swaps a gallery photo with the main photo, the arrows change SortOrder, and **Delete** removes the row and the uploaded file.

**Detail page gallery:** photos = [place.ImageUrl] + PlaceImages of the place ORDER BY SortOrder, leaving out local files that do not exist. The big frame shows photo 1; the arrows and the ← → keys move to the previous / next photo and wrap around; clicking a small photo shows it.

## A10. Send a "List your business" request

**Input:** placeType, name, city, address, phone, type fields (stars / cuisine, price level, opening hours / facilities), price, capacity, description, photos (1–6), owner name, email, phone, confirm box · **Output:** a Pending request and a thank-you message, or the form with errors

```
BEGIN
  IF hidden field "Website" is filled THEN show the thank-you page; save nothing; STOP   // spam bot
  validate the fields as in the Interface Design Document
  IF placeType IN (Hotel, Resort) AND stars is empty THEN error "Please choose the star class."
  IF placeType = Restaurant AND cuisine is empty   THEN error "Please enter the cuisine, e.g. Vietnamese or Seafood."
  IF placeType = Restaurant AND priceLevel is empty THEN error "Please choose the price level."
  IF number of photos < 1 THEN error "Please add at least one photo of your business."
  IF number of photos > 6 THEN error "Please choose at most 6 photos."
  IF a place of this type with this name exists in this city THEN error "… is already listed on our site."
  IF a Pending request of this type with this name exists in this city THEN error "… is already waiting for review."
  IF any error THEN redisplay the form; STOP

  INSERT INTO BusinessListings (…, Status = 'Pending')
  save each photo as in A9 to wwwroot/images/uploads/listings/
  IF no photo was accepted THEN DELETE the request; redisplay the form with the photo errors; STOP
  UPDATE request SET PhotoUrls = URLs joined with "|"
  email the owner "We received your request #ListingId"        // a mail problem is only logged
  DISPLAY "Thank you! Your request #ListingId to list … was sent."
END
```

## A11. Approve or reject a listing request

**Input:** listingId, decision, note or reason · **Output:** request with its new status; on approval a new hotel, restaurant or resort

```
BEGIN
  request ← SELECT FROM BusinessListings WHERE ListingId = listingId
  IF request not found THEN error "Not found"; STOP
  IF request.Status <> 'Pending' THEN error "Request #… was already approved / rejected."; STOP

  IF decision = Approve THEN
      IF a place of this type with this name exists in this city THEN error "… is already listed in this city."; STOP
      BEGIN TRANSACTION
        INSERT INTO Hotels / Restaurants / Resorts (from the request; available = capacity;
                     IsNew = 1; ImageUrl = first photo)
        FOR i = 2 TO number of photos: INSERT INTO PlaceImages (placeType, new id, photo i, SortOrder = i - 1)
        UPDATE request SET Status = 'Approved', PlaceId = new id, AdminNote = note, ReviewedAt = NOW
      COMMIT
      email the owner "… is now listed" with the link to the new detail page
  ELSE   // Reject
      IF LENGTH(TRIM(reason)) < 5 THEN error "Please write the reason (5 to 500 characters)."; STOP
      UPDATE request SET Status = 'Rejected', AdminNote = reason, ReviewedAt = NOW
      email the owner the reason
  END IF
  // as in A8, a mail problem only shows a warning; the decision is already saved
END
```

**Delete a request:** only an Approved or Rejected request can be deleted. For a Rejected request the uploaded photos are deleted as well; an Approved request's photos are kept because the new place uses them.

## A12. Handle feedback: order, filters, low-rating alert, reply

**Input:** filter (all, unread, low) and stars (1–5, optional) for the list; feedbackId and reply text for a reply · **Output:** the ordered list; a reply emailed and saved

A feedback is **low** when Rating ≤ 2. It **needs attention** when it is low and IsRead = 0.

```
// List (admin Feedback page)
BEGIN
  rows ← SELECT FROM Feedbacks JOIN Customers
  IF filter = 'unread' THEN keep rows WHERE IsRead = 0
  IF filter = 'low'    THEN keep rows WHERE Rating <= 2
  IF stars is 1..5     THEN keep rows WHERE Rating = stars      // star buttons show the count per rating in the chosen tab
  ORDER BY  (0 IF IsRead = 0 AND Rating <= 2, 1 IF IsRead = 0, ELSE 2),  CreatedAt DESC
  show "Needs attention" and a red border on rows with IsRead = 0 AND Rating <= 2,
       and open their reply form straight away
END

// Alert to staff (in A6, right after a feedback is saved)
IF feedback.Rating <= 2 THEN
    send email TO Email:StaffAddress (or the SMTP account, or the From address when neither is set):
         rating, subject, message, customer name, email and phone, link to /Admin/Feedbacks?filter=low
    IF sending fails THEN only log it; the customer still sees the thank-you page
END IF

// Dashboard tiles
lowWaiting ← COUNT Feedbacks WHERE IsRead = 0 AND Rating <= 2          // red tile when > 0
average30  ← AVG(Rating) OF Feedbacks WHERE CreatedAt >= NOW - 30 days  // "–" when there is none

// Reply
BEGIN
  feedback ← SELECT FROM Feedbacks JOIN Customers WHERE FeedbackId = feedbackId
  IF LENGTH(TRIM(reply)) NOT BETWEEN 5 AND 2000 THEN error "Please write a reply of 5 to 2000 characters."; STOP
  IF customer has no email THEN error "… has no email address to reply to."; STOP
  send email TO customer.Email: the reply, with the customer's own feedback quoted below
  IF sending fails THEN error "The reply could not be sent …"; nothing is saved; STOP
  UPDATE feedback SET ReplyMessage = reply, RepliedAt = NOW, IsRead = 1
  DISPLAY "Reply sent to …"
END
```

