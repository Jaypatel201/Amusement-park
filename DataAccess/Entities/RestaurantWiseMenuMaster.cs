namespace DataAccess.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RestaurantWiseMenuMaster")]
    public partial class RestaurantWiseMenuMaster
    {
        [Key]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal RestaurantwisemenuId { get; set; }

        [StringLength(100)]
        public string ItemName { get; set; }

        public string Description { get; set; }

        [StringLength(100)]
        public string Image { get; set; }

        [StringLength(50)]
        public string RestaurantName { get; set; }

        [StringLength(50)]
        public string RestaurantUUID { get; set; }

        [StringLength(50)]
        public string ItemPrice { get; set; }

        [StringLength(50)]
        public string SearchTags { get; set; }

        [StringLength(50)]
        public string DishType { get; set; }

        [StringLength(50)]
        public string DishGroup { get; set; }

        [StringLength(50)]
        public string FoodPreparationTime { get; set; }

        public bool? IsAvailable { get; set; }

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
