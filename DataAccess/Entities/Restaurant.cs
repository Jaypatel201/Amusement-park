namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Restaurant")]
    public partial class Restaurant
    {
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal RestaurantId { get; set; }

        [StringLength(150)]
        public string RestaurantName { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? MapPointerID { get; set; }

        [StringLength(500)]
        public string ShortDescription { get; set; }

        public string Description { get; set; }

        [StringLength(70)]
        public string Image { get; set; }

        public bool? IsVeg { get; set; }

        public bool? IsNonVeg { get; set; }

        public bool? IsJain { get; set; }

        public bool? IsAlchohol { get; set; }

        public bool? IsInFoodCourt { get; set; }

        public bool? IsInKiosk { get; set; }

        public bool? IsInCarnival { get; set; }

        [StringLength(300)]
        public string Specials { get; set; }

        [StringLength(100)]
        public string Location { get; set; }

        public string MenuCard { get; set; }

        [StringLength(100)]
        public string OwnerName { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(100)]
        public string Mobile { get; set; }

        [StringLength(100)]
        public string UUID { get; set; }

        [StringLength(100)]
        public string Password { get; set; }

        [StringLength(50)]
        public string UserType { get; set; }

        [StringLength(50)]
        public string Latitude { get; set; }

        [StringLength(50)]
        public string Longitude { get; set; }

        public bool? IsDisplay { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? IsAddedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsAddedBy { get; set; }

        public DateTime? IsUpdatedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsUpdatedBy { get; set; }

        public DateTime? IsDeletedOn { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IsDeletedBy { get; set; }

        public string OrderNOTE { get; set; }
    }
}
