using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinavPortali.Models
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Sınav Adı")]
        [Required]
        public string Title { get; set; }

        [Display(Name = "Süre (Dk)")]
        public int Duration { get; set; }
        public DateTime CreatedDate { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}