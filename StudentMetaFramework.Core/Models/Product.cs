using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMetaFramework.Core.Models
{
    using StudentMetaFramework.Core.Mapping;
    using StudentMetaFramework.Core.Validation;

    public class Product
    {
        [Column("name")]
        [Required]
        [StringLength(2, 80)]
        public string? Name { get; set; }

        [Column("category")]
        [Required]
        [StringLength(2, 100)]
        public string? Category { get; set; }

        [Column("weight")]
        [Required]
        [MaxWeight(150)]
        public double Weight { get; set; }

        [Column("price")]
        [Required]
        [Range(1, 20000000)]
        public double Price { get; set; }
    }
}
