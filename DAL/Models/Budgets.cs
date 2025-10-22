namespace DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Budgets
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string TenKhoan { get; set; }

        [StringLength(50)]
        public string LoaiKhoan { get; set; }

        public decimal? SoTien { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayChi { get; set; }
    }
}
