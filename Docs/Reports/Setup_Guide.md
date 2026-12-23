# Karnel Travel Guide – Setup Guide and Login Credentials

## 1. What you need

| Software | Version |
| --- | --- |
| Windows | 10 or 11 |
| .NET SDK | 8.0 |
| SQL Server | 2019 or later (Express or Developer is fine) |
| SQL Server Management Studio | any recent version |
| Visual Studio 2022 | 17.8 or later, "ASP.NET and web development" workload (optional; `dotnet run` also works) |
| Internet connection | needed for Bootstrap, jQuery and Google Fonts, which load from CDNs |

## 2. Create the database

1. Open SQL Server Management Studio and connect to your server.
2. Open `Database/01_create_schema.sql` and press **Execute**. It creates `KarnelTravelDB` (and drops an old copy first).
3. Open `Database/02_seed_data.sql` and press **Execute**. It loads the sample data.
   Then run, in this order: `Database/04_more_places.sql` (more hotels, restaurants and resorts), `05_place_images.sql` (photo table), `06_more_place_photos.sql` (gallery photos) and `07_business_listings.sql` (List your business requests). All four are safe to run again.

You can skip this section: when the site starts it creates `KarnelTravelDB` from these scripts if it does not exist, and runs `04` to `07` every time.

## 3. Connection string

Edit `src/KarnelTravelGuide/appsettings.json`:

```json
"ConnectionStrings": {
  "KarnelDb": "Server=(localdb)\\MSSQLLocalDB;Database=KarnelTravelDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```

The default is SQL Server LocalDB, which comes with Visual Studio. Use the server name shown at the top of SSMS Object Explorer: `Server=localhost` for a full SQL Server, `Server=.\\SQLEXPRESS` for SQL Server Express. In JSON every `\` is written twice.

## 4. Run the website

```
cd src/KarnelTravelGuide
dotnet run --launch-profile http
```

Open http://localhost:5080. In Visual Studio, open `KarnelTravelGuide.sln`, choose the **http** profile and press F5.

For a demo or the final check, run in **Production** mode so a visitor never sees technical error details (Development shows the full error page):

```
dotnet run --launch-profile http --environment Production
```

## 5. Use the real address www.karneltravelguide.com (CRS FR-01)

1. Open PowerShell **as Administrator** in the project folder and run:
   `powershell -ExecutionPolicy Bypass -File scripts\setup-hosts.ps1`
   This adds `127.0.0.1 www.karneltravelguide.com` to the Windows hosts file.
2. Start the site with the **karneltravelguide.com** profile, which listens on port 80:
   `dotnet run --launch-profile karneltravelguide.com` (run the terminal as Administrator if port 80 is refused).
3. Open http://www.karneltravelguide.com.

If the script cannot write the file, add the lines by hand: open Notepad **as Administrator**, open `C:\Windows\System32\drivers\etc\hosts` (choose *All files*), add `127.0.0.1 www.karneltravelguide.com` and `127.0.0.1 karneltravelguide.com` at the end, and save.

To undo step 1: `powershell -ExecutionPolicy Bypass -File scripts\setup-hosts.ps1 -Remove`.

## 6. Photos

The main and gallery photos are already in `src/KarnelTravelGuide/wwwroot/images/` (sources in `Docs/Image_Credits.md`). Photos uploaded in the admin area or with "List your business" requests are saved in `wwwroot/images/uploads/`; this folder is not in Git, so copy it by hand when you move the site to another PC.

## 7. Email (booking confirmations and business requests)

The site emails customers when a booking is confirmed, and owners when their "List your business" request is received, approved or rejected. Emails are sent from `admin@karnel.com`.

- **Without an SMTP server** (default): every email is saved as an `.eml` file in `src/KarnelTravelGuide/App_Data/OutgoingMail/`. Open it with Outlook or Windows Mail to check it.
- **To really send emails**, create `src/KarnelTravelGuide/appsettings.local.json` (it is ignored by Git, so the password stays on your PC):

```json
{
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "EnableSsl": true,
    "Username": "your.account@gmail.com",
    "Password": "<16-character app password>"
  }
}
```

Add `"StaffAddress": "you@example.com"` to the same `Email` section to choose where staff alerts go (a new 1–2 star feedback); without it they go to the `Username` mailbox.

For Gmail, turn on 2-Step Verification and create an **App password** in your Google account; the normal password does not work. Restart the site after changing the file.

## 8. Login credentials

| What | Value |
| --- | --- |
| Admin page | http://localhost:5080/Admin (or http://www.karneltravelguide.com/Admin) |
| Admin username | `admin` |
| Admin password | `Admin@123` |
| Database | `KarnelTravelDB` on your SQL Server, Windows authentication |

Change the admin password before any real use. The `Admins.PasswordHash` column stores an ASP.NET Core `PasswordHasher` hash, not the password.

After **5 wrong passwords** for one username the login is locked for **5 minutes** ("Too many wrong passwords. Please wait 5 minutes and try again."). Restarting the site also clears the lock.

## 9. Backup for the final submission

Create `C:\KarnelBackup`, then run `Database/03_backup_database.sql`. Then double-click `scripts\make-zip.cmd`: it puts `KarnelTravelDB.bak` under `Database/` in the final ZIP together with the source code, documents and screenshots, and leaves out `appsettings.local.json`.
