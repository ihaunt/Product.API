using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MinhaApi.Api.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name required")]
        [StringLength(80, ErrorMessage = "Name must be up 80 characters")]
        public string Name { get; set; } = null!;

        [Range(0, 9999, ErrorMessage = "Price: 0 to 999,999")]
        public decimal Price { get; set; }

        [Range(0, 9999, ErrorMessage = "Stock: 0 to 999,999")]
        public int Stock { get; set; }

    }
}
// Class for adding products