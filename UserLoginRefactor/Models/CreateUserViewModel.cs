using System.ComponentModel.DataAnnotations;

namespace UserLoginRefactor.Models
{
    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Введіть ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть Email")]
        [EmailAddress(ErrorMessage = "Некоректний Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть пароль")]
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Пароль має бути від 4 до 30 символів")]
        public string Password { get; set; } = string.Empty;
    }
}