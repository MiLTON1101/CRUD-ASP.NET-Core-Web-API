using System.ComponentModel.DataAnnotations;

namespace Web_API_CRUD.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [StringLength(255)]
        public string? Name { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }

        public decimal Price { get; set; }
    }
}
