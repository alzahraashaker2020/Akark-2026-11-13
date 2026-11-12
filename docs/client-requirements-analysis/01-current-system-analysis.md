# 01 — Current System Analysis

This document describes what the Akaraq codebase actually does today, with file
references. Findings are based on reading the source. Where a feature **looks** present but
is not wired up, it is called out explicitly.

---

## 0. Solution layout

`Aswaqna.sln` contains:

- **`AswaqnaDAL`** — EF Core entities (`Models/`), the DbContext
  (`Models/AswaknaContext.cs`), ViewModels (`ViewModels/`), and `Migrations/`.
- **`AswaqnaBLL`** — repository interfaces (`IRepository/`) and implementations
  (`Repository/`) consumed by the MVC app.
- **`BLL`** (assembly `APIServices`) — a parallel repository layer (`Repositories/`,
  `IRepositories/`) consumed by the Web API, with a `RepositoryWrapper`.
- **`Aswaqnaa`** — the ASP.NET Core 3.1 MVC web app: public controllers in `Controllers/`,
  the admin/merchant dashboard in `Areas/Admin/`, Razor views in `Views/` and
  `Areas/Admin/Views/`.
- **`AkarkAPI`** — the Web API (`Controllers/OrderController.cs`,
  `Controllers/UsersController.cs`).

Target framework: `netcoreapp3.1` (per `obj/` output paths).

---

## 1. User roles

**What it does:** Four roles exist and gate behaviour.

**How it works:** Roles are seeded in `AswaknaContext.OnModelCreating`:

```csharp
modelBuilder.Entity<Role>().HasData(
    new { Id = 1, Name = "Admin"},
    new { Id = 2, Name = "Client"},
    new { Id = 3, Name = "User"},
    new { Id = 4, Name = "Supervisor"});
```

- **Client = merchant/agent.** Created via `LoginController.CreatNewClient`, which sets
  `User.RoleId = 2` and also creates a `Clients` row and a `CLientFeatureSubscription`.
- **User = regular customer.** Created via `LoginController.CreatNewUser`
  (`User.RoleId = 3`, `State = true`).
- Login (`LoginController.Login`) issues cookie-auth claims including `ClaimTypes.Role`
  and `ClaimTypes.PrimarySid` (the user id). Authorization uses `[Authorize]` and
  `User.IsInRole("User")` checks (e.g. in `SingleDetails.cshtml`).

**Business rules implemented:**

- A `Client` logs in only if `AppUsers.State == true`; otherwise login is blocked with
  "cannot access without renewal" (`LoginController.Login`). New clients are created with
  `State = false`, so an admin must activate them.

**Completeness:** Role model is **complete** for basic gating. There is no fine-grained
privilege enforcement wired in (there are `Privialge`/`RolePrivilage` models and a
`PrivialgeRepository`, but no evidence they gate controller actions).

---

## 2. Advertisements / listings — the `Orders` entity

**What it does:** `Orders` is the real "advertisement" (property listing). It is the core
of the platform.

**Model** (`AswaqnaDAL/Models/Orders.cs`):

- `Title`, `Description`, `Value` (price), `DateIn` (publish), `DateOut` (expiry, nullable),
  `State` (bool, active flag), `Latute`/`Longute` (map), FKs: `Area_Id`, `Type_Id`
  (`TypeOfOrder`), `User_Id` (`AppUsers`), `Product_Id` (`ProductsOrServices`).
- Related: `Image_Orders` (`ImageOrder`), `FaildsOrders` (custom field values),
  `UserRequests` (enquiries).

**How it works (MVC):** `Areas/Admin/Controllers/OrderController.cs`

- `Index()` lists all orders; `MyOrder()` lists orders for the logged-in user
  (`o.User_Id == LoggedIn.Id`); `Details`, `Create`, `Edit`, `Delete` implement CRUD.
- On `Create`, the ad is saved with:
  - `DateOut = orderViewModel.DateIn.AddMonths(1).Date` — **expiry is hard-coded to one
    month** regardless of package.
  - `State = true`, but overridden to `false` if the owner's `AppUsers.State != true`.
- Up to 8 images are uploaded to `wwwroot/images` and stored as `ImageOrder` rows (the
  first is `Primery = true`).
- Custom field values are stored as `FaildsOrder` rows.

**How it works (API):** `AkarkAPI/Controllers/OrderController.cs`

- `GetAllOrderByCondationSearch`, `GetAllOrderById/{id}`, `GetOrderByUser/{userid}`,
  `GetOrderByState/{State}` — read endpoints (several use OData `[EnableQuery]`).
- `AddOrderByIdandUser`, `EditOrderByIdandUser` — write endpoints. On add, `State = false`.
- Repository logic in `BLL/Repositories/OrdersRepository.cs` (`getOrderBy`,
  `getOrderByQstringparameters`) and a shared `Helper` projecting to
  `OrderViewModel`/`OrderViewModelToApi`.

**Business rules implemented:**

- Expiry is a fixed +1 month (not package-driven).
- Inactive owners produce inactive ads.
- Listing queries generally filter on `State == true` and `DateOut >= today` via
  `Helper.GetPredecet*` predicates (used across `HomeController`).

**Completeness:** Ad CRUD is **complete**. There is **no advertisement type beyond
`TypeOfOrder`** (which is sale/rent/category-style, not regular-vs-featured), and **no
featured/premium flag** (see §5).

---

## 3. Advertisement types

**What it does:** `TypeOfOrder` (`Models/TypeOfOrder.cs`) is a lookup (e.g. sale / rent /
service). Each `Orders` row has `Type_Id`. This is the **only** type dimension today.

**Important:** This is *not* a regular-vs-featured distinction. There is no field anywhere
that marks an ad as "featured" or "premium". Confirmed by searching the whole codebase for
`isFeatured`, `Featured`, `Premium`, `advertisementType`, `Quota` — the only matches are
the cosmetic UI section in §5 and unrelated library text.

---

## 4. The separate `Advertisment` entity (not the listing system)

`Models/Advertisment.cs` defines `Advertisment` (Header, Description, `PostedON`,
`RemovedON`, `CategoryID` → `AdvCategory`) with `AdvImages`. It is registered in the
context (`DbSet<Advertisment>`, `DbSet<AdvCategory>`, `DbSet<AdvImages>`) and has API-side
repos (`AswaqnaBLL/Repository/AdvertismentRepo.cs`, `AdvCategoryRepo.cs`). There is **no
controller, view, or workflow** using it in the web app. It appears to be an abandoned
"promotional banner" stub. **Do not treat `Advertisment` as the featured-ad mechanism.**

---

## 5. Featured / Premium functionality — cosmetic only

**What it looks like:** The home page (`Views/Home/Index.cshtml`) shows a section titled
"العروض المميزة" (Featured Offers) and a carousel bound to `ViewBag.FeaturedOrder`.
`Views/Home/Details.cshtml` and `Views/Home/SingleDetails.cshtml` show a "عروض مميزه"
sidebar bound to the same ViewBag.

**What it actually does:** In `Controllers/HomeController.cs`, `ViewBag.FeaturedOrder` is
populated by a query that selects **all active, non-expired orders** — the only real
"featured" condition is **commented out**:

```csharp
ViewBag.FeaturedOrder = db.Orders
    .Where(o => o.DateOut.Value.Date >= DateTime.UtcNow.Date && o.State == true)
    /*&& o.AppUsers.Id_FetureSubscription > 1*/   // <-- commented out
    ...
```

The commented clause references `AppUsers.Id_FetureSubscription`, a property that is itself
**commented out** in `Models/AppUsers.cs`. So:

- There is **no featured flag** on ads or users.
- "Featured" lists today are just "all active ads".
- This is an **abandoned attempt**, not a working feature.

**Completeness:** **Missing** (UI shell exists, logic does not).

---

## 6. Packages / subscriptions / plans

Two overlapping subscription models exist.

### 6a. `Subscription` → `Subscriptiontype` → `FetureSubscription` (used at registration)

- `Subscription` (`Models/Subscription.cs`): account type name (e.g. "Client").
- `Subscriptiontype` (`Models/Subscriptiontype.cs`): a state/tier under a `Subscription`.
- `FetureSubscription` (`Models/FetureSubscription.cs`): `Name`, `Id_Subscriptiontype`,
  `Value` (price), `Description`. This is the closest thing to a "package/plan".
- `CLientFeatureSubscription` (`Models/CLientFeatureSubscription.cs`): links a `Clients`
  row to a `FetureSubscription` with `TotalValue` and `Valuetype` (free-text).

Admin CRUD for `FetureSubscription` exists:
`Areas/Admin/Controllers/FetureSubscriptionController.cs` (Index/Create/Edit/Delete/Details)
— note the `Value` field is **commented out** throughout this controller, so price editing
is currently disabled in the UI.

Assignment happens at client registration (`LoginController.CreatNewClient`): it creates a
`CLientFeatureSubscription` row with the chosen `FeatureSUbscriptionID`.

### 6b. `Features` → `FeaturesClients` (a second, admin-managed system)

- `Features` (`Models/Features.cs`): `Name`, `SubscrType` (day/week/month in Arabic),
  `SubscrPrice`.
- `FeaturesClients` (`Models/FeaturesClients.cs`): links a `Clients` to a `Features` with
  `SubscrPeriod`, `SubscrDate`, `RenewDate`, `SubscrValue`, `Status`.
- Admin CRUD: `Areas/Admin/Controllers/FeatureClientController.cs` and `FeatureController.cs`
  — includes renew-date calculation helpers (`GetRenewDate`) based on day/week/month.

**Business rules implemented:**

- `Clients` carries `SubscrDate`, `SubscrTypeByMonths`, `RenewDate`.
- Client login is blocked unless `AppUsers.State == true`.
- No code **counts ads against any limit**. No field on any package stores an ad count.

**Completeness:** A subscription/package *data model* is **partially implemented** (two of
them). There are **no quota fields**, **no quota enforcement**, and **no
subscription-expiry job** (renewal dates are stored but nothing acts on them). Payment: **no
integration exists** (prices are stored, never charged).

---

## 7. Advertisement creation & management workflow

- **Merchant/admin (web):** `Admin/Order/Create` → fills `OrderViewModel` → saved as
  `Orders` with +1 month expiry, images, custom fields → redirect to `MyOrder`.
- **API:** `POST api/Order/AddOrderByIdandUser` with `OrderViewModelToApi`.
- **Edit/Delete:** `Admin/Order/Edit`, `Admin/Order/Delete`; API `EditOrderByIdandUser`.
- **No validation** gates creation on any quota, package, or ad-type. The only guard is the
  owner's active `State`.

---

## 8. Property purchase & rental workflow

There is **no transactional buy/rent workflow** (no checkout, contracts, or payment).
"Buy vs rent" is only expressed as a `TypeOfOrder` label on the listing. Customer interest
is expressed through the enquiry mechanism in §9, which is a *contact request*, not a
purchase.

---

## 9. Customer enquiries / leads / notifications — `UserRequest`

**What it does:** A regular `User` can send a "contact request" to the merchant who owns an
ad; the merchant can reply or cancel.

**Model** (`Models/UserRequest.cs`): `RequestId`, `UserId` (sender), `ClientId` (merchant,
as a `Clients` id), `OrderId` (the ad), `Message`, `SendedOn`, `ClientReply`, `ReplayedON`,
`State` (int: `0` new, `1` accepted/replied, `2` rejected — per inline comment
"UnderExecution, accepted, Rejected").

**How it works** (`Controllers/UserRequestController.cs`, repo
`AswaqnaBLL/Repository/UserRequest1.cs`):

- `Create(int OrderId)` (GET) shows a form; `Create(UserRequest)` (POST) saves with
  `SendedOn = today`, `State = 0`, then redirects to Home.
- `MyRequest()` — the user's own sent requests (`GetUserRequests(userId)`).
- `RequestToClient()` `[Authorize]` — **the merchant inbox**: requests where
  `ClientId == loginUserId` (`GetRequestToClient`).
- `ClientResponse(...)` — merchant replies (`State = 1`); `CLientCancelResponse` —
  merchant rejects (`State = 2`).
- `Rating(...)` — a user rates a client (writes `Rating`).

**UI entry point** (`Views/Home/SingleDetails.cshtml`): a button "طلب تواصل" (Request
contact) links to `UserRequest/Create` — but only when
`User.Identity.IsAuthenticated && User.IsInRole("User")`. The merchant's phone/email block
on that page is **commented out**.

**Notifications:** There is **no notification system** — no email, SMS, push, or in-app
badge. The merchant only sees requests by visiting `RequestToClient`. There is a merchant
view at `Views/UserRequest/` plus an admin `Request` area for the *other* `Requests` entity.

**Gaps vs the client's ask:**

- No **enquiry type** (Buy vs Rent) — only a free-text `Message`.
- `ClientId` is set from the sender's own login id in some flows — the binding between the
  enquiry and the ad's merchant needs verification during implementation (the `Create` POST
  trusts the posted `UserRequest`, which is a mass-assignment / spam risk).
- No notification to the merchant.
- Status exists as an int (`State`) but has no friendly labels (New/Contacted/In
  Progress/Closed).

**Completeness:** **Partially implemented.** A working request/reply loop exists; typing,
notification, authorization hardening, and status labels are missing.

---

## 10. Merchant dashboard

The "merchant dashboard" is the `Admin` area used by both Admin and Client roles
(controllers are `[Area("Admin")] [Authorize]`). Merchants use:

- `Order/MyOrder` — their own ads.
- `UserRequest/RequestToClient` — enquiries addressed to them.
- `SavedOrders` — saved ads.

There is **no dedicated merchant portal** separate from the admin area, and **no quota
widget** (because quotas don't exist).

---

## 11. Admin dashboard

`Areas/Admin/` provides broad CRUD: `User`, `Supervisors`, `Category`, `Industry`,
`Area`/`Cites`/`Country`/`Governorates`, `ProductOrService`, `ProductField`, `Field`,
`Order`, `Offer`, `Feature`, `FeatureClient`, `FetureSubscription`, `Subscription`,
`Subscriptiontype`, `Request`, `SavedOrders`, `ClientProductData`, `Home` (dashboard).
This confirms admins can already manage the subscription/feature lookups — a solid base for
package management.

---

## 12. Database models & relationships (key ones)

- `AppUsers` 1—* `Orders` (`Orders.User_Id`), 1—* `Clients` (`Clients.UserId`),
  1—* `UserRequest`, 1—* `Requests`.
- `Clients` *—1 `Industries`; 1—* `FeaturesClients`; 1—* `CLientFeatureSubscription`;
  1—* `UserRequest` (as the merchant side).
- `Orders` *—1 `Areaes`, `TypeOfOrder`, `ProductsOrServices`, `AppUsers`; 1—* `ImageOrder`,
  `FaildsOrder`, `UserRequest`.
- `FetureSubscription` *—1 `Subscriptiontype` *—1 `Subscription`;
  `FetureSubscription` 1—* `CLientFeatureSubscription` *—1 `Clients`.
- `Features` 1—* `FeaturesClients` *—1 `Clients`.

**Ownership note for later:** ads are keyed by `AppUsers` (`Orders.User_Id`) while packages
are keyed by `Clients` (`CLientFeatureSubscription.CLientID`). Quota counting must join
`AppUsers.Id` → `Clients.UserId` → `Clients.Id`.

---

## 13. Related APIs & frontend components (quick index)

| Area | Backend | Frontend |
|---|---|---|
| Listings | `AkarkAPI/Controllers/OrderController.cs`, `Areas/Admin/Controllers/OrderController.cs`, `BLL/Repositories/OrdersRepository.cs` | `Views/Home/Index.cshtml`, `Details.cshtml`, `SingleDetails.cshtml`, `Areas/Admin/Views/Order/*` |
| Packages | `Areas/Admin/Controllers/FetureSubscriptionController.cs`, `FeatureController.cs`, `FeatureClientController.cs` | `Areas/Admin/Views/FetureSubscription/*`, `Feature/*`, `FeatureClient/*`, `Views/Login/CreatNewClient.cshtml` |
| Enquiries | `Controllers/UserRequestController.cs`, `AswaqnaBLL/Repository/UserRequest1.cs` | `Views/UserRequest/*`, button in `Views/Home/SingleDetails.cshtml` |
| "Featured" (cosmetic) | `Controllers/HomeController.cs` | `Views/Home/Index.cshtml`, `Details.cshtml`, `SingleDetails.cshtml` |

---

## 14. Confirmed findings vs assumptions

**Confirmed by reading code:**

- `Orders` is the listing; no featured/type-vs-featured field exists.
- Featured UI is cosmetic (filter commented out).
- No quota field or enforcement anywhere.
- `UserRequest` is a working contact-request loop without typing or notifications.
- Two subscription models exist; registration uses `FetureSubscription` +
  `CLientFeatureSubscription`.

**Assumptions (to verify / confirm with client):**

- `TypeOfOrder` rows correspond to sale/rent/etc. (names are data-driven; not verified
  against live DB — `AkarakDB250221.bak` exists but was not restored).
- `State == true` universally means "published"; confirmed in queries but worth a DB check.
