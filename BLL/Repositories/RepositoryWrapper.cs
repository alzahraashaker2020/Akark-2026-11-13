using APIServices.IRepositories;
using AswaqnaDAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIServices.Repositories
{
    public class RepositoryWrapper : IRepositoryWrapper
    {
        private AswaknaContext _context;
        private IAppUserRepository appusers;
        private IAreaaRepository areaa;
        private ICategoresRepository category;
        private ICityRepository city;
        private IClientRepository client;
        private ICountryRepository country;
        private IFeatureRepository feature;
        private IFeatureClientsRepository featerclient;
        private IClientFeaturesSubscription clientFeaturesSubscription;
        private IFeaterSubscriptionRepository featersubscription;
        private IFieldesRepository fieldes;
        private IGovernorateRepository governorate;
        private IImageOrderRepository imageorder;
        private IIndustriesRepository industies;
        private IIndustryCategoriesRepository industiescategory;
        private IMaintenanceRepository maintenance;
        private IOffersRepository offer;
        private IOrdersRepository order;
        private IPrivialgeRepository privialge;
        private IProductDataRepository productdata;
        private IProductFieldsRepository productfields;
        private IProductsOrServicesRepository productsorservices;
        private IRatingRepository rating;
        private IrequestDetailsRepository requestdatails;
        private IRequestsRepository requests;
        private IRoleRepository role;
        private IRolePrivilageRepository roleprivilage;
        private ISubscriptionRepository subscrption;
        private ISubscriptiontypeRepository subscriptiontype;
        private ITypeOfOrderRepository typeoforder;
        private IFaildsOrderRepostory faildsOrder;
        public IAppUserRepository _appusers
        {
            get
            {
                if (appusers == null)
                {
                    appusers = new AppUserRepository(_context);
                }
                return appusers;
            }
        }

        public IAreaaRepository _areaa
        {
            get
            {
                if (areaa==null)
                {
                    areaa = new AreaaRepository(_context);
                }
                return areaa;
            } 
        }

        public ICategoresRepository _category { 
            get
            {
                if (category == null)
                {
                    category = new CategoryRepository(_context);
                }
                return category;
            } 
        }

        public ICityRepository _city 
        { 
            get
            {
                if (city == null)
                {
                    city = new CityRepository(_context);
                }
                return city;
            } 
        }

        public IClientRepository _client
        {
            get
            {
                if (client == null )
                {
                    client = new ClientRepository(_context);

                }
                return client;
            }
        }
        public ICountryRepository _country
        {
            get
            {
                if (country == null)
                {
                    country = new CountryRepository(_context);
                }
                return country;
            }
        }

        public IFeatureRepository _feature
        {
            get
            {
                if (feature == null)
                {
                    feature = new FeatureRepository(_context);
                }
                return feature;
            }
        }

        public IFeatureClientsRepository _featerclient
        {
            get
            {
                if (featerclient == null)
                {
                    featerclient = new FeatureClientsRepository(_context);
                }
                return featerclient;
            }
        }

        public IFeaterSubscriptionRepository _featersubscription
        {
            get
            {
                if (featersubscription == null)
                {
                    featersubscription = new FeaterSubscriptionRepository(_context);
                }
                return featersubscription;
            }
        }

        public IFieldesRepository _fieldes
        {
            get
            {
                if (fieldes == null)
                {
                    fieldes = new FieldesRepository(_context);
                }
                return fieldes;
            }
        }

        public IGovernorateRepository _governorate
        {
            get
            {
                if (governorate == null)
                {
                    governorate = new GovernorateRepository(_context);
                }
                return governorate;
            }
        }

        public IImageOrderRepository _imageorder
        {
            get
            {
                if (imageorder == null)
                {
                    imageorder = new ImageOrderRepository(_context);
                }
                return imageorder;
            }
        }

        public IIndustriesRepository _industies
        {
            get
            {
                if (industies == null)
                {
                    industies = new IndustriesRepository(_context);
                }
                return industies;
            }
        }

        public IIndustryCategoriesRepository _industiescategory
        {
            get
            {
                if (industiescategory == null)
                {
                    industiescategory = new IndustryCategoriesRepository(_context);
                }
                return industiescategory;
            }
        }

        public IMaintenanceRepository _maintenance
        {
            get
            {
                if (maintenance == null)
                {
                    maintenance = new MaintenanceRepository(_context);
                }
                return maintenance;
            }
        }

        public IOffersRepository _offer
        {
            get
            {
                if (offer==null)
                {
                    offer = new OffersRepository(_context);
                }
                return offer;
            }
        }

        public IOrdersRepository _order
        {
            get
            {
                if (order == null)
                {
                    order = new OrdersRepository(_context);
                }
                return order;
            }
        }

        public IPrivialgeRepository _privialge
        {
            get
            {
                if (privialge == null)
                {
                    privialge = new PrivialgeRepository(_context);
                }
                return privialge;
            }
        }

        public IProductDataRepository _productdata
        {
            get
            {
                if (productdata == null)
                {
                    productdata = new ProductDataRepository(_context);

                }
                return productdata;

            }
        }

        public IProductFieldsRepository _productfields
        {
            get
            {
                if (productfields == null)
                {
                    productfields = new ProductFieldsRepository(_context);
                }
                return productfields;
            }
        }

        public IProductsOrServicesRepository _productsorservices
        {
            get
            {
                if (productsorservices == null)
                {
                    productsorservices = new ProductsOrServicesRepository(_context);
                }
                return productsorservices;
            }
        }

        public IRatingRepository _rating
        {
            get
            {
                if (rating == null)
                {
                    rating = new RatingRepository(_context);
                }
                return rating;
            }
        }

        public IrequestDetailsRepository _requestdatails
        {
            get
            {
                if (requestdatails == null)
                {
                    requestdatails = new RequestDetailsRepository(_context);
                }
                return requestdatails;
            }
        }

        public IRequestsRepository _requests
        {
            get
            {
                if (requests == null)
                {
                    requests = new RequestsRepository(_context);
                }
                return requests;
            }
        }

        public IRoleRepository _role
        {
            get
            {
                if (role == null)
                {
                    role = new RoleRepository(_context);
                }
                return role;
            }
        }

        public IRolePrivilageRepository _roleprivilage
        {
            get
            {
                if (roleprivilage == null)
                {
                    roleprivilage = new RolePrivilageRepository(_context);
                }
                return roleprivilage;
            }
        }

        public ISubscriptionRepository _subscrption
        {
            get
            {
                if (subscrption == null)
                {
                    subscrption = new SubscriptionRepository(_context);
                }
                return subscrption;
            }
        }

        public ISubscriptiontypeRepository _subscriptiontype
        {
            get
            {
                if (subscriptiontype == null)
                {
                    subscriptiontype = new SubscriptiontypeRepository(_context);
                }
                return subscriptiontype;
            }
        }

        public ITypeOfOrderRepository _typeoforder
        {
            get
            {
                if (typeoforder == null)
                {
                    typeoforder = new TypeOfOrderRepository(_context);
                }
                return typeoforder;
            }
        }

        public IFaildsOrderRepostory _faildsOrder
        {
            get
            {
                if (faildsOrder == null)
                {
                    faildsOrder = new FaildsOrderRepostory(_context);

                }
                return faildsOrder;
            }
        }

        public IClientFeaturesSubscription _clientFeaturesSubscription
        { 
        
        get
            {
                if (clientFeaturesSubscription == null)
                {
                    clientFeaturesSubscription = new ClientFeaturesSubscriptionRepo(_context);

                }
                return clientFeaturesSubscription;
            }


        }

        public RepositoryWrapper(AswaknaContext context)
        {
            this._context = context;
        }
        public void Save()
        {
            _context.SaveChanges();
        }


        public void saveAsync()
        {
            _context.SaveChangesAsync();
        }
    }
}
