using AltensorAcademy.DAL.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AltensorAcademy.BLL.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string LessonDays { get; set; } = string.Empty;
        public string? Modules { get; set; }
        public string? ImagePath { get; set; }
        public CourseStatus Status { get; set; }
        public string StatusText => Status == CourseStatus.RegistrationOpen ? "Qeydiyyat Açıqdır" : "Qrup Dolub";
        public DateTime CreatedAt { get; set; }
    }

    public class CourseCreateDto
    {
        [Required(ErrorMessage = "Kursun adı tələb olunur.")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kateqoriya tələb olunur.")]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıqlama tələb olunur.")]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dərs günləri tələb olunur.")]
        [MaxLength(150)]
        public string LessonDays { get; set; } = string.Empty;

        [MaxLength(3000)]
        public string? Modules { get; set; }

        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }

        public CourseStatus Status { get; set; } = CourseStatus.RegistrationOpen;
    }

    public class CourseUpdateDto : CourseCreateDto
    {
        [Required]
        public int Id { get; set; }
    }
}
