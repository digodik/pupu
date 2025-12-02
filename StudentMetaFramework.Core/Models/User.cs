using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StudentMetaFramework.Core.Models
{
    using StudentMetaFramework.Core.Mapping;
    using StudentMetaFramework.Core.Validation;

    public class User
    {
        [Column("username")]
        [Required]
        [StringLength(2, 20)]
        public string? UserName { get; set; }

        [Column("email")]
        [Required]
        [Email]
        public string? Email { get; set; }

        [Column("age")]
        [Range(16, 110)]
        public int Age { get; set; }

        [Ignore]
        public bool IsAdult => Age >= 18;
    }
}
