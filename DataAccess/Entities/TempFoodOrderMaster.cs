namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TempFoodOrderMaster")]
    public partial class TempFoodOrderMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        public decimal TempFoodOrderId { get; set; }

        [StringLength(50)]
        public string VisitorName { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? VisitorID { get; set; }

        [StringLength(50)]
        public string VisitorMobile { get; set; }

        [StringLength(80)]
        public string VisitorEmail { get; set; }

        [StringLength(50)]
        public string OrderTotal { get; set; }

        [StringLength(50)]
        public string RestaurantName { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? RestaurantID { get; set; }

        [StringLength(50)]
        public string OrderUUID { get; set; }

        public TimeSpan? ExpectedReachingTime { get; set; }

        public bool? IsOrderPrecooked { get; set; }

        public DateTime? OrderDateTime { get; set; }

        public DateTime? FoodPreparationDateTime { get; set; }

        public DateTime? ExpectedReachingDateTime { get; set; }

        public string OrderRemark { get; set; }

        public bool? IsPaid { get; set; }

        public DateTime? PaymentDatedOn { get; set; }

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
    }
}
