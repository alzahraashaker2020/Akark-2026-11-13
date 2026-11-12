using System.Globalization;
using System.Resources;

namespace AswaqnaDAL.Resources
{
    public static class Messages
    {
        private static readonly ResourceManager ResourceManager =
            new ResourceManager("AswaqnaDAL.Resources.Messages", typeof(Messages).Assembly);

        public static string SavedSuccessfully => ResourceManager.GetString(nameof(SavedSuccessfully), CultureInfo.CurrentUICulture);
        public static string SaveFailed => ResourceManager.GetString(nameof(SaveFailed), CultureInfo.CurrentUICulture);
        public static string DeactivatedSuccessfully => ResourceManager.GetString(nameof(DeactivatedSuccessfully), CultureInfo.CurrentUICulture);
        public static string ClientFreeCreated => ResourceManager.GetString(nameof(ClientFreeCreated), CultureInfo.CurrentUICulture);
        public static string ClientPaidPending => ResourceManager.GetString(nameof(ClientPaidPending), CultureInfo.CurrentUICulture);
        public static string ClientCreated => ResourceManager.GetString(nameof(ClientCreated), CultureInfo.CurrentUICulture);
        public static string DocumentSubmitted => ResourceManager.GetString(nameof(DocumentSubmitted), CultureInfo.CurrentUICulture);
        public static string DocumentReviewed => ResourceManager.GetString(nameof(DocumentReviewed), CultureInfo.CurrentUICulture);
        public static string TeamPasswordChanged => ResourceManager.GetString(nameof(TeamPasswordChanged), CultureInfo.CurrentUICulture);
        public static string PackageAssigned => ResourceManager.GetString(nameof(PackageAssigned), CultureInfo.CurrentUICulture);
        public static string CreditAdjusted => ResourceManager.GetString(nameof(CreditAdjusted), CultureInfo.CurrentUICulture);
        public static string ListingSaved => ResourceManager.GetString(nameof(ListingSaved), CultureInfo.CurrentUICulture);
        public static string ListingPaused => ResourceManager.GetString(nameof(ListingPaused), CultureInfo.CurrentUICulture);
        public static string ListingRenewed => ResourceManager.GetString(nameof(ListingRenewed), CultureInfo.CurrentUICulture);
        public static string PromotionCreated => ResourceManager.GetString(nameof(PromotionCreated), CultureInfo.CurrentUICulture);
        public static string PromotionStopped => ResourceManager.GetString(nameof(PromotionStopped), CultureInfo.CurrentUICulture);
        public static string InterestCreated => ResourceManager.GetString(nameof(InterestCreated), CultureInfo.CurrentUICulture);
        public static string InterestSent => ResourceManager.GetString(nameof(InterestSent), CultureInfo.CurrentUICulture);
        public static string InterestUpdated => ResourceManager.GetString(nameof(InterestUpdated), CultureInfo.CurrentUICulture);
        public static string GuestLinked => ResourceManager.GetString(nameof(GuestLinked), CultureInfo.CurrentUICulture);
        public static string GuestExisting => ResourceManager.GetString(nameof(GuestExisting), CultureInfo.CurrentUICulture);
        public static string PortalUserCreated => ResourceManager.GetString(nameof(PortalUserCreated), CultureInfo.CurrentUICulture);
        public static string AccountDeleteFailed => ResourceManager.GetString(nameof(AccountDeleteFailed), CultureInfo.CurrentUICulture);
        public static string AccountDeleted => ResourceManager.GetString(nameof(AccountDeleted), CultureInfo.CurrentUICulture);
        public static string SecurityLegacyUnavailable => ResourceManager.GetString(nameof(SecurityLegacyUnavailable), CultureInfo.CurrentUICulture);
        public static string SecurityPasswordChanged => ResourceManager.GetString(nameof(SecurityPasswordChanged), CultureInfo.CurrentUICulture);
        public static string SecurityProfileSaved => ResourceManager.GetString(nameof(SecurityProfileSaved), CultureInfo.CurrentUICulture);
    }
}