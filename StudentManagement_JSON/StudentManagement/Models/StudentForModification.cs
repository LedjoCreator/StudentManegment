using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class StudentForModification
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Emri është i detyrueshëm")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Mbiemri është i detyrueshëm")]
        public string LastName { get; set; }

        [Range(18, 60, ErrorMessage = "Mosha duhet të jetë mes 18 dhe 60")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Email-i është i detyrueshëm")]
        [EmailAddress(ErrorMessage = "Email-i nuk është i vlefshëm")]
        public string Email { get; set; }
    }
}
