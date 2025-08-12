using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ReactCrudDemo.Models
{
    public partial class TblProduct
    {
        public int ProductId { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }

    public partial class TblProductReq
    {
        [Required]
        public string Name { get; set; }
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }

    public partial class TblProductCSV
    {
        public string ProductId { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }
        public string Quantity { get; set; }
    }
}
