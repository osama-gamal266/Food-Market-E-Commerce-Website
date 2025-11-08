using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClasses
{
    public class Inventory
    {
        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Inventory name is required")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Price is required")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 1000000, ErrorMessage = "Price must be between 0.01 and 1M")]
        public decimal ProductPrice { get; set; }

     

        [Required]
        public int Quantity { get; set; }

     
     
    }
}
