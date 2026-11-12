# Database source — schema and reference data only

These files are intended to reproduce the current model in **a new, empty database**. They are not a live database export and must not replace an existing site's database.

1. In SSMS create/select a new empty database, for example `BetterFuture`.
2. Execute `01-Create-Current-Schema.sql` in full. It refuses to run if user tables already exist, creates the current model transactionally with the reviewed existing physical foreign-key delete actions and records the matching EF migration baseline. Existing model-defined system roles/promotion defaults are included.
3. Execute `02-Seed-Reference-Data.sql` in full. It inserts only allowlisted location, category, property-field, plan, document-rule and team-role configuration, skipping existing keys. It refuses to run if account or listing data exists.
4. Review `REFERENCE-MANIFEST.json` for exported table counts and cleared private references. The seed comes from the isolated development/reference database, not the production server. Uploaded image references and private audit user IDs are removed. Contact settings start with `info@betterfuture-eg.com` and empty social/WhatsApp fields.
5. Create the first primary administrator locally with the interactive tool:

```powershell
$env:ConnectionStrings__AswaknaDB = "Server=localhost;Database=BetterFuture;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
dotnet run --project tools/BootstrapAdmin
```

The tool prompts for username, email, mobile and a hidden password, stores the existing application's password hash format, and refuses to replace an existing administrator. No administrator account/password/hash is embedded in these SQL files.

After initialization, future EF migrations apply normally from the recorded current baseline. Do not run the old historical migration chain on this newly baselined database; some historical upgrades expect a pre-existing administrator and old application state.

`optional/egypt-geography` is a separate reviewed address-import kit. It is **not automatically applied** and does not claim a complete/current 2026 register: current-reference and historical coverage limits are documented in that folder. Preview it before enabling writes.

No users, merchants, property listings, enquiries, chats, uploaded documents, ledger entries, notification subscriptions, session keys, secrets or production backup files are included.
