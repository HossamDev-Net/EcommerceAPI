using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        // Navigation properties for the relationships with ProductBrand and ProductCategory
        // Foreign key properties
        public int ProductBrandId { get; set; }
        public ProductBrand ProductBrand { get; set; }
        public int ProductCategoryId { get; set; }
        // Navigation property for the relationship with ProductCategor
        public ProductCategory ProductCategory { get; set; }
    }
}
