# Client types

This step adds bilingual merchant-type administration using the existing DAL / BLL repository / Admin MVC structure.

- Admin route: `/Admin/ClientType`. Only the Admin role is authorized.
- `Name` is Arabic, `NameEn` is English, `State` controls availability.
- Delete is a deactivation operation; Edit can reactivate the record.
- SQL unique indexes enforce name uniqueness, including concurrent requests.
- Apply `01-client-types.sql` once after backup. It records the matching EF migration; do not reapply through a separate mechanism.
- No automatic migration runs at startup. No existing merchant is assigned a type in this step.
- Linking Clients, document requirements, and team membership are later steps.
- No types are automatically seeded; create them in the administration screen.

## Merchant type assignment (step 2)

- `Clients.ClientTypeId` is nullable with a restrictive FK to `ClientTypes`. Existing accounts are not assigned an arbitrary type.
- Public registration, Admin registration and API registration require an active merchant type. Choices use the current UI language.
- Administration can assign or change the type in ClientEdit. An existing inactive assignment can be retained, but cannot be newly selected for another merchant. An existing assignment cannot be cleared.
- ClientEdit loads the stored account/industry relationships and updates an explicit view model; hidden UserId/IndustryId cannot reassign ownership.
- Registration saves account, merchant and (where already present) subscription in a single transaction.
- API registration accepts ClientTypeId and returns identifiers, not submitted credentials. API EditClient keeps ClientTypeId optional for compatibility and preserves the existing type when omitted.
- API localization supports Arabic (default) and English through Accept-Language.
- `02-client-type-link.sql` was applied after backup and rollback-only schema verification. Do not reapply through a second migration mechanism.
- Verified with temporary accounts: public/Admin/API creation, invalid/inactive type rejection, failed-registration rollback, protected relationships, details, localization and API-edit compatibility. Verification accounts were removed.
- The application was running under IIS Express, so verification used a separate build output. Stop and rebuild the Visual Studio application to load these changes.
- Document requirements, uploads and team membership remain separate next steps.