using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Logic;
using DataAccess;
using DataAccess.Entities;

namespace DataAccess
{
    public class Service : IService
    {
        UserAnalyticsMasterLogic _UserAnalyticsMaster;
        public UserAnalyticsMasterLogic UserAnalyticsMaster
        {
            get
            {
                if (_UserAnalyticsMaster == null)
                {
                    _UserAnalyticsMaster = new UserAnalyticsMasterLogic(new AppDbContext());
                }
                return _UserAnalyticsMaster;
            }
        }



        CareerMasterLogic _CareerMaster;
        public CareerMasterLogic CareerMaster
        {
            get
            {
                if (_CareerMaster == null)
                {
                    _CareerMaster = new CareerMasterLogic(new AppDbContext());
                }
                return _CareerMaster;
            }
        }


        MapGroupMasterLogic _MapGroupMaster;
        public MapGroupMasterLogic MapGroupMaster
        {
            get
            {
                if (_MapGroupMaster == null)
                {
                    _MapGroupMaster = new MapGroupMasterLogic(new AppDbContext());
                }
                return _MapGroupMaster;
            }
        }


        HospitalityLogic _HospitalityMaster;
        public HospitalityLogic HospitalityMaster
        {
            get
            {
                if (_HospitalityMaster == null)
                {
                    _HospitalityMaster = new HospitalityLogic(new AppDbContext());
                }
                return _HospitalityMaster;
            }
        }
        HospitalityDetailLogic _HospitalityDetailMaster;
        public HospitalityDetailLogic HospitalityDetailMaster
        {
            get
            {
                if (_HospitalityDetailMaster == null)
                {
                    _HospitalityDetailMaster = new HospitalityDetailLogic(new AppDbContext());
                }
                return _HospitalityDetailMaster;
            }
        }
        PackageLimitLogic _PackageLimit;
        public PackageLimitLogic PackageLimit
        {
            get
            {
                if (_PackageLimit == null)
                {
                    _PackageLimit = new PackageLimitLogic(new AppDbContext());
                }
                return _PackageLimit;
            }
        }


        PackagePriceLogic _PackagePrice;
        public PackagePriceLogic PackagePrice
        {
            get
            {
                if (_PackagePrice == null)
                {
                    _PackagePrice = new PackagePriceLogic(new AppDbContext());
                }
                return _PackagePrice;
            }
        }


        CarrierInquiriesLogic _CareerInquiry;
        public CarrierInquiriesLogic CareerInquiry
        {
            get
            {
                if (_CareerInquiry == null)
                {
                    _CareerInquiry = new CarrierInquiriesLogic(new AppDbContext());
                }
                return _CareerInquiry;
            }
        }

        HomeOfferMasterLogic _HomeOfferMasters;
        public HomeOfferMasterLogic HomeOfferMasters
        {
            get
            {
                if (_HomeOfferMasters == null)
                {
                    _HomeOfferMasters = new HomeOfferMasterLogic(new AppDbContext());
                }
                return _HomeOfferMasters;
            }
        }
        MarqueeLogic _Marquee;
        public MarqueeLogic Marquee
        {
            get
            {
                if (_Marquee == null)
                {
                    _Marquee = new MarqueeLogic(new AppDbContext());
                }
                return _Marquee;
            }
        }

        CMSMasterLogic _CMSMaster;
        public CMSMasterLogic CMSMaster
        {
            get
            {
                if (_CMSMaster == null)
                {
                    _CMSMaster = new CMSMasterLogic(new AppDbContext());
                }
                return _CMSMaster;
            }
        }


        GroupBookingPackageLogic _GroupBookingPackage;
        public GroupBookingPackageLogic GroupBookingPackage
        {
            get
            {
                if (_GroupBookingPackage == null)
                {
                    _GroupBookingPackage = new GroupBookingPackageLogic(new AppDbContext());
                }
                return _GroupBookingPackage;
            }

        }
        RestaurantWiseMenuLogic _RestaurantWiseMenu;
        public RestaurantWiseMenuLogic RestaurantWiseMenu
        {
            get
            {
                if (_RestaurantWiseMenu == null)
                {
                    _RestaurantWiseMenu = new RestaurantWiseMenuLogic(new AppDbContext());
                }
                return _RestaurantWiseMenu;
            }

        }
        SocialIconmanageLogic _SocialIconmanage;
        public SocialIconmanageLogic SocialIconmanage
        {
            get
            {
                if (_SocialIconmanage == null)
                {
                    _SocialIconmanage = new SocialIconmanageLogic(new AppDbContext());
                }
                return _SocialIconmanage;
            }
        }

        OfferBookingPackageLogic _OfferBookingPackage;
        public OfferBookingPackageLogic OfferBookingPackage
        {
            get
            {
                if (_OfferBookingPackage == null)
                {
                    _OfferBookingPackage = new OfferBookingPackageLogic(new AppDbContext());
                }
                return _OfferBookingPackage;
            }

        }

        AttractionGalleryCategoryLogic _AttractionGalleryCategory;
        public AttractionGalleryCategoryLogic AttractionGalleryCategory
        {
            get
            {
                if (_AttractionGalleryCategory == null)
                {
                    _AttractionGalleryCategory = new AttractionGalleryCategoryLogic(new AppDbContext());
                }
                return _AttractionGalleryCategory;
            }
        }

        AttractionGalleryLogic _AttractionGallery;
        public AttractionGalleryLogic AttractionGallery
        {
            get
            {
                if (_AttractionGallery == null)
                {
                    _AttractionGallery = new AttractionGalleryLogic(new AppDbContext());
                }
                return _AttractionGallery;
            }
        }
        ContactInquiriesLogic _ContactDetailsInquiry;
        public ContactInquiriesLogic ContactDetailsInquiry
        {
            get
            {
                if (_ContactDetailsInquiry == null)
                {
                    _ContactDetailsInquiry = new ContactInquiriesLogic(new AppDbContext());
                }
                return _ContactDetailsInquiry;
            }
        }

        RideAllocationToEmpLogic _rideAllocationToEmp;
        public RideAllocationToEmpLogic RideAllocationToEmp
        {
            get
            {
                if (_rideAllocationToEmp == null)
                {
                    _rideAllocationToEmp = new RideAllocationToEmpLogic(new AppDbContext());
                }
                return _rideAllocationToEmp;
            }
        }

       

      
        ArticleLogic _Article;
        public ArticleLogic Article
        {
            get
            {
                if (_Article == null)
                {
                    _Article = new ArticleLogic(new AppDbContext());
                }
                return _Article;
            }
        }
        EventwisescheduleMasterLogic _EventwisescheduleMaster;
        public EventwisescheduleMasterLogic EventwisescheduleMaster
        {
            get
            {
                if (_EventwisescheduleMaster == null)
                {
                    _EventwisescheduleMaster  = new EventwisescheduleMasterLogic(new AppDbContext());
                }
                return _EventwisescheduleMaster;
            }
        }
        EventTypeLogic _EventType;
        public EventTypeLogic EventType
        {
            get
            {
                if (_EventType == null)
                {
                    _EventType = new EventTypeLogic(new AppDbContext());
                }
                return _EventType;
            }
        }
        EventMasterLogic _EventMaster;
        public EventMasterLogic EventMaster
        {
            get
            {
                if (_EventMaster == null)
                {
                    _EventMaster = new EventMasterLogic(new AppDbContext());
                }
                return _EventMaster;
            }
        }
        BannerLogic _Banner;
        public BannerLogic Banner
        {
            get
            {
                if (_Banner == null)
                {
                    _Banner = new BannerLogic(new AppDbContext());
                }
                return _Banner;
            }
        }
        PackageLogic _PackageMaster;
        public PackageLogic Packages
        {
            get
            {
                if (_PackageMaster == null)
                {
                    _PackageMaster = new PackageLogic(new AppDbContext());
                }
                return _PackageMaster;
            }
        }
        RolesResposibilityLogic _RolesResposibility;
        public RolesResposibilityLogic RolesResposibility
        {
            get
            {
                if (_PackageMaster == null)
                {
                    _RolesResposibility = new RolesResposibilityLogic(new AppDbContext());
                }
                return _RolesResposibility;
            }
        }
        RestaurantLogic _Restaurant;
         public RestaurantLogic Restaurant
        {
             get
             {
                 if (_Restaurant == null)
                 {
                    _Restaurant = new RestaurantLogic(new AppDbContext());
                 }
                 return _Restaurant;
             }
         }
        MenuMasterLogic _MenuMasters;
         public MenuMasterLogic MenuMasters
        {
             get
             {
                 if (_MenuMasters == null)
                 {
                    _MenuMasters = new MenuMasterLogic(new AppDbContext());
                 }
                 return _MenuMasters;
             }
         }
        PackageLogic _Package;
         public PackageLogic Package
        {
             get
             {
                 if (_Package == null)
                 {
                    _Package = new PackageLogic(new AppDbContext());
                 }
                 return _Package;
             }
         }
        GalleryCategoryLogic _GalleryCategory;
        public GalleryCategoryLogic GalleryCategory
        {
            get
            {
                if (_GalleryCategory == null)
                {
                    _GalleryCategory = new GalleryCategoryLogic(new AppDbContext());
                }
                return _GalleryCategory;
            }
        }
        AdminLoginLogic _AdminLogin;
         public AdminLoginLogic AdminLogin
        {
             get
             {
                 if (_AdminLogin == null)
                 {
                    _AdminLogin = new AdminLoginLogic(new AppDbContext());
                 }
                 return _AdminLogin;
             }
         }
        RidesMasterLogic _RidesMasters;
         public RidesMasterLogic RidesMasters
        {
             get
             {
                 if (_RidesMasters == null)
                 {
                    _RidesMasters = new RidesMasterLogic(new AppDbContext());
                 }
                 return _RidesMasters;
             }
         }
        RestaurantGalleryLogic _RestaurantGallery;
         public RestaurantGalleryLogic RestaurantGallery
        {
             get
             {
                 if (_RestaurantGallery == null)
                 {
                    _RestaurantGallery = new RestaurantGalleryLogic(new AppDbContext());
                 }
                 return _RestaurantGallery;
             }
         }
        DishTypeLogic _Dishtype;
         public DishTypeLogic Dishtype
        {
             get
             {
                 if (_Dishtype == null)
                 {
                    _Dishtype = new DishTypeLogic(new AppDbContext());
                 }
                 return _Dishtype;
             }
         }
        DishGroupMasterLogic _DishGroupMaster;
         public DishGroupMasterLogic DishGroupMaster
        {
             get
             {
                 if (_DishGroupMaster == null)
                 {
                    _DishGroupMaster = new DishGroupMasterLogic(new AppDbContext());
                 }
                 return _DishGroupMaster;
             }
         }
        GalleryLogic _Gallery;
        public GalleryLogic Gallery
        {
            get
            {
                if (_Gallery == null)
                {
                    _Gallery = new GalleryLogic(new AppDbContext());
                }
                return _Gallery;
            }
        }
        VideoGalleryLogic _VideoGallery;
        public VideoGalleryLogic VideoGallery
        {
            get
            {
                if (_VideoGallery == null)
                {
                    _VideoGallery = new VideoGalleryLogic(new AppDbContext());
                }
                return _VideoGallery;
            }
        }
        UserLogic _UserMasters;
        public UserLogic UserMasters
        {
            get
            {
                if (_UserMasters == null)
                {
                    _UserMasters = new UserLogic(new AppDbContext());
                }
                return _UserMasters;
            }
        }
        RestaurantReaviewLogic _RestaurantReview;
         public RestaurantReaviewLogic RestaurantReview
        {
             get
             {
                 if (_RestaurantReview == null)
                 {
                    _RestaurantReview = new RestaurantReaviewLogic(new AppDbContext());
                 }
                 return _RestaurantReview;
             }
         }
        TempFoodOrderMasterLogic _TempFoodOrderMaster;
         public TempFoodOrderMasterLogic TempFoodOrderMaster
        {
             get
             {
                 if (_TempFoodOrderMaster == null)
                 {
                    _TempFoodOrderMaster = new TempFoodOrderMasterLogic(new AppDbContext());
                 }
                 return _TempFoodOrderMaster;
             }
         }
        DepartmentMasterLogic _DepartmentMaster;
         public DepartmentMasterLogic DepartmentMaster
        {
             get
             {
                 if (_DepartmentMaster == null)
                 {
                    _DepartmentMaster = new DepartmentMasterLogic(new AppDbContext());
                 }
                 return _DepartmentMaster;
             }
         }
        DownloadLogic _Download;
        public DownloadLogic Download
        {
            get
            {
                if (_Download == null)
                {
                    _Download = new DownloadLogic(new AppDbContext());
                }
                return _Download;
            }
        }
       

        FAQLogic _FAQ;
        public FAQLogic FAQ
        {
            get
            {
                if (_FAQ == null)
                {
                    _FAQ = new FAQLogic(new AppDbContext());
                }
                return _FAQ;
            }
        }

        NewsLogic _News;
        public NewsLogic News
        {
            get
            {
                if (_News == null)
                {
                    _News = new NewsLogic(new AppDbContext());
                }
                return _News;
            }
        }

        PackageBookingMasterLogic _PackageBookingMaster;
        public PackageBookingMasterLogic PackageBookingMaster
        {
            get
            {
                if (_PackageBookingMaster == null)
                {
                    _PackageBookingMaster = new PackageBookingMasterLogic(new AppDbContext());
                }
                return _PackageBookingMaster;
            }
        }

        PackageBookingDetailLogic _PackageBookingDetail;
        public PackageBookingDetailLogic PackageBookingDetail
        {
            get
            {
                if (_PackageBookingDetail == null)
                {
                    _PackageBookingDetail = new PackageBookingDetailLogic(new AppDbContext());
                }
                return _PackageBookingDetail;
            }
        }


        TestimonialLogic _Testimonial;
        public TestimonialLogic Testimonials
        {
            get
            {
                if (_Testimonial == null)
                {
                    _Testimonial = new TestimonialLogic(new AppDbContext());
                }
                return _Testimonial;
            }
        }


        RideGalleryLogic _RideGallery;
        public RideGalleryLogic RideGallery
        {
            get
            {
                if (_RideGallery == null)
                {
                    _RideGallery = new RideGalleryLogic(new AppDbContext());
                }
                return _RideGallery;
            }
        }

        MapPointerMasterLogic _MapPointerMaster;
        public MapPointerMasterLogic MapPointerMaster
        {
            get
            {
                if (_MapPointerMaster == null)
                {
                    _MapPointerMaster = new MapPointerMasterLogic(new AppDbContext());
                }
                return _MapPointerMaster;
            }
        }



        GMapAPIMasterLogic _GMapAPIMaster;
        public GMapAPIMasterLogic GMapAPIMaster
        {
            get
            {
                if (_GMapAPIMaster == null)
                {
                    _GMapAPIMaster = new GMapAPIMasterLogic(new AppDbContext());
                }
                return _GMapAPIMaster;
            }
        }


        HomeGalleryLogic _HomeGallery;
        public HomeGalleryLogic HomeGallery
        {
            get
            {
                if (_HomeGallery == null)
                {
                    _HomeGallery = new HomeGalleryLogic(new AppDbContext());
                }
                return _HomeGallery;
            }
        }

        HomeVideoBlockLogic _HomeVideoBlock;
        public HomeVideoBlockLogic HomeVideoBlock
        {
            get
            {
                if (_HomeVideoBlock == null)
                {
                    _HomeVideoBlock = new HomeVideoBlockLogic(new AppDbContext());
                }
                return _HomeVideoBlock;
            }
        }

        EntertainmentMasterLogic _EntertainmentMaster;
        public EntertainmentMasterLogic EntertainmentMaster
        {
            get
            {
                if (_EntertainmentMaster == null)
                {
                    _EntertainmentMaster = new EntertainmentMasterLogic(new AppDbContext());
                }
                return _EntertainmentMaster;
            }
        }

        EntertainmentGalleryMasterLogic _EntertainmentGalleryMaster;
        public EntertainmentGalleryMasterLogic EntertainmentGalleryMaster
        {
            get
            {
                if (_EntertainmentGalleryMaster == null)
                {
                    _EntertainmentGalleryMaster = new EntertainmentGalleryMasterLogic(new AppDbContext());
                }
                return _EntertainmentGalleryMaster;
            }
        }
        TransportMasterLogic _TransportMaster;
        public TransportMasterLogic TransportMaster
        {
            get
            {
                if (_TransportMaster == null)
                {
                    _TransportMaster = new TransportMasterLogic(new AppDbContext());
                }
                return _TransportMaster;
            }
        }
        HotelMasterLogic _HotelMaster;
        public HotelMasterLogic HotelMaster
        {
            get
            {
                if (_HotelMaster == null)
                {
                    _HotelMaster = new HotelMasterLogic(new AppDbContext());
                }
                return _HotelMaster;
            }
        }

        HotelGalleryMasterLogic _HotelGalleryMaster;
        public HotelGalleryMasterLogic HotelGalleryMaster
        {
            get
            {
                if (_HotelGalleryMaster == null)
                {
                    _HotelGalleryMaster = new HotelGalleryMasterLogic(new AppDbContext());
                }
                return _HotelGalleryMaster;
            }
        }
        NotificationsMasterLogic _NotificationsMaster;
        public NotificationsMasterLogic NotificationsMaster
        {
            get
            {
                if (_NotificationsMaster == null)
                {
                    _NotificationsMaster = new NotificationsMasterLogic(new AppDbContext());
                }
                return _NotificationsMaster;
            }
        }
        RidesWaitTimeMasterLogic _RidesWaitTimeMaster;
        public RidesWaitTimeMasterLogic RidesWaitTimeMaster
        {
            get
            {
                if (_RidesWaitTimeMaster == null)
                {
                    _RidesWaitTimeMaster = new RidesWaitTimeMasterLogic(new AppDbContext());
                }
                return _RidesWaitTimeMaster;
            }
        }
    }
}
