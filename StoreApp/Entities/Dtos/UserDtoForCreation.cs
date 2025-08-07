using System.ComponentModel.DataAnnotations;

namespace StoreApp.Entities.Dtos
{
    public record UserDtoForCreation : UserDto
    {
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required.")]
        public string? Password { get; init; }
    }
}
