# Better Future / مستقبل أفضل — Akark

Source snapshot containing the current real-estate platform: public browsing/search and pagination, property-seeker accounts, merchant teams and document review, free/paid plans and upgrade requests, promotions, favourites, interest enquiries and conversations, browser notifications while the site is open, administration permissions, and configurable contact/social footer.

The existing project names, layer structure and naming conventions are retained. The solution contains the MVC host, DAL/BLL layers and the existing API projects. The supported deployment used in this snapshot is Windows hosting with .NET 10.

## Open and build

1. Install the .NET 10 SDK and use SQL Server 2022 or a compatible SQL Server instance.
2. Open `Aswaqna.sln`, or run `dotnet restore Aswaqna.sln` followed by `dotnet build Aswaqna.sln -c Release`.
3. Configure the intended database locally. Real connection strings and production settings are deliberately absent. For the MVC host, use .NET user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:AswaknaDB" "Server=localhost;Database=BetterFuture;Integrated Security=True;Encrypt=True;TrustServerCertificate=True" --project Aswaqnaa
dotnet run --project Aswaqnaa
```

The sample connection is for local Windows authentication only. Configure production secrets outside Git and retain the server's existing `web.config`, settings, uploads and keys when deploying updates.

## A new empty database

See [database/README.md](database/README.md). The database folder contains **schema and an explicitly selected reference/configuration seed only**, not a backup of customer data. Create a new empty database in SSMS, then run the two numbered scripts in order. Create the first administrator with the interactive `tools/BootstrapAdmin` tool; no shared administrator password is supplied.

**Do not run the empty-database baseline on an existing installation.** Existing databases use their recorded EF Core migrations and reviewed incremental upgrade scripts. Old scripts under `docs` document historical changes; they are not a second fresh-install sequence.

## Configuration and data excluded from Git

- Production/local connection strings, SMTP credentials, private keys and publish profiles.
- Build output, release ZIPs, database backups and machine-specific configuration.
- User/merchant accounts and password hashes; profiles, listings, enquiries/chats, documents, notification data, balances and subscription history.
- Uploaded images/documents, thumbnails, runtime logs and data-protection keys.

The public logo/brand assets, social icons and fixed image fallbacks remain because the UI needs them. The private repository is accessible only to collaborators invited through GitHub permissions; sharing its URL alone does not grant access.

## Recent behaviour

- Public listing pages show nine cards per page; search pagination retains all filters and invariant optional prices.
- New free-plan merchant accounts activate immediately. Paid registrations/upgrade requests retain their approval workflow.
- The free-plan active-listing limit follows the current configured free plan; paid subscription terms remain snapshots.
- Merchant-team seats retain their assigned limits and include the merchant owner.
- Contact email, international WhatsApp number and social URLs are edited in administration with dedicated permissions. Empty links are hidden. SMTP mail delivery remains a separate configuration task.

Arabic/English labels and validation messages are stored in the existing resource files.
