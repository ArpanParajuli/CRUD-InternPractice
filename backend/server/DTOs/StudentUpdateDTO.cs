using System.ComponentModel.DataAnnotations;

namespace server.DTOs
{
    public class StudentUpdateDTO
    {

        [Required]
        public int Id;

        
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

    }
}