# Merchant team users

- Existing DAL / BLL repositories / Admin MVC structure and localized resources are retained.
- ClientUsers links a separate AppUsers login to one merchant and a configurable ClientUserRole. Owners remain Clients.UserId; no synthetic owner membership is created and staff cannot replace the owner.
- Four initial assignable roles: Manager, Listing editor, Contact agent, Viewer. All can view their merchant listings. Manager/editor can manage listings. Team-management and private-document permissions are OFF by default and can be granted explicitly by platform Admin through /Admin/ClientUserRole.
- Contact workflows remain a later module; the Contact agent role does not expose old unscoped message screens.
- Owner team management: /Admin/ClientUser. Platform Admin enters through merchant details with clientId. Staff without team-management permission see only their own membership.
- Staff managers cannot assign or manage a role with powers beyond their own; cannot edit themselves or the owner.
- New staff credentials are hashed with ASP.NET Identity PasswordHasher in a separate PasswordHash column. Existing passwords are preserved. A random unusable legacy password value prevents staff credentials authenticating through old plaintext-only API paths. Hashes are excluded from both JSON serializers.
- Deactivation/reactivation or password reset increments SessionVersion. Cookies include that version and are validated against active membership, active role, active user and merchant owner on each request. Old staff sessions stay invalid after reactivation/reset.
- Staff routes are denied by default except audited scoped controllers and public browsing/necessary lookups/logout/language changes. Private documents require explicit permission; platform review stays Admin-only.
- Listings keep User_Id as the merchant owner for existing public pages. ClientId records merchant ownership. CreatedByUserId/UpdatedByUserId and UTC timestamps record the actual signed-in actor in MVC. Existing records are mapped to a merchant only when owner mapping is unambiguous; old actor/time values are left unknown.
- Existing listing CRUD is reused with scoped access and normalized owner IDs. Existing general-user accounts cannot invoke merchant listing CRUD. Read-only team users cannot mutate listings.
- No team package limit is invented in this step. The approved new package model will add active-seat limits with billing/quota work.
- Migration 06-client-users.sql is the single application path, with history recorded. Backup first; no old users/credentials are renamed to resolve existing duplicate login names.

## Verification and deployment

Applied after COPY_ONLY backup and RESTORE VERIFYONLY. SQL rollback-only tests verified role seeds, membership uniqueness, session version, FK constraints and rowversion. Old passwords and duplicate old usernames were left unchanged. Existing merchant ownership was backfilled for 13 unambiguous listings; historical actor/time values were not fabricated.

Actual MVC/Razor/SQL tests verified team creation/edit/deactivation/reactivation, custom roles, least-privilege staff management, cross-merchant denial, hashed passwords and JSON exclusion, preserved old login, scoped listing creation/editing and attribution, explicit private-document permission, blocked legacy staff routes, Arabic/English validation. A separate host with the real cookie handler verified hashed login, live permission revocation, password-reset/deactivation cookie invalidation, and no revival of old cookies after reactivation. All test accounts, roles, listings, document versions and files were removed.

The owner or platform Admin can reset a staff password from Edit; a dedicated self-service staff password-change screen is not part of this step. Team-size limits will follow with the approved reference package model. Existing contact-agent workflows remain blocked for staff until the scoped messaging module is implemented.

Builds used a separate output directory because IIS Express was running. Stop, Rebuild, then Run in Visual Studio. Owner menu: Merchant team. Admin: merchant details -> Merchant team, and Team roles under users.

Deployment SQL is saved as UTF-8 with BOM. Use sqlcmd -f 65001 for scripts containing Arabic. Arabic seed role names were corrected and verified after detecting a code-page mismatch; role permissions were not changed.
