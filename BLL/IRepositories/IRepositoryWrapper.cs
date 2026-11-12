using System;
using System.Collections.Generic;
using System.Text;

namespace APIServices.IRepositories
{
    public interface IRepositoryWrapper
    {
        IAppUserRepository _appusers { get; }
        IAreaaRepository _areaa { get; }
        ICategoresRepository _category { get; }
        ICityRepository _city { get; }
        IClientRepository _client { get; }
        IClientFeaturesSubscription _clientFeaturesSubscription { get; }
        ICountryRepository _country { get; }
        IFeatureRepository _feature { get; }
        IFeatureClientsRepository _featerclient { get; }
        IFeaterSubscriptionRepository _featersubscription { get; }
        IFieldesRepository _fieldes { get; }


        IGovernorateRepository _governorate { get; }
        IImageOrderRepository _imageorder { get; }
        IIndustriesRepository _industies { get; }
        IIndustryCategoriesRepository _industiescategory { get; }
        IMaintenanceRepository _maintenance { get; }

        IOffersRepository _offer { get; }
        IOrdersRepository _order { get; }
        IPrivialgeRepository _privialge { get; }
        IProductDataRepository _productdata { get; }
        IProductFieldsRepository _productfields { get; }
        IProductsOrServicesRepository _productsorservices { get; }
        IRatingRepository _rating { get; }
        IrequestDetailsRepository _requestdatails { get; }
        IRequestsRepository _requests { get; }
        IRoleRepository _role { get; }
        IRolePrivilageRepository _roleprivilage { get; }
        ISubscriptionRepository _subscrption { get; }
        ISubscriptiontypeRepository _subscriptiontype { get; }
        ITypeOfOrderRepository _typeoforder { get; }
        IFaildsOrderRepostory _faildsOrder { get; }


        void Save();
        void saveAsync();
    }
}
