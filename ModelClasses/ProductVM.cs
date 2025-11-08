using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelClasses
{
   public class ProductVM
    {
        public Product Product { get; set; } = new Product();
        public Inventory Inventory { get; set; } = new Inventory();
        public IEnumerable<SelectListItem>? CategoriesList { get; set; }

        [NotMapped]
        public IFormFile? HomeImageFile { get; set; }


    }
}
