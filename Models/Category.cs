using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace fruitable_app.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }
        
        //public List<Product>? Products { get; set; }
    }
}