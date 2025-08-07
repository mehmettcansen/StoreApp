using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Models
{
    public class UserManagementViewModel
    {
        public string Id { get; set; } = string.Empty;
        
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;
        
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;
        
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }
        
        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new List<string>();
        
        [Display(Name = "Email Onaylı")]
        public bool IsEmailConfirmed { get; set; }
        
        [Display(Name = "Kilitlenme Bitiş")]
        public DateTimeOffset? LockoutEnd { get; set; }
        
        [Display(Name = "Başarısız Giriş")]
        public int AccessFailedCount { get; set; }
        
        [Display(Name = "Kilitli")]
        public bool IsLocked => LockoutEnd.HasValue && LockoutEnd > DateTimeOffset.UtcNow;
        
        [Display(Name = "Rol Adları")]
        public string RoleNames => string.Join(", ", Roles.Select(GetRoleDisplayName));

        private static string GetRoleDisplayName(string roleName)
        {
            return roleName switch
            {
                "Customer" => "Müşteri",
                "Operator" => "Operatör",
                "ServicePersonnel" => "Teknik Personel",
                "Manager" => "Yönetici",
                "Admin" => "Admin",
                _ => roleName
            };
        }
    }

    public class CreateUserModel
    {
        [Required(ErrorMessage = "Email adresi gereklidir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre gereklidir")]
        [StringLength(100, ErrorMessage = "Şifre en az {2} ve en fazla {1} karakter olmalıdır.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Şifre Onayı")]
        [Compare("Password", ErrorMessage = "Şifre ve şifre onayı eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Roller")]
        public List<string>? SelectedRoles { get; set; }

        [Display(Name = "Email Onaylı")]
        public bool IsEmailConfirmed { get; set; } = true;
    }

    public class EditUserModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email adresi gereklidir")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Roller")]
        public List<string>? SelectedRoles { get; set; }

        [Display(Name = "Email Onaylı")]
        public bool IsEmailConfirmed { get; set; }

        [Display(Name = "Hesap Kilitlenebilir")]
        public bool LockoutEnabled { get; set; }
    }
} 