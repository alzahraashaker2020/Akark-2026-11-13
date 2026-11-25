using System;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AswaqnaDAL.Models
{
    public partial class AswaknaContext : DbContext
    {
        public AswaknaContext()
        {
        }

        public AswaknaContext(DbContextOptions<AswaknaContext> options)
            :base(options)
        {
        }

        public virtual DbSet<ProjectUnit> ProjectUnits {get;set;}
        public virtual DbSet<AdvertisingService> AdvertisingServices {get;set;}
        public virtual DbSet<AdvertisingRequest> AdvertisingRequests {get;set;}
        public virtual DbSet<ListingView> ListingViews {get;set;}
        public virtual DbSet<SiteContactSettings> SiteContactSettings { get; set; }
        public virtual DbSet<Categories> Categories { get; set; }
        public virtual DbSet<Clients> Clients { get; set; }
        public virtual DbSet<ClientType> ClientTypes { get; set; }
        public virtual DbSet<ClientUserRole> ClientUserRoles { get; set; }
        public virtual DbSet<ClientUsers> ClientUsers { get; set; }
        public virtual DbSet<DocumentType> DocumentTypes { get; set; }
        public virtual DbSet<ClientPackageRequest> ClientPackageRequests { get; set; }
        public virtual DbSet<ClientDocument> ClientDocuments { get; set; }
        public virtual DbSet<ClientDocumentFile> ClientDocumentFiles { get; set; }
        public virtual DbSet<ClientTypeDocument> ClientTypeDocuments { get; set; }
        public virtual DbSet<Features> Features { get; set; }
        public virtual DbSet<FeaturesClients> FeaturesClients { get; set; }
        public virtual DbSet<Fields> Fields { get; set; }
        public virtual DbSet<Industries> Industries { get; set; }
        public virtual DbSet<IndustryCategories> IndustryCategories { get; set; }
        public virtual DbSet<Offers> Offers { get; set; }
        public virtual DbSet<ProductData> ProductData { get; set; }
        public virtual DbSet<ProductFields> ProductFields { get; set; }
        public virtual DbSet<ProductsOrServices> ProductsOrServices { get; set; }
        public virtual DbSet<RequestDetails> RequestDetails { get; set; }
        public virtual DbSet<Requests> Requests { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<AppUsers> AppUsers { get; set; }
        public virtual DbSet<Maintenance> Maintenances { set; get; }
        public virtual DbSet<Rating> Ratings { set; get; }
        public virtual DbSet<Areaes> Areaes { get; set; }
        public virtual DbSet<Cites> Cites { get; set; }
        public virtual DbSet<Countres> Countres { get; set; }
        public virtual DbSet<Governorates> Governorates { get; set; }
        public virtual DbSet<ImageOrder> ImageOrder { get; set; }
        public virtual DbSet<OrderHistory> OrderHistories { get; set; }
        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<Subscription> Subscriptions { get; set; }
        public virtual DbSet<Subscriptiontype> Subscriptiontypes { get; set; }
        public virtual DbSet<TypeOfOrder> TypeOfOrders { get; set; }
        public virtual DbSet<PromotionProduct> PromotionProducts { get; set; }
        public virtual DbSet<OrderPromotion> OrderPromotions { get; set; }
        public virtual DbSet<PromotionCreditLedger> PromotionCreditLedgers { get; set; }
        public virtual DbSet<FetureSubscription> FetureSubscriptions { get; set; }
        public virtual DbSet<FaildsOrder> FaildsOrders { get; set; }

        public virtual DbSet<UserRequestMessage> UserRequestMessages { get; set; }
        public virtual DbSet<UserRequestEvent> UserRequestEvents { get; set; }
        public virtual DbSet<UserRequest> UserRequests { get; set; }
        public virtual DbSet<SavedOrder>SavedOrders { get; set; }

        public virtual DbSet<Advertisment> Advertisment { get; set; }
        public virtual DbSet<AdvCategory> AdvCategory { get; set; }
        public virtual DbSet<AdvImages> AdvImage { get; set; }



        public virtual DbSet<CLientFeatureSubscription> CLientFeatureSubscriptions { get; set; }


        public virtual DbSet<AdvertisingRequestArea> AdvertisingRequestAreas {get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdvertisingRequestArea>(b=>{b.HasIndex(a=>new{a.RequestId,a.AreaId}).IsUnique();b.HasIndex(a=>a.AreaId);b.HasOne<AdvertisingRequest>().WithMany(r=>r.TargetAreas).HasForeignKey(a=>a.RequestId).OnDelete(DeleteBehavior.Cascade);b.HasOne<Areaes>().WithMany().HasForeignKey(a=>a.AreaId).OnDelete(DeleteBehavior.Restrict);});
            modelBuilder.Entity<ProjectUnit>(b=>{b.HasIndex(u=>new{u.AdvertisingRequestId,u.OrderId}).IsUnique();});
            modelBuilder.Entity<AdvertisingService>(b=>{b.Property(s=>s.Price).HasPrecision(18,2);});
            modelBuilder.Entity<AdvertisingRequest>(b=>{b.Property(s=>s.Price).HasPrecision(18,2);b.Property(s=>s.UnitPrice).HasPrecision(18,2);b.HasIndex(s=>new{s.Status,s.StartsOn,s.EndsOn});b.HasIndex(s=>s.ClientId);});
            modelBuilder.Entity<ListingView>(b=>{b.Property(v=>v.VisitorKey).HasMaxLength(64).IsRequired();b.Property(v=>v.Day).HasColumnType("date");b.HasIndex(v=>new{v.OrderId,v.Day,v.VisitorKey}).IsUnique();b.HasIndex(v=>v.Day);});
      
            modelBuilder.Entity<PromotionProduct>(entity =>
            {
                entity.ToTable("PromotionProducts");
                entity.Property(p=>p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p=>p.NameEn).IsRequired().HasMaxLength(100);
                entity.HasIndex(p=>p.Name).IsUnique();entity.HasIndex(p=>p.NameEn).IsUnique();
                entity.HasCheckConstraint("CK_PromotionProducts_Terms","[CreditCost] BETWEEN 1 AND 1000000 AND [DurationDays] BETWEEN 1 AND 90");
                entity.HasData(new{Id=1,Name="إعلان مميز — ٧ أيام",NameEn="Featured listing — 7 days",CreditCost=1,DurationDays=7,State=true});
            });
            modelBuilder.Entity<OrderPromotion>(entity =>
            {
                entity.ToTable("OrderPromotions");
                entity.Property(p=>p.OrderTitle).IsRequired();
                entity.Property(p=>p.ProductName).IsRequired().HasMaxLength(100);
                entity.Property(p=>p.ProductNameEn).IsRequired().HasMaxLength(100);
                entity.Property(p=>p.OperationKey).IsRequired().HasMaxLength(80);
                entity.HasIndex(p=>p.OperationKey).IsUnique();entity.HasIndex(p=>p.CreditLedgerId).IsUnique();
                entity.HasIndex(p=>new{p.OrderId,p.EndsOn});entity.HasIndex(p=>new{p.ClientId,p.StartsOn});
                entity.HasOne(p=>p.Order).WithMany(o=>o.OrderPromotions).HasForeignKey(p=>p.OrderId).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(p=>p.Client).WithMany().HasForeignKey(p=>p.ClientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p=>p.ClientSubscription).WithMany().HasForeignKey(p=>p.ClientSubscriptionId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p=>p.PromotionProduct).WithMany().HasForeignKey(p=>p.PromotionProductId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p=>p.CreditLedger).WithMany().HasForeignKey(p=>p.CreditLedgerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(p=>p.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(p=>p.StoppedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_OrderPromotions_Terms","[CreditCost] BETWEEN 1 AND 1000000 AND [DurationDays] BETWEEN 1 AND 90 AND [EndsOn]>[StartsOn]");
            });
            modelBuilder.Entity<CLientFeatureSubscription>(entity =>
            {
                entity.Property(s=>s.PlanName).HasMaxLength(100);
                entity.Property(s=>s.PlanNameEn).HasMaxLength(100);
                entity.Property(s=>s.Currency).HasMaxLength(3);
                entity.Property(s=>s.BaseAmount).HasColumnType("decimal(18,2)");
                entity.Property(s=>s.TaxRate).HasColumnType("decimal(18,2)");
                entity.Property(s=>s.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(s=>s.OperationKey).HasMaxLength(80);
                entity.HasIndex(s=>s.CLientID).IsUnique().HasFilter("[IsManaged] = 1 AND [IsActive] = 1");
                entity.HasIndex(s=>s.OperationKey).IsUnique().HasFilter("[OperationKey] IS NOT NULL");
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(s=>s.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_CLientFeatureSubscriptions_Managed","[IsManaged]=0 OR ([StartDate] IS NOT NULL AND [PlanName] IS NOT NULL AND [PlanNameEn] IS NOT NULL AND [Currency] IS NOT NULL AND [BillingPeriodMonths] IN (1,3,12) AND (([IsFreePlan]=1 AND [EndDate] IS NULL) OR ([IsFreePlan]=0 AND [EndDate] IS NOT NULL AND [EndDate]>[StartDate])) AND [ActiveListingLimit]>=0 AND [ListingDurationDays]>=1 AND [MaxImages] BETWEEN 1 AND 40 AND [TeamMembersLimit]>=1 AND [MonthlyPromotionCredits]>=0 AND [BaseAmount]>=0 AND [TotalAmount]>=0 AND [TaxRate] BETWEEN 0 AND 100)");
            });
            modelBuilder.Entity<PromotionCreditLedger>(entity =>
            {
                entity.ToTable("PromotionCreditLedgers");
                entity.Property(l=>l.ReasonCode).IsRequired().HasMaxLength(40);
                entity.Property(l=>l.Note).HasMaxLength(1000);
                entity.Property(l=>l.OperationKey).IsRequired().HasMaxLength(80);
                entity.HasIndex(l=>l.OperationKey).IsUnique();
                entity.HasIndex(l=>new{l.ClientSubscriptionId,l.PeriodStart});
                entity.HasOne(l=>l.ClientSubscription).WithMany().HasForeignKey(l=>l.ClientSubscriptionId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Clients>().WithMany().HasForeignKey(l=>l.ClientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(l=>l.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_PromotionCreditLedgers_Period","[ExpiresOn]>[PeriodStart] AND [Delta]<>0");
            });
            modelBuilder.Entity<FetureSubscription>(entity =>
            {
                entity.Property(p=>p.NameEn).HasMaxLength(100);
                entity.Property(p=>p.DescriptionEn).HasMaxLength(2000);
                entity.Property(p=>p.Currency).HasMaxLength(3);
                entity.Property(p=>p.IsConfigured).HasDefaultValue(false).ValueGeneratedNever();
                entity.Property(p=>p.State).HasDefaultValue(true).ValueGeneratedNever();
                entity.Property(p=>p.IsDefaultFree).HasDefaultValue(false).ValueGeneratedNever();
                entity.Property(p=>p.ActiveListingLimit).HasDefaultValue(0).ValueGeneratedNever();
                entity.Property(p=>p.ListingDurationDays).HasDefaultValue(30).ValueGeneratedNever();
                entity.Property(p=>p.MaxImages).HasDefaultValue(8).ValueGeneratedNever();
                entity.Property(p=>p.TeamMembersLimit).HasDefaultValue(1).ValueGeneratedNever();
                entity.Property(p=>p.MonthlyPromotionCredits).HasDefaultValue(0).ValueGeneratedNever();
                entity.Property(p=>p.MonthlyPrice).HasColumnType("decimal(18,2)").HasDefaultValue(0m).ValueGeneratedNever();
                entity.Property(p=>p.QuarterlyPrice).HasColumnType("decimal(18,2)").HasDefaultValue(0m).ValueGeneratedNever();
                entity.Property(p=>p.AnnualPrice).HasColumnType("decimal(18,2)").HasDefaultValue(0m).ValueGeneratedNever();
                entity.Property(p=>p.TaxRate).HasColumnType("decimal(18,2)").HasDefaultValue(0m).ValueGeneratedNever();
                entity.HasIndex(p=>p.IsDefaultFree).IsUnique().HasFilter("[IsDefaultFree] = 1 AND [State] = 1 AND [IsConfigured] = 1");
                entity.HasCheckConstraint("CK_FetureSubscriptions_Limits","[ActiveListingLimit] BETWEEN 0 AND 100000 AND [ListingDurationDays] BETWEEN 1 AND 3650 AND [MaxImages] BETWEEN 1 AND 40 AND [TeamMembersLimit] BETWEEN 1 AND 1000 AND [MonthlyPromotionCredits] BETWEEN 0 AND 1000000");
                entity.HasCheckConstraint("CK_FetureSubscriptions_Prices","[MonthlyPrice] BETWEEN 0 AND 1000000000 AND [QuarterlyPrice] BETWEEN 0 AND 1000000000 AND [AnnualPrice] BETWEEN 0 AND 1000000000 AND [TaxRate] BETWEEN 0 AND 100");
                entity.HasCheckConstraint("CK_FetureSubscriptions_Configured","[IsConfigured]=0 OR ([NameEn] IS NOT NULL AND LEN(LTRIM(RTRIM([NameEn]))) BETWEEN 1 AND 100 AND [DescriptionEn] IS NOT NULL AND LEN(LTRIM(RTRIM([DescriptionEn]))) BETWEEN 1 AND 2000 AND LEN(LTRIM(RTRIM([Name]))) BETWEEN 1 AND 100 AND LEN(LTRIM(RTRIM([Description]))) BETWEEN 1 AND 2000 AND [Currency] IS NOT NULL AND DATALENGTH([Currency])=6 AND [Currency] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^A-Z]%')");
                entity.HasCheckConstraint("CK_FetureSubscriptions_Free","[IsDefaultFree]=0 OR ([IsConfigured]=1 AND [State]=1 AND [MonthlyPrice]=0 AND [QuarterlyPrice]=0 AND [AnnualPrice]=0 AND [MonthlyPromotionCredits]=0)");
            });
            modelBuilder.Entity<AppUsers>().Property(u => u.PasswordHash).HasMaxLength(500);
            modelBuilder.Entity<AppUsers>().Property(u => u.SecurityStamp).IsConcurrencyToken().IsRequired().HasMaxLength(64).HasDefaultValueSql("CONVERT(nvarchar(36), NEWID())");
            modelBuilder.Entity<ClientUserRole>(entity =>
            {
                entity.ToTable("ClientUserRoles");
                entity.Property(r=>r.CanManagePromotions).HasDefaultValue(false).ValueGeneratedNever();
                entity.Property(r=>r.CanManageInterests).HasDefaultValue(false).ValueGeneratedNever();
                entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
                entity.Property(r => r.NameEn).IsRequired().HasMaxLength(100);
                entity.HasIndex(r => r.Name).IsUnique(); entity.HasIndex(r => r.NameEn).IsUnique();
                entity.HasCheckConstraint("CK_ClientUserRoles_Name", "LEN(LTRIM(RTRIM([Name]))) > 0");
                entity.HasCheckConstraint("CK_ClientUserRoles_NameEn", "LEN(LTRIM(RTRIM([NameEn]))) > 0");
                entity.HasData(
                new { Id = 1, Name = "مدير", NameEn = "Manager", State = true, CanManageUsers = false, CanManageOrders = true, CanManageDocuments = false, CanManagePromotions = false, CanManageInterests = false },
                new { Id = 2, Name = "مسؤول إعلانات", NameEn = "Listing editor", State = true, CanManageUsers = false, CanManageOrders = true, CanManageDocuments = false, CanManagePromotions = false, CanManageInterests = false },
                new { Id = 3, Name = "مسؤول تواصل", NameEn = "Contact agent", State = true, CanManageUsers = false, CanManageOrders = false, CanManageDocuments = false, CanManagePromotions = false, CanManageInterests = false },
                new { Id = 4, Name = "مشاهدة فقط", NameEn = "Viewer", State = true, CanManageUsers = false, CanManageOrders = false, CanManageDocuments = false, CanManagePromotions = false, CanManageInterests = false });
            });
            modelBuilder.Entity<ClientUsers>(entity =>
            {
                entity.ToTable("ClientUsers");
                entity.Property(m => m.NormalizedUserName).IsRequired().HasMaxLength(50);
                entity.Property(m => m.RowVersion).IsRowVersion();
                entity.HasIndex(m => m.UserId).IsUnique(); entity.HasIndex(m => m.NormalizedUserName).IsUnique();
                entity.HasOne(m => m.Client).WithMany().HasForeignKey(m => m.ClientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m => m.User).WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m => m.ClientUserRole).WithMany().HasForeignKey(m => m.ClientUserRoleId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(m => m.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(m => m.UpdatedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_ClientUsers_SessionVersion","[SessionVersion] >= 1");
                entity.HasCheckConstraint("CK_ClientUsers_NormalizedUserName","LEN(LTRIM(RTRIM([NormalizedUserName]))) BETWEEN 3 AND 50");
            });
            modelBuilder.Entity<OrderHistory>(entity =>
            {
                entity.Property(h=>h.Action).HasMaxLength(30).IsRequired();
                entity.Property(h=>h.Source).HasMaxLength(20).IsRequired();
                entity.Property(h=>h.OrderTitle).IsRequired();
                entity.Property(h=>h.ChangedFields).HasMaxLength(500);
                entity.HasIndex(h=>new{h.OriginalOrderId,h.Id});
                entity.HasIndex(h=>new{h.ClientId,h.OccurredOn});
                entity.HasOne(h=>h.Order).WithMany().HasForeignKey(h=>h.OrderId).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(h=>h.Client).WithMany().HasForeignKey(h=>h.ClientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(h=>h.OwnerUser).WithMany().HasForeignKey(h=>h.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(h=>h.ActorUser).WithMany().HasForeignKey(h=>h.ActorUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_OrderHistories_Action","[Action] IN ('Baseline','Created','Published','Paused','Republished','Updated','MediaUpdated','Deleted')");
            });
            modelBuilder.Entity<UserRequest>().HasIndex(r=>r.OriginalOrderId);
            // Retain existing single-column indexes; EF 8 no longer creates these by convention alongside composite indexes.
            modelBuilder.Entity<UserRequest>().HasIndex(r=>r.ClientId);
            modelBuilder.Entity<UserRequest>().HasIndex(r=>r.UserId);
            modelBuilder.Entity<OrderPromotion>().HasIndex(p=>p.OriginalOrderId);
            modelBuilder.Entity<UserRequest>(entity =>
            {
                entity.Property(r=>r.IsInterest).HasDefaultValue(false);
                entity.Property(r=>r.ContactName).HasMaxLength(100);
                entity.Property(r=>r.ContactPhone).HasMaxLength(24);
                entity.Property(r=>r.ContactEmail).HasMaxLength(254);
                entity.Property(r=>r.GuestAccessHash).HasMaxLength(64);
                entity.HasCheckConstraint("CK_UserRequests_Guest","UserId IS NOT NULL OR (IsInterest=1 AND ContactName IS NOT NULL AND ContactPhone IS NOT NULL AND ContactConsentOn IS NOT NULL AND GuestAccessHash IS NOT NULL)");
                entity.HasIndex(r=>new{r.GuestAccessHash,r.OrderId}).IsUnique().HasFilter("[GuestAccessHash] IS NOT NULL AND [UserId] IS NULL AND [IsInterest] = 1 AND [OrderId] IS NOT NULL");
                entity.HasCheckConstraint("CK_UserRequests_Interest","IsInterest=0 OR (InterestType IS NOT NULL AND InterestType IN (1,2) AND State BETWEEN 0 AND 3 AND OrderTitle IS NOT NULL AND UpdatedOn IS NOT NULL)");
                entity.Property(r=>r.RowVersion).IsRowVersion();
                entity.HasIndex(r=>new{r.UserId,r.OrderId}).IsUnique().HasFilter("[IsInterest] = 1 AND [OrderId] IS NOT NULL AND [UserId] IS NOT NULL");
                entity.HasIndex(r=>new{r.ClientId,r.IsInterest,r.State,r.UpdatedOn});
                entity.HasOne(r=>r.Order).WithMany(o=>o.UserRequests).HasForeignKey(r=>r.OrderId).OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(r=>r.user).WithMany(u=>u.UserRequests).HasForeignKey(r=>r.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r=>r.Client).WithMany(c=>c.UserRequests).HasForeignKey(r=>r.ClientId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<UserRequestMessage>(entity =>
            {
                entity.Property(m=>m.Body).HasMaxLength(2000).IsRequired();
                entity.HasCheckConstraint("CK_UserRequestMessages_Body","LEN(LTRIM(RTRIM(Body)))>0");
                entity.Property(m=>m.OperationKey).HasMaxLength(80).IsRequired();
                entity.HasIndex(m=>m.OperationKey).IsUnique();
                entity.HasIndex(m=>new{m.RequestId,m.Id});
                entity.HasOne(m=>m.Request).WithMany(r=>r.Messages).HasForeignKey(m=>m.RequestId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m=>m.Sender).WithMany().HasForeignKey(m=>m.SenderId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<UserRequestEvent>(entity =>
            {
                entity.Property(e=>e.EventType).HasMaxLength(30).IsRequired();
                entity.HasCheckConstraint("CK_UserRequestEvents_Type","EventType IN (N'Created',N'Contacted',N'Closed',N'Cancelled',N'Reopened',N'AccountLinked')");
                entity.HasIndex(e=>new{e.RequestId,e.Id});
                entity.HasOne(e=>e.Request).WithMany(r=>r.Events).HasForeignKey(e=>e.RequestId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e=>e.Actor).WithMany().HasForeignKey(e=>e.ActorId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Orders>().HasOne<Clients>().WithMany().HasForeignKey(o => o.ClientId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Orders>().HasOne<AppUsers>().WithMany().HasForeignKey(o => o.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Orders>().HasOne<AppUsers>().WithMany().HasForeignKey(o => o.UpdatedByUserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ClientDocument>(entity =>
            {
                entity.ToTable("ClientDocuments");
                entity.Property(d => d.ExpiryDate).HasColumnType("date");
                entity.Property(d => d.ReviewNote).HasMaxLength(1000);
                entity.Property(d => d.RowVersion).IsRowVersion();
                entity.HasIndex(d => new { d.ClientId, d.ClientTypeDocumentId, d.Version }).IsUnique();
                entity.HasOne(d => d.Client).WithMany().HasForeignKey(d => d.ClientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(d => d.ClientTypeDocument).WithMany().HasForeignKey(d => d.ClientTypeDocumentId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(d => d.SubmittedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<AppUsers>().WithMany().HasForeignKey(d => d.ReviewedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_ClientDocuments_Status", "[Status] IN (0,1,2)");
                entity.HasCheckConstraint("CK_ClientDocuments_Version", "[Version] >= 1");
                entity.HasCheckConstraint("CK_ClientDocuments_Files", "[MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50");
                entity.HasCheckConstraint("CK_ClientDocuments_Size", "[MaxFileSizeMB] BETWEEN 1 AND 25");
                entity.HasCheckConstraint("CK_ClientDocuments_Formats", "[AllowImages] = 1 OR [AllowPdf] = 1");
                entity.HasCheckConstraint("CK_ClientDocuments_Review", "([Status] = 0 AND [ReviewedByUserId] IS NULL AND [ReviewedOn] IS NULL) OR ([Status] IN (1,2) AND [ReviewedByUserId] IS NOT NULL AND [ReviewedOn] IS NOT NULL AND ([Status] = 1 OR ([ReviewNote] IS NOT NULL AND LEN(LTRIM(RTRIM([ReviewNote]))) > 0)))");
            });
            modelBuilder.Entity<ClientDocumentFile>(entity =>
            {
                entity.ToTable("ClientDocumentFiles");
                entity.Property(f => f.StorageName).IsRequired().HasMaxLength(50);
                entity.Property(f => f.OriginalName).IsRequired().HasMaxLength(150);
                entity.Property(f => f.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(f => f.FileHash).IsRequired().HasMaxLength(64);
                entity.HasIndex(f => f.StorageName).IsUnique();
                entity.HasOne(f => f.ClientDocument).WithMany(d => d.Files).HasForeignKey(f => f.ClientDocumentId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_ClientDocumentFiles_Length", "[Length] > 0 AND [Length] <= 26214400");
            });
            modelBuilder.Entity<DocumentType>(entity =>
            {
                entity.ToTable("DocumentTypes");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.HasIndex(e => e.NameEn).IsUnique();
                entity.HasCheckConstraint("CK_DocumentTypes_Name", "LEN(LTRIM(RTRIM([Name]))) > 0");
                entity.HasCheckConstraint("CK_DocumentTypes_NameEn", "LEN(LTRIM(RTRIM([NameEn]))) > 0");
            });
            modelBuilder.Entity<ClientTypeDocument>(entity =>
            {
                entity.ToTable("ClientTypeDocuments");
                entity.HasIndex(e => new { e.ClientTypeId, e.DocumentTypeId }).IsUnique();
                entity.HasOne(e => e.ClientType).WithMany().HasForeignKey(e => e.ClientTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.DocumentType).WithMany().HasForeignKey(e => e.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_ClientTypeDocuments_Files", "[MinFiles] >= 1 AND [MaxFiles] >= [MinFiles] AND [MaxFiles] <= 50");
                entity.HasCheckConstraint("CK_ClientTypeDocuments_Size", "[MaxFileSizeMB] >= 1 AND [MaxFileSizeMB] <= 25");
                entity.HasCheckConstraint("CK_ClientTypeDocuments_Formats", "[AllowImages] = 1 OR [AllowPdf] = 1");
            });

            modelBuilder.Entity<ClientType>(entity =>
            {
                entity.ToTable("ClientTypes");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.HasIndex(e => e.NameEn).IsUnique();
                entity.HasCheckConstraint("CK_ClientTypes_Name", "LEN(LTRIM(RTRIM([Name]))) > 0");
                entity.HasCheckConstraint("CK_ClientTypes_NameEn", "LEN(LTRIM(RTRIM([NameEn]))) > 0");
            });

            modelBuilder.Entity<Categories>(entity =>
            {
                entity.HasIndex(x => x.IndustryId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Desc)
                    .IsRequired()
                    .HasColumnName("desc");

                entity.Property(e => e.IndustryId).HasColumnName("industryID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(100);

                entity.Property(e => e.Image)
                    .HasColumnName("image")
                    .HasMaxLength(150);

                entity.Property(e => e.State).HasColumnName("state");

                entity.HasOne(d => d.Industry)
                    .WithMany(p => p.Categories)
                    .HasForeignKey(x => x.IndustryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Categories_IndustryFields");
            });

            modelBuilder.Entity<Clients>().HasOne(c => c.ClientType)
                .WithMany().HasForeignKey(c => c.ClientTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Clients>(entity => 
            {
                entity.HasIndex(x => x.IndustryId);

                entity.HasIndex(x => x.UserId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IndustryId).HasColumnName("industryID");

                entity.Property(e => e.RenewDate)
                    .HasColumnName("renew_date")
                    .HasColumnType("date");

                entity.Property(e => e.DeleteState).HasColumnName("delete_state");

                entity.Property(e => e.SubscrDate)
                    .HasColumnName("subscr_date")
                    .HasColumnType("date");

                entity.Property(e => e.SubscrTypeByMonths).HasColumnName("subscr_type_by_months");



                entity.Property(e => e.UserId).HasColumnName("userID");

                entity.HasOne(d => d.Industry)
                    .WithMany(p => p.Clients)
                    .HasForeignKey(x => x.IndustryId)
                    .HasConstraintName("FK_Clients_IndustryFields");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Clients)
                    .HasForeignKey(x => x.UserId)
                    .HasConstraintName("FK_Clients_Users");
            });

            modelBuilder.Entity<Features>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(50);

                entity.Property(e => e.SubscrPrice).HasColumnName("subscr_price");

                entity.Property(e => e.SubscrType)
                    .HasColumnName("subscr_type")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<FeaturesClients>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ClientId).HasColumnName("client_id");

                entity.Property(e => e.FeatureId).HasColumnName("feature_id");

                entity.Property(e => e.RenewDate)
                    .HasColumnName("renew_date")
                    .HasColumnType("date");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.SubscrDate)
                    .HasColumnName("subscr_date")
                    .HasColumnType("date");

                entity.Property(e => e.SubscrPeriod).HasColumnName("subscr_period");

                entity.Property(e => e.SubscrValue).HasColumnName("subscr_value");

                entity.HasOne(d => d.Client)
                    .WithMany(p => p.FeaturesClients)
                    .HasForeignKey(x => x.ClientId)
                    .HasConstraintName("FK_FeaturesClients_Clients");

                entity.HasOne(d => d.Feature)
                    .WithMany(p => p.FeaturesClients)
                    .HasForeignKey(x => x.FeatureId)
                    .HasConstraintName("FK_FeaturesClients_Features");
            });

            modelBuilder.Entity<Fields>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Caption)
                    .IsRequired()
                    .HasColumnName("caption")
                    .HasMaxLength(50);

                entity.Property(e => e.MaxLength).HasColumnName("maxLength");

                entity.Property(e => e.MaxValue).HasColumnName("maxValue");

                entity.Property(e => e.MinValue).HasColumnName("minValue");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(50);

                entity.Property(e => e.State).HasColumnName("state");

                entity.Property(e => e.ToolAdd)
                    .IsRequired()
                    .HasColumnName("toolAdd")
                    .HasMaxLength(50);

                entity.Property(e => e.ToolEdit)
                    .IsRequired()
                    .HasColumnName("toolEdit")
                    .HasMaxLength(50);

                entity.Property(e => e.ToolView)
                    .IsRequired()
                    .HasColumnName("toolView")
                    .HasMaxLength(50);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasColumnName("type")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Industries>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Desc)
                    .IsRequired()
                    .HasColumnName("desc");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<IndustryCategories>(entity =>
            {
                entity.HasIndex(x => x.CategoryId);

                entity.HasIndex(x => x.IndustryId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.CategoryId).HasColumnName("categoryID");

                entity.Property(e => e.Desc).HasColumnName("desc");

                entity.Property(e => e.IndustryId).HasColumnName("industryID");

                entity.Property(e => e.State).HasColumnName("state");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.IndustryCategories)
                    .HasForeignKey(x => x.CategoryId)
                    .HasConstraintName("FK_IndustryCategories_Categories");

                entity.HasOne(d => d.Industry)
                    .WithMany(p => p.IndustryCategories)
                    .HasForeignKey(x => x.IndustryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_IndustryCategories_IndustryFields");
            });

            modelBuilder.Entity<Offers>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ClientId).HasColumnName("clientId");

                entity.Property(e => e.Desc)
                    .IsRequired()
                    .HasColumnName("desc");

                entity.Property(e => e.DisplayDate)
                    .HasColumnName("displayDate")
                    .HasColumnType("date");

                entity.Property(e => e.Image)
                    .IsRequired()
                    .HasColumnName("image")
                    .HasMaxLength(150);

                entity.Property(e => e.ProdOrServId).HasColumnName("prodOrServId");
                entity.Property(e => e.NumDays).HasColumnName("numDays");

                entity.HasOne(d => d.Client)
                    .WithMany(p => p.Offers)
                    .HasForeignKey(x => x.ClientId)
                    .HasConstraintName("FK_Offers_Clients");

                entity.HasOne(d => d.ProdOrServ)
                    .WithMany(p => p.Offers)
                    .HasForeignKey(x => x.ProdOrServId)
                    .HasConstraintName("FK_Offers_ProductsOrServices");
            });

            modelBuilder.Entity<ProductData>(entity =>
            {
                entity.HasIndex(x => x.ClientId);

                entity.HasIndex(x => x.ProdOrServId);

                entity.HasIndex(x => x.ProductFieldId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ClientId).HasColumnName("clientID");

                //entity.Property(e => e.Date)
                //    .HasColumnName("date")
                //    .HasColumnType("date");

                entity.Property(e => e.ProdOrServId).HasColumnName("ProdOrServID");

                entity.Property(e => e.ProductFieldId).HasColumnName("productFieldID");

                //entity.Property(e => e.State).HasColumnName("state");

                //entity.Property(e => e.Value).HasColumnName("value");

                entity.HasOne(d => d.Client)
                    .WithMany(p => p.ProductData)
                    .HasForeignKey(x => x.ClientId)
                    .HasConstraintName("FK_ProductData_Clients");

                entity.HasOne(d => d.ProdOrServ)
                    .WithMany(p => p.ProductData)
                    .HasForeignKey(x => x.ProdOrServId)
                    .HasConstraintName("FK_ProductData_Products");

                entity.HasOne(d => d.ProductField)
                    .WithMany(p => p.ProductData)
                    .HasForeignKey(x => x.ProductFieldId)
                    .HasConstraintName("FK_ProductData_ProductFields");
            });

            modelBuilder.Entity<ProductFields>(entity =>
            {
                entity.HasIndex(x => x.FieldId);

                entity.HasIndex(x => x.ProdOrServId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.FieldId).HasColumnName("fieldID");

                entity.Property(e => e.ProdOrServId).HasColumnName("ProdOrServID");

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.ProductFields)
                    .HasForeignKey(x => x.FieldId)
                    .HasConstraintName("FK_ProductFields_Fields");

                entity.HasOne(d => d.ProdOrServ)
                    .WithMany(p => p.ProductFields)
                    .HasForeignKey(x => x.ProdOrServId)
                    .HasConstraintName("FK_ProductFields_Products");
            });

            modelBuilder.Entity<ProductsOrServices>(entity =>
            {
                entity.HasIndex(x => x.CategoryId);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedNever();

                entity.Property(e => e.CategoryId).HasColumnName("categoryID");

                //entity.Property(e => e.Code)
                //    .IsRequired()
                //    .HasMaxLength(50);

                entity.Property(e => e.Desc)
                    .IsRequired()
                    .HasColumnName("desc");

                entity.Property(e => e.Image)
                    .HasColumnName("image")
                    .HasMaxLength(150);

                entity.Property(e => e.ImgByte).HasColumnName("img_byte");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.State).HasColumnName("state");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.ProductsOrServices)
                    .HasForeignKey(x => x.CategoryId)
                    .HasConstraintName("FK_Products_Categories");
            });

            modelBuilder.Entity<RequestDetails>(entity =>
            {
                entity.HasIndex(x => x.ClientId);

                entity.HasIndex(x => x.ProdOrServId);

                entity.HasIndex(x => x.RequestId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ClientId).HasColumnName("clientID");

                entity.Property(e => e.Desc).HasColumnName("desc");

                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ProdOrServId).HasColumnName("prodOrServID");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

            

                entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.Client)
                    .WithMany(p => p.RequestDetails)
                    .HasForeignKey(x => x.ClientId)
                    .HasConstraintName("FK_RequestDetails_Clients");

                entity.HasOne(d => d.ProdOrServ)
                    .WithMany(p => p.RequestDetails)
                    .HasForeignKey(x => x.ProdOrServId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RequestDetails_Products");

                entity.HasOne(d => d.Request)
                    .WithMany(p => p.RequestDetails)
                    .HasForeignKey(x => x.RequestId)
                    .HasConstraintName("FK_RequestDetails_Requests");
            });

            modelBuilder.Entity<Requests>(entity =>
            {
                entity.HasIndex(x => x.UserId);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedNever();

                entity.Property(e => e.Date)
                    .HasColumnName("date")
                    .HasColumnType("date");

                entity.Property(e => e.Desc).HasColumnName("desc");

                entity.Property(e => e.State).HasMaxLength(50);

                entity.Property(e => e.UserId).HasColumnName("userID");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Requests)
                    .HasForeignKey(x => x.UserId)
                    .HasConstraintName("FK_Requests_Users");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(50);
            }); 
            modelBuilder.Entity<Role>().HasData(
                new { Id = 1, Name = "Admin"},
                new { Id = 2, Name = "Client"},
                new { Id = 3, Name = "User"}, 
                new { Id = 4, Name = "Supervisor"},
                new { Id = 5, Name = "ClientUser"}); 

            modelBuilder.Entity<AppUsers>(entity =>
            {
                entity.HasIndex(x => x.Id)
                    .HasName("IX_Users")
                    .IsUnique();

                entity.HasIndex(x => x.RoleId);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Address)
                    .HasColumnName("address")
                    .HasMaxLength(100);

                entity.Property(e => e.ConfirmPassword)
                    .HasColumnName("confirmPassword")
                    .HasMaxLength(50);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasColumnName("email")
                    .HasMaxLength(100);

                entity.Property(e => e.Image)
                    .HasColumnName("image")
                    .HasMaxLength(150);

                entity.Property(e => e.ImgByte)
                    .HasColumnName("img_byte")
                    .HasColumnType("image");

                entity.Property(e => e.Note).HasColumnName("note");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasColumnName("password")
                    .HasMaxLength(50);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasColumnName("phone")
                    .HasMaxLength(50);

                entity.Property(e => e.RoleId).HasColumnName("roleID");

                entity.Property(e => e.State).HasColumnName("state");

                entity.Property(e => e.SubscrDate)
                    .HasColumnName("subscr_date")
                    .HasColumnType("date");

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasColumnName("userName")
                    .HasMaxLength(50);

                entity.Property(e => e.RealName)
                    .HasColumnName("realName");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.Users)
                    .HasForeignKey(x => x.RoleId)
                    .HasConstraintName("FK_Users_Role");
            });

            modelBuilder.Entity<ClientPackageRequest>(entity=>
            {
                entity.Property(r=>r.PlanName).IsRequired().HasMaxLength(150);entity.Property(r=>r.PlanNameEn).IsRequired().HasMaxLength(150);
                entity.Property(r=>r.Currency).IsRequired().HasMaxLength(3);entity.Property(r=>r.OperationKey).IsRequired().HasMaxLength(80);entity.Property(r=>r.ReviewNote).HasMaxLength(1000);
                entity.Property(r=>r.PriceBeforeTax).HasColumnType("decimal(18,2)");entity.Property(r=>r.TaxRate).HasColumnType("decimal(5,2)");entity.Property(r=>r.TotalAmount).HasColumnType("decimal(18,2)");entity.Property(r=>r.RowVersion).IsRowVersion();
                entity.HasIndex(r=>r.OperationKey).IsUnique();entity.HasIndex(r=>r.ClientId).IsUnique().HasFilter("[Status] = 0");entity.HasIndex(r=>new{r.Status,r.CreatedOn});
                entity.HasOne(r=>r.Client).WithMany().HasForeignKey(r=>r.ClientId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r=>r.Plan).WithMany().HasForeignKey(r=>r.PlanId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r=>r.RequestedByUser).WithMany().HasForeignKey(r=>r.RequestedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r=>r.ReviewedByUser).WithMany().HasForeignKey(r=>r.ReviewedByUserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r=>r.ClientSubscription).WithMany().HasForeignKey(r=>r.ClientSubscriptionId).OnDelete(DeleteBehavior.Restrict);
                entity.HasCheckConstraint("CK_ClientPackageRequests_Values","[Status] IN (0,1,2) AND [BillingPeriodMonths] IN (1,3,12) AND [PriceBeforeTax]>=0 AND [TaxRate] BETWEEN 0 AND 100 AND [TotalAmount]>=0");
            });
            modelBuilder.Entity<AppUsers>().Property(u=>u.NormalizedPhone).HasMaxLength(16);
            modelBuilder.Entity<AppUsers>().Property(u=>u.PhoneLoginKey).HasMaxLength(32);
            modelBuilder.Entity<AppUsers>().HasIndex(u=>u.PhoneLoginKey).IsUnique().HasFilter("[PhoneLoginKey] IS NOT NULL");
            modelBuilder.Entity<AppUsers>().HasIndex(u=>new{u.NormalizedPhone,u.RoleId});
            modelBuilder.Entity<AppUsers>().Property(u=>u.AdminPermissions).HasMaxLength(4000);
            modelBuilder.Entity<AppUsers>().Property(u=>u.IsPrimaryAdmin).HasDefaultValue(false);
            modelBuilder.Entity<SiteContactSettings>(e=>{
                e.ToTable("SiteContactSettings");e.Property(s=>s.Id).ValueGeneratedNever();
                e.Property(s=>s.RowVersion).IsRowVersion().IsRequired();
                e.HasCheckConstraint("CK_SiteContactSettings_Singleton","[Id] = 1");
            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
