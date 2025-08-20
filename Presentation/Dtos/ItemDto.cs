
using System.ComponentModel.DataAnnotations;

namespace testRestApi.Presentation.Dtos
{
    public class ItemDto
    {
        [MaxLength(100)]
        public string name { get; set; }
        public string? notes { get; set; }

        public double price { get; set; }
       
        public IFormFile? image { get; set; }
       
        public int categoryId { get; set; }
    }
}
