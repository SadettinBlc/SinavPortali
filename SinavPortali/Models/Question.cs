using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SinavPortali.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Soru Metni")]
        [Required]
        public string QuestionText { get; set; }

        [Required] public string OptionA { get; set; }
        [Required] public string OptionB { get; set; }
        [Required] public string OptionC { get; set; }
        [Required] public string OptionD { get; set; }

        [Display(Name = "Doğru Cevap")]
        [Required]
        public string CorrectAnswer { get; set; } // A, B, C, D

        public int ExamId { get; set; }

        [ForeignKey("ExamId")]
        public virtual Exam? Exam { get; set; }
    }
}