# Akaraq — Client Requirements Analysis: Executive Summary

> **Status:** Investigation & planning only. No application source code, database, or
> dependencies were modified while producing this analysis.
>
> **Scope:** The client's four requested enhancements, analysed against the existing
> codebase (`Aswaqna.sln`).

---

## 1. What the system is

Despite the folder name "real estate platform", the codebase is a **generic Arabic
classifieds / marketplace** ("Aswaqna" = "our markets", branded "Akarak/عقارك" in the
layout for real-estate ads). It is a .NET Core 3.1 solution with four projects:

| Project | Role |
|---|---|
| `AswaqnaDAL` | EF Core models, `AswaknaContext`, ViewModels, migrations |
| `AswaqnaBLL` | Repository interfaces + implementations used by the MVC web app |
| `BLL` (`APIServices`) | Repository layer used by the Web API |
| `Aswaqnaa` | ASP.NET Core MVC web app (public site + `Admin` area dashboard) |
| `AkarkAPI` | ASP.NET Core Web API (mobile/SPA backend) |

**Roles** (seeded in `AswaknaContext.OnModelCreating`): `Admin` (1), `Client` (2, = the
merchant/agent), `User` (3, = regular customer), `Supervisor` (4).

**The advertisement entity is `Orders`** (`AswaqnaDAL/Models/Orders.cs`) — title,
description, price (`Value`), area, type (`TypeOfOrder`: sale/rent/…), owner
(`User_Id`), product/category, `State` (active flag), `DateIn`/`DateOut` (publish /
expiry). The separate `Advertisment` entity is an unused banner/promo stub and is **not**
the listing system.

---

## 2. What the client wants

1. **Separate Featured and Regular advertisements**, each with a per-merchant quota driven
   by the merchant's package.
2. **Configurable advertisement packages** defining the number of allowed regular and
   featured ads, assignable to merchants by the admin.
3. **Customer "interested in buying/renting" workflow** so merchants learn when a user
   wants a property, with a merchant-side view to manage those enquiries.
4. **Visually distinguish featured vs regular ads** across the site and dashboards.

---

## 3. What is already implemented

| Capability | Status | Evidence |
|---|---|---|
| Advertisement CRUD (`Orders`) | **Implemented** | `Areas/Admin/Controllers/OrderController.cs`, `AkarkAPI/Controllers/OrderController.cs` |
| Ad expiry / active flag | **Implemented (partial logic)** | `Orders.DateOut`, `Orders.State`; `DateOut = DateIn.AddMonths(1)` hard-coded |
| A subscription/package data model | **Partially implemented** | `Subscription`, `Subscriptiontype`, `FetureSubscription`, `CLientFeatureSubscription`, `Features`, `FeaturesClients` |
| Package assignment at registration | **Partially implemented** | `LoginController.CreatNewClient` writes a `CLientFeatureSubscription` row |
| Customer enquiry / lead workflow | **Partially implemented** | `UserRequest` model, `UserRequestController`, `UserRequest1` repo, "طلب تواصل" button in `SingleDetails.cshtml` |
| "Featured" section in UI | **Cosmetic only (fake)** | `HomeController` populates `ViewBag.FeaturedOrder` with *all* active ads; the real filter is commented out |

---

## 4. What needs modification vs built from scratch

**Must be built (missing):**

- A real **featured flag / ad type** on `Orders` (none exists today).
- **Quota fields** on packages (regular limit, featured limit) and **quota enforcement**
  in ad creation (none exists — any merchant can create unlimited ads).
- A **remaining-quota display** for merchants.
- **Enquiry type** (Buy/Rent), **status lifecycle labels**, and **merchant notification**
  for enquiries.
- **Visual differentiation** of featured vs regular cards (badge/border/section) driven by
  a real flag.

**Can be reused / extended:**

- `Orders` → add ad-type/featured columns.
- The package tables (`FetureSubscription` + `CLientFeatureSubscription`) → add quota
  columns instead of new tables; or add a dedicated `Package` concept if the client wants
  clean separation (decision needed).
- `UserRequest` → add `EnquiryType` and reuse the existing merchant inbox
  (`RequestToClient`) and `State` field for statuses.

---

## 5. Main technical risks

1. **Two parallel subscription models** exist (`Features`/`FeaturesClients` vs
   `FetureSubscription`/`CLientFeatureSubscription`). Picking the wrong one to extend will
   create confusion. Registration uses `FetureSubscription` + `CLientFeatureSubscription`.
2. **No quota enforcement exists anywhere**, so adding it changes merchant behaviour and
   needs clear rules for edge cases (expiry, downgrade, package change).
3. **Ownership ambiguity**: ads are owned by `Orders.User_Id` (an `AppUsers` id), but
   packages are attached to `Clients` (a separate table keyed by `UserId`). Quota counting
   must bridge `AppUsers` ↔ `Clients`.
4. **Plain-text passwords** and other security weaknesses exist; not in scope but worth
   flagging before go-live.
5. The "featured" UI already *looks* done, which can mislead stakeholders into thinking
   the feature exists. It does not.

---

## 6. Recommended implementation sequence

1. **Packages & quota data model** (DB + admin CRUD + assignment).
2. **Featured flag on `Orders`** + ad-type selection in create/edit.
3. **Quota enforcement + remaining-quota display** for merchants.
4. **Enquiry type + merchant notification + status management**.
5. **Visual differentiation** of featured ads (depends on step 2).

See `06-implementation-plan.md` for the task-level roadmap.

---

## 7. Questions requiring client confirmation (high level)

- Does "package" mean extending the existing subscription tables, or a new clean `Package`
  entity?
- Are packages time-bound subscriptions (expiry/renewal) or permanent assignments?
- When a quota is exceeded or a package is downgraded, what happens to existing ads?
- Is "Featured" a per-ad choice by the merchant, an admin action, or a paid upgrade?
- Should enquiries notify merchants in-app only, or also via email/SMS/WhatsApp?
- Is online payment in scope? (No payment integration currently exists.)

The full list with rationale is in `07-client-clarification-questions.md`.
