using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AltensorAcademy.BLL.DTOs
{
    public class TeacherDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TeacherCreateDto
    {
        [Required(ErrorMessage = "Müəllimin adı və soyadı tələb olunur.")]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "İxtisas sahəsi tələb olunur.")]
        [MaxLength(150)]
        public string Specialty { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Bio { get; set; }

        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }
    }
}
