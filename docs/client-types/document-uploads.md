# Private document submission and review

Uses the existing DAL models/ViewModels, BLL specialized repository, Admin controllers and Razor structure.

- Merchant route: /Admin/ClientDocument; upload route: /Admin/ClientDocument/Upload/{ruleId}.
- Admin-only review: /Admin/ClientDocumentReview. Supervisors and other merchants cannot download private files.
- Files are stored outside wwwroot at ContentRoot/App_Data/ClientDocuments, with generated .bin keys. Optional ClientDocuments:StoragePath must also be outside wwwroot.
- File downloads require authentication and ownership/admin authorization; no public file URL. Downloads are attachments with no-store/nosniff/sandbox headers.
- JPG/JPEG/PNG/PDF allowlist, extension and signature checks, per-file count and size rules, streamed actual size checks, SHA256 fingerprints and 100 MB aggregate submission cap. These checks do not claim malware scanning or document authenticity verification.
- Pending/approved/rejected status belongs to each immutable submission version. Resubmission creates a new version with preserved previous files and review details.
- Only the latest pending version can be reviewed. Optimistic rowversion and serializable transactions protect review and submission races. Rejection requires a reason.
- Rule settings are snapshotted at submission. Changed/inactive rules, an inactive document definition, changed merchant type, deleted merchant or expired file cannot be approved; a fresh submission is needed where applicable.
- Approving a document never activates the merchant account or grants a verified badge automatically.
- Expiry is valid through the selected UTC calendar day. History remains accessible to the owner/admin.
- Files saved before a failed normal database operation are cleaned up. An abrupt process crash can leave unreferenced private files; no automatic orphan deletion is introduced.
- Back up BOTH the SQL database and the private file directory. Database backup alone does not contain file contents. Keep the directory out of source control and deployment bundles, and grant the application identity access to it.
- Upload buffering needs server disk space; hosting limits must allow the documented 100 MB cap plus multipart overhead. IIS may have a lower limit until configured by deployment.
- No real customer files are used by verification. No existing requirements, merchant states or account types are modified by deployment.

## Applied and verified

ClientDocuments and ClientDocumentFiles were applied after COPY_ONLY backup and RESTORE VERIFYONLY. Rollback-only SQL checks verified rowversion, required rejection reasons, unique versions, file relationships and restricted deletion. Integration tests used synthetic PNG/PDF files in a separate private test directory and temporary accounts. File count, extension/signature, file and total size, cleanup on failure, download ownership/admin permissions, version history, rejection/resubmission/approval, stale and superseded review protection, changed-rule and expiry blocking, localization and registration regressions passed. Test files/accounts/submissions were removed. Existing configured requirements were verified unchanged.

Arabic and English use the Gregorian calendar so HTML date inputs bind consistently. Sensitive document screens and downloads disable response caching. Private files are excluded from source control and publish content.

IIS Express was left running; verification used separate build output. Stop, Rebuild, then Run from Visual Studio. Assign an existing merchant a type before testing its uploads. The marketing type had no active document requirements at verification time.
