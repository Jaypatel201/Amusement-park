namespace DataAccess.Entities
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
            : base("name=AppDbContext")
        {
        }

        public virtual DbSet<AdminLogin> AdminLogins { get; set; }
        public virtual DbSet<Article> Articles { get; set; }
        public virtual DbSet<AttractionGallery> AttractionGalleries { get; set; }
        public virtual DbSet<AttractionGalleryCategory> AttractionGalleryCategories { get; set; }
        public virtual DbSet<Banner> Banners { get; set; }
        public virtual DbSet<Career> Careers { get; set; }
        public virtual DbSet<CareerInquiry> CareerInquiries { get; set; }
        public virtual DbSet<CareerMaster> CareerMasters { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<CMSMaster> CMSMasters { get; set; }
        public virtual DbSet<ContactDetailsInquiry> ContactDetailsInquiries { get; set; }
        public virtual DbSet<DepartmentMaster> DepartmentMasters { get; set; }
        public virtual DbSet<DishGroupMaster> DishGroupMasters { get; set; }
        public virtual DbSet<Dishtype> Dishtypes { get; set; }
        public virtual DbSet<Download> Downloads { get; set; }
        public virtual DbSet<EntertainmentGalleryMaster> EntertainmentGalleryMasters { get; set; }
        public virtual DbSet<EntertainmentMaster> EntertainmentMasters { get; set; }
        public virtual DbSet<EventMaster> EventMasters { get; set; }
        public virtual DbSet<EventTypeMaster> EventTypeMasters { get; set; }
        public virtual DbSet<EventwisescheduleMaster> EventwisescheduleMasters { get; set; }
        public virtual DbSet<FAQ> FAQs { get; set; }
        public virtual DbSet<FoodOrderLineMaster> FoodOrderLineMasters { get; set; }
        public virtual DbSet<FoodOrderMaster> FoodOrderMasters { get; set; }
        public virtual DbSet<Gallery> Galleries { get; set; }
        public virtual DbSet<GalleryCategory> GalleryCategories { get; set; }
        public virtual DbSet<GMapAPIMaster> GMapAPIMasters { get; set; }
        public virtual DbSet<GroupBookingDetail> GroupBookingDetails { get; set; }
        public virtual DbSet<GroupBookingPackage> GroupBookingPackages { get; set; }
        public virtual DbSet<HomeGallery> HomeGalleries { get; set; }
        public virtual DbSet<HomeOfferMaster> HomeOfferMasters { get; set; }
        public virtual DbSet<HomeVideoBlock> HomeVideoBlocks { get; set; }
        public virtual DbSet<HospitalityDetailMaster> HospitalityDetailMasters { get; set; }
        public virtual DbSet<HospitalityMaster> HospitalityMasters { get; set; }
        public virtual DbSet<HotelGalleryMaster> HotelGalleryMasters { get; set; }
        public virtual DbSet<HotelMaster> HotelMasters { get; set; }
        public virtual DbSet<MapGroupMaster> MapGroupMasters { get; set; }
        public virtual DbSet<MapPointerMaster> MapPointerMasters { get; set; }
        public virtual DbSet<Marquee> Marquees { get; set; }
        public virtual DbSet<MenuMaster> MenuMasters { get; set; }
        public virtual DbSet<News> News { get; set; }
        public virtual DbSet<NotificationsMaster> NotificationsMasters { get; set; }
        public virtual DbSet<OfferBookingDetail> OfferBookingDetails { get; set; }
        public virtual DbSet<OfferBookingPackage> OfferBookingPackages { get; set; }
        public virtual DbSet<Package> Packages { get; set; }
        public virtual DbSet<PackageBookingDetail> PackageBookingDetails { get; set; }
        public virtual DbSet<PackageBookingMaster> PackageBookingMasters { get; set; }
        public virtual DbSet<PackageLimitMaster> PackageLimitMasters { get; set; }
        public virtual DbSet<PackagePriceMaster> PackagePriceMasters { get; set; }
        public virtual DbSet<PackageRide> PackageRides { get; set; }
        public virtual DbSet<Restaurant> Restaurants { get; set; }
        public virtual DbSet<RestaurantGallery> RestaurantGalleries { get; set; }
        public virtual DbSet<RestaurantReview> RestaurantReviews { get; set; }
        public virtual DbSet<RestaurantWiseMenuMaster> RestaurantWiseMenuMasters { get; set; }
        public virtual DbSet<RidesAllocationToEmp> RidesAllocationToEmps { get; set; }
        public virtual DbSet<RidesGallery> RidesGalleries { get; set; }
        public virtual DbSet<RidesMaster> RidesMasters { get; set; }
        public virtual DbSet<RidesWaitTimeMaster> RidesWaitTimeMasters { get; set; }
        public virtual DbSet<RolesResposibility> RolesResposibilities { get; set; }
        public virtual DbSet<SocialIconmanage> SocialIconmanages { get; set; }
        public virtual DbSet<TempFoodOrderLineMaster> TempFoodOrderLineMasters { get; set; }
        public virtual DbSet<TempFoodOrderMaster> TempFoodOrderMasters { get; set; }
        public virtual DbSet<Testimonial> Testimonials { get; set; }
        public virtual DbSet<TransportMaster> TransportMasters { get; set; }
        public virtual DbSet<UserAnalyticsMaster> UserAnalyticsMasters { get; set; }
        public virtual DbSet<UserMaster> UserMasters { get; set; }
        public virtual DbSet<VideoGallery> VideoGalleries { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdminLogin>()
                .Property(e => e.AdminLoginId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AdminLogin>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AdminLogin>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AdminLogin>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Article>()
                .Property(e => e.ArticleId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Article>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Article>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Article>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGallery>()
                .Property(e => e.AttractionGalleryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGallery>()
                .Property(e => e.AttractionGCId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGallery>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGallery>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGallery>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGalleryCategory>()
                .Property(e => e.AttractionGCId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGalleryCategory>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGalleryCategory>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<AttractionGalleryCategory>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Banner>()
                .Property(e => e.BannerId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Banner>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Banner>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Banner>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Career>()
                .Property(e => e.CareerId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Career>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Career>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Career>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerInquiry>()
                .Property(e => e.CareerInquiryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerInquiry>()
                .Property(e => e.CareerId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerInquiry>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerInquiry>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerInquiry>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerMaster>()
                .Property(e => e.CareerId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CareerMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Client>()
                .Property(e => e.ClientId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Client>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Client>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Client>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CMSMaster>()
                .Property(e => e.CmsId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CMSMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CMSMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<CMSMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<ContactDetailsInquiry>()
                .Property(e => e.CDId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<ContactDetailsInquiry>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<ContactDetailsInquiry>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<ContactDetailsInquiry>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DepartmentMaster>()
                .Property(e => e.DepartmentId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DepartmentMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DepartmentMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DepartmentMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DishGroupMaster>()
                .Property(e => e.DishgroupId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DishGroupMaster>()
                .Property(e => e.Restaurant)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DishGroupMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DishGroupMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<DishGroupMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Dishtype>()
                .Property(e => e.DishTypeId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Dishtype>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Dishtype>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Dishtype>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Download>()
                .Property(e => e.DownloadId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Download>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Download>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Download>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentGalleryMaster>()
                .Property(e => e.EntertainmentGalleryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentGalleryMaster>()
                .Property(e => e.EntertainmentId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentGalleryMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentGalleryMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentGalleryMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentMaster>()
                .Property(e => e.EntertainmentId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EntertainmentMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventMaster>()
                .Property(e => e.EventId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventTypeMaster>()
                .Property(e => e.EventTypeId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventTypeMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventTypeMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventTypeMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventwisescheduleMaster>()
                .Property(e => e.EventWiseScheduleId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventwisescheduleMaster>()
                .Property(e => e.EventId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventwisescheduleMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventwisescheduleMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<EventwisescheduleMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FAQ>()
                .Property(e => e.FaqId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FAQ>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FAQ>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FAQ>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderLineMaster>()
                .Property(e => e.FoodOrderlineId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderLineMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderLineMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderLineMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderMaster>()
                .Property(e => e.FoodOrderId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderMaster>()
                .Property(e => e.TotalAmountPaid)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<FoodOrderMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Gallery>()
                .Property(e => e.GalleryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Gallery>()
                .Property(e => e.GalleryCategoryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Gallery>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Gallery>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Gallery>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GalleryCategory>()
                .Property(e => e.GalleryCategoryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GalleryCategory>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GalleryCategory>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GalleryCategory>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GMapAPIMaster>()
                .Property(e => e.GMapAPIId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GMapAPIMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.GBId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.GBPId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.NoOfGuest)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.OfferAvailedPrice)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.TotalBookingAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingDetail>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingPackage>()
                .Property(e => e.GBPId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingPackage>()
                .Property(e => e.GBPPricePerUser)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingPackage>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingPackage>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<GroupBookingPackage>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeGallery>()
                .Property(e => e.Id)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeGallery>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeGallery>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeGallery>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeOfferMaster>()
                .Property(e => e.HomeofferID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeOfferMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeOfferMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeOfferMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeVideoBlock>()
                .Property(e => e.Id)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeVideoBlock>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeVideoBlock>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HomeVideoBlock>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityDetailMaster>()
                .Property(e => e.HospitalityDetailID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityDetailMaster>()
                .Property(e => e.HospitalityID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityDetailMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityDetailMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityDetailMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityMaster>()
                .Property(e => e.HospitalityID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HospitalityMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelGalleryMaster>()
                .Property(e => e.HotelGalleryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelGalleryMaster>()
                .Property(e => e.HotelId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelGalleryMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelGalleryMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelGalleryMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelMaster>()
                .Property(e => e.HotelId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<HotelMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MapGroupMaster>()
                .Property(e => e.MapGroupId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MapPointerMaster>()
                .Property(e => e.MapPointerId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MapPointerMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MapPointerMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MapPointerMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Marquee>()
                .Property(e => e.MarqueeId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Marquee>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Marquee>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Marquee>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MenuMaster>()
                .Property(e => e.MenuId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MenuMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MenuMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<MenuMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<News>()
                .Property(e => e.NewsId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<News>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<News>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<News>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<NotificationsMaster>()
                .Property(e => e.NotificationsId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<NotificationsMaster>()
                .Property(e => e.NotForId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<NotificationsMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<NotificationsMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<NotificationsMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.OBId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.OBPId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.NoOfGuest)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.OfferAvailedPrice)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.TotalBookingAmount)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingDetail>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingPackage>()
                .Property(e => e.OBPId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingPackage>()
                .Property(e => e.OBPPricePerUser)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingPackage>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingPackage>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<OfferBookingPackage>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Package>()
                .Property(e => e.PackageId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Package>()
                .Property(e => e.PriceChild)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Package>()
                .Property(e => e.PriceAdult)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Package>()
                .Property(e => e.PerDayAllowed)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackageBookingDetailId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackageBookingId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackageId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackagePriceID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackagePricePerAdult)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.NoOfAdult)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackagePricePerChild)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.NoOfChild)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.PackageSubTotal)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingDetail>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.PackageBookingId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.CustomerId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.TotalAmountPaid)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.PaymentDatedOn)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageBookingMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageLimitMaster>()
                .Property(e => e.PackageLimitID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageLimitMaster>()
                .Property(e => e.PackageID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.PackagePriceID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.PackageID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.PriceForAdult)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.PriceForKids)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackagePriceMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageRide>()
                .Property(e => e.PackageRideId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageRide>()
                .Property(e => e.PackageId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageRide>()
                .Property(e => e.RideId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageRide>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageRide>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<PackageRide>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Restaurant>()
                .Property(e => e.RestaurantId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Restaurant>()
                .Property(e => e.MapPointerID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Restaurant>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Restaurant>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Restaurant>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantGallery>()
                .Property(e => e.RestaurantGalleryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantGallery>()
                .Property(e => e.RestaurantId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantGallery>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantGallery>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantGallery>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantReview>()
                .Property(e => e.RestaurantreviewId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantReview>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantReview>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantReview>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantWiseMenuMaster>()
                .Property(e => e.RestaurantwisemenuId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantWiseMenuMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantWiseMenuMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RestaurantWiseMenuMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesAllocationToEmp>()
                .Property(e => e.RideEmpId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesAllocationToEmp>()
                .Property(e => e.EmployeeId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesAllocationToEmp>()
                .Property(e => e.RideId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesAllocationToEmp>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesAllocationToEmp>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesAllocationToEmp>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesGallery>()
                .Property(e => e.RideGalleryId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesGallery>()
                .Property(e => e.RideId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesGallery>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesGallery>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesGallery>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesMaster>()
                .Property(e => e.RideId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesMaster>()
                .Property(e => e.MapPointerID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesMaster>()
                .Property(e => e.BlurText)
                .IsUnicode(false);

            modelBuilder.Entity<RidesMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesWaitTimeMaster>()
                .Property(e => e.RidesWaitTimeId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesWaitTimeMaster>()
                .Property(e => e.RideId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RidesWaitTimeMaster>()
                .Property(e => e.EmployeeId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RolesResposibility>()
                .Property(e => e.RoleId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RolesResposibility>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RolesResposibility>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<RolesResposibility>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SocialIconmanage>()
                .Property(e => e.Id)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SocialIconmanage>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SocialIconmanage>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<SocialIconmanage>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderLineMaster>()
                .Property(e => e.TempFoodOrderLineId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderLineMaster>()
                .Property(e => e.TempFoodOrderId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderLineMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderLineMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderLineMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderMaster>()
                .Property(e => e.TempFoodOrderId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderMaster>()
                .Property(e => e.VisitorID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderMaster>()
                .Property(e => e.RestaurantID)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TempFoodOrderMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Testimonial>()
                .Property(e => e.TestimonialId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Testimonial>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Testimonial>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<Testimonial>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TransportMaster>()
                .Property(e => e.TransportId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TransportMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TransportMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<TransportMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserAnalyticsMaster>()
                .Property(e => e.UserAnalyticsId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserAnalyticsMaster>()
                .Property(e => e.UserId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserAnalyticsMaster>()
                .Property(e => e.AnalyticsId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserMaster>()
                .Property(e => e.UserId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserMaster>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserMaster>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<UserMaster>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<VideoGallery>()
                .Property(e => e.VideoId)
                .HasPrecision(18, 0);

            modelBuilder.Entity<VideoGallery>()
                .Property(e => e.IsAddedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<VideoGallery>()
                .Property(e => e.IsUpdatedBy)
                .HasPrecision(18, 0);

            modelBuilder.Entity<VideoGallery>()
                .Property(e => e.IsDeletedBy)
                .HasPrecision(18, 0);
        }
    }
}
