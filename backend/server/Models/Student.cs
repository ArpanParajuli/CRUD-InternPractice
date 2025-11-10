using System.ComponentModel.DataAnnotations;

namespace server.Models
{
    public class Student
    {
        [Required]
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(maximumLength: 50, MinimumLength = 1)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(maximumLength: 50, MinimumLength = 1)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(maximumLength: 50, MinimumLength = 1)]
        public string Address { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Currency)]
        public decimal Fees { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set;}
    }
}