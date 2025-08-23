using System.ComponentModel.DataAnnotations;

namespace testRestApi.Presentation.Dtos
{
    public class CategoryDto
    {


        [MaxLength(50)]
        public string name { get; set; }
        public string? notes { get; set; }

    }
}
