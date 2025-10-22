namespace DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FinanceInfo")]
    public partial class FinanceInfo
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string UserName { get; set; }

        public decimal? Balance { get; set; }

        public decimal? Income { get; set; }

        public decimal? Expense { get; set; }

        public DateTime? LastUpdate { get; set; }
    }
}
