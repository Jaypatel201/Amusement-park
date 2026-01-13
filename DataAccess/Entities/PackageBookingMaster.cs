namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PackageBookingMaster")]
    public partial class PackageBookingMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal PackageBookingId { get; set; }

        [StringLength(50)]
        public string OrderId { get; set; }

        [StringLength(50)]
        public string BookingCode { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? CustomerId { get; set; }

        [StringLength(100)]
        public string CustomerName { get; set; }

        public DateTime? BookingDate { get; set; }

        public DateTime? BirthDate { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Mobile { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? TotalAmountPaid { get; set; }

        [StringLength(10)]
        public string PaymentFrom { get; set; }

        [StringLength(100)]
        public string Txnid { get; set; }

        [StringLength(50)]
        public string TransactionMode { get; set; }

        [StringLength(30)]
        public string CardName { get; set; }

        [StringLength(20)]
        public string TransactionStatus { get; set; }

        [StringLength(300)]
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

        public bool? IsPaid { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? PaymentDatedOn { get; set; }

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
