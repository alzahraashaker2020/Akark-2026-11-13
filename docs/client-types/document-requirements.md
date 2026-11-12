# Document definitions and merchant-type requirements

- Existing DAL models, BLL IRepository repositories, Admin controllers and Razor views are retained.
- Admin catalog: /Admin/DocumentType. Rule management: /Admin/ClientTypeDocument.
- Types and rules are deactivated, never physically deleted through the UI.
- Each (ClientTypeId, DocumentTypeId) pair is unique, including inactive rules; edit/reactivate the original rule.
- Rule settings: mandatory/optional, 1..50 files per submitted document, minimum <= maximum, 1..25 MB per file, image allowlist JPG/JPEG/PNG, PDF, expiry-date requirement, active state.
- Bounds are definition-time configuration safeguards. No files can be uploaded in this step.
- Optional documents may be omitted; their minimum file count applies only when a submission is made.
- Active rules whose document definition is active are shown for a merchant's assigned type. An existing inactive merchant type retains its requirements.
- Admin/Supervisor sees requirements in merchant details. Client sees only its own requirements at /Admin/ClientDocument. Request IDs cannot select a different merchant.
- No per-merchant override is introduced; changing a type's active rules changes the displayed requirements for its merchants. No existing merchant is suspended by this step.
- New documents and rules are not seeded automatically. No submitted-document, approval or upload feature is claimed.
- Apply 03-document-requirements.sql after backup as the single deployment path; it records the matching EF migration.

## Applied and verified

Schema applied after COPY_ONLY backup and RESTORE VERIFYONLY. Rollback-only SQL checks passed. Actual MVC/Razor/SQL integration tests passed for definitions, rules, settings, duplicate/inactive handling, localization, permissions and merchant isolation. Temporary accounts and rules were removed.

04-initial-document-types.sql adds the three requested editable catalog entries (National ID, Commercial Registration, Tax Card) idempotently. No merchant types or mandatory rules were invented: the ClientTypes catalog was empty when inspected. Define types and rules in Admin, then assign a type to each merchant; the active requirements are inherited automatically.

Build verification used an isolated output directory because IIS Express was running. Stop/rebuild/run the Visual Studio application to load the new screens.
