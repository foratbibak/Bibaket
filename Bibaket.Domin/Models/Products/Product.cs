using Bibaket.Domain.Models.Categories;
using Bibaket.Domin.Models.Common;
using Sofarashel.Domain.Models.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bibaket.Domain.Models.Products
{
    public class Product:BaseEntity
    {
        public int CategoryId { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }

        public double Price { get; set; }

        public string? ShortDescription { get; set; }

        public string? Review { get; set; }

        public string? DeatilReview { get; set; }

        public string? ImageName { get; set; }
        public int Count { get; set; }

        public bool IsActive { get; set; }


        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public ICollection<ProductColor>? ProductColors { get; set; }

        public ICollection<ProductFeature>? ProductFeatures { get; set; }

        public ICollection<ProductGallery>? ProductGalleries { get; set; }
        public ICollection<ProductTag>? productTags { get; set; }
        public ICollection<ProductComment>? ProductComments { get; set; }






    }
}
