using DataAccess.Logic;//logic
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
   public interface IService
    {
        UserAnalyticsMasterLogic UserAnalyticsMaster { get; }
        CareerMasterLogic CareerMaster { get; }
        MapGroupMasterLogic MapGroupMaster { get; }
        HospitalityLogic HospitalityMaster { get; }
        HospitalityDetailLogic HospitalityDetailMaster { get; }
        PackagePriceLogic PackagePrice { get; }
        PackageLimitLogic PackageLimit { get; }
        HomeOfferMasterLogic HomeOfferMasters { get; }
        MarqueeLogic Marquee { get; }
        CarrierInquiriesLogic CareerInquiry { get; }
        SocialIconmanageLogic SocialIconmanage { get; }
        RestaurantLogic Restaurant { get; }
        PackageLogic Package { get; }
        RestaurantGalleryLogic RestaurantGallery { get; }
        DishTypeLogic Dishtype { get; }
        DishGroupMasterLogic DishGroupMaster { get; }
        TempFoodOrderMasterLogic TempFoodOrderMaster { get; }
        RestaurantReaviewLogic RestaurantReview { get; }
        DepartmentMasterLogic DepartmentMaster { get; }
        AdminLoginLogic AdminLogin { get; }
        ArticleLogic Article { get; }
        BannerLogic Banner { get; }
        MenuMasterLogic MenuMasters { get; }
        RidesMasterLogic RidesMasters { get; }
        GalleryCategoryLogic GalleryCategory { get; }
        PackageLogic Packages { get; }
        DownloadLogic Download { get; }
        FAQLogic FAQ { get; }
        NewsLogic News { get; }
        PackageBookingDetailLogic PackageBookingDetail { get; }
        RolesResposibilityLogic RolesResposibility { get; }
        EventMasterLogic EventMaster { get; }
        EventwisescheduleMasterLogic EventwisescheduleMaster { get; }
        PackageBookingMasterLogic PackageBookingMaster { get; }
        EventTypeLogic EventType { get; }
        GalleryLogic Gallery { get; }
        VideoGalleryLogic VideoGallery { get; }
        UserLogic UserMasters { get; }
        GroupBookingPackageLogic GroupBookingPackage { get; }
        OfferBookingPackageLogic OfferBookingPackage { get; }
        AttractionGalleryCategoryLogic AttractionGalleryCategory { get; }
        AttractionGalleryLogic AttractionGallery { get; }
        ContactInquiriesLogic ContactDetailsInquiry { get; }
        RideAllocationToEmpLogic RideAllocationToEmp { get; }
        RestaurantWiseMenuLogic RestaurantWiseMenu { get; }
        CMSMasterLogic CMSMaster { get; }
        TestimonialLogic Testimonials { get; }
        RideGalleryLogic RideGallery { get; }
        MapPointerMasterLogic MapPointerMaster { get; }

        GMapAPIMasterLogic GMapAPIMaster { get; }
        HomeGalleryLogic HomeGallery { get; }
        HomeVideoBlockLogic HomeVideoBlock { get; }

        EntertainmentMasterLogic EntertainmentMaster { get; }
        EntertainmentGalleryMasterLogic EntertainmentGalleryMaster { get; }
        TransportMasterLogic TransportMaster { get; }
        HotelMasterLogic HotelMaster { get; }
        HotelGalleryMasterLogic HotelGalleryMaster { get; }
        NotificationsMasterLogic NotificationsMaster { get; }
        RidesWaitTimeMasterLogic RidesWaitTimeMaster { get; }


    }
}
