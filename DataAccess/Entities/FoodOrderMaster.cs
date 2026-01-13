namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FoodOrderMaster")]
    public partial class FoodOrderMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        public decimal FoodOrderId { get; set; }

        [StringLength(50)]
        public string VisitorName { get; set; }

        [StringLength(50)]
        public string VisitorUUID { get; set; }

        [StringLength(50)]
        public string VisitorMobile { get; set; }

        [StringLength(50)]
        public string OrderTotal { get; set; }

        [StringLength(50)]
        public string RestaurantName { get; set; }

        [StringLength(50)]
        public string RestaurantUUID { get; set; }

        [StringLength(50)]
        public string OrderUUID { get; set; }

        public DateTime? ExpectedReachingTime { get; set; }

        [StringLength(50)]
        public string CurrentLocation { get; set; }

        public bool? IsOrderPrecooked { get; set; }

        public DateTime? OrderDateTime { get; set; }

        public DateTime? FoodPreparationDateTime { get; set; }

        public DateTime? ExpectedReachingDateTime { get; set; }

        [StringLength(50)]
        public string PaymentFrom { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? TotalAmountPaid { get; set; }

        [StringLength(50)]
        public string Txnid { get; set; }

        [StringLength(50)]
        public string TransactionMode { get; set; }

        [StringLength(50)]
        public string CardName { get; set; }

        [StringLength(50)]
        public string TransactionStatus { get; set; }

        [StringLength(50)]
        public string Hash { get; set; }

        [StringLength(50)]
        public string Myhpayid { get; set; }

        [StringLength(50)]
        public string BankRefNo { get; set; }

        [StringLength(50)]
        public string AdditionalCharges { get; set; }

        [StringLength(50)]
        public string PgType { get; set; }

        [StringLength(100)]
        public string Error { get; set; }

        [StringLength(50)]
        public string PaymentDatedOn { get; set; }

        [StringLength(50)]
        public string OrderRemark { get; set; }

        [StringLength(50)]
        public string OrderStatus { get; set; }

        [StringLength(50)]
        public string OrderReason { get; set; }

        [StringLength(50)]
        public string RefundAmount { get; set; }

        [StringLength(50)]
        public string RefundPayedBy { get; set; }

        public DateTime? RefundDateTime { get; set; }

        public bool? IsPaid { get; set; }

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

        public string CookingInstruction { get; set; }

        public string OrderNOTE { get; set; }
    }
}
