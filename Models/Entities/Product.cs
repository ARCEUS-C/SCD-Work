using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Models.Entities
{
    [Table("Products")]
    public class Product
    {
        [Column("Product_ID")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Product_id { get; set; }

        [Column("Product_name")]
        [Display(Name = "Product Name")]
        public string Productname { get; set; }
        
        [Column("Price")]
        [Display(Name = "Price")]
        public int Price { get; set; }

        [Column("Description")]
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Column("Quantity")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }
        
        [Column("Rating")]
        [Display(Name = "Rating")]
        public string Rating { get; set; }
        
    }
}
