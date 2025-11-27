using System.ComponentModel.DataAnnotations;

namespace SinavPortali.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori adı boş geçilemez.")]
        public string Name { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; } // Soru işareti (?) boş geçilebilir demek

        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}