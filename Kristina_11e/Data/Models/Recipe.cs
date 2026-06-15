using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kristina_11e.Data.Models
{
    public class Recipe
    {
            public int Id { get; set; }

            [Required]
            [MaxLength(20)]
            public string Name { get; set; }

            [MaxLength(500)]
            public string Description { get; set; }

            [MaxLength(100)]
            public string Comment { get; set; }

            public int? CategoryId { get; set; }
            public Category Category { get; set; }
    }
}

