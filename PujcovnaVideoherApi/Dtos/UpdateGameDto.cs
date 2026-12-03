using System.ComponentModel.DataAnnotations;

namespace PujcovnaVideoherApi.Dtos
{
    public class UpdateGameDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int MinAge { get; set; }

        [Range(1, int.MaxValue)]
        public int TotalCopies { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}
