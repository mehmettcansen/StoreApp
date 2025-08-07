using System.ComponentModel.DataAnnotations;

namespace TechnicalServiceApp.Models
{
    public class UserProfileModel
    {
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Ad Soyad")]
        public string? FullName { get; set; }

        [Display(Name = "Adres")]
        public string? Address { get; set; }

        [Display(Name = "Şirket")]
        public string? Company { get; set; }

        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new List<string>();

        [Display(Name = "Kayıt Tarihi")]
        public DateTime? RegistrationDate { get; set; }

        [Display(Name = "Son Giriş")]
        public DateTime? LastLogin { get; set; }

        [Display(Name = "Profil Fotoğrafı")]
        public string? ProfileImageUrl { get; set; }

        [Display(Name = "Özel Notlar")]
        public string? Notes { get; set; }

        [Display(Name = "Bildirim Tercihleri")]
        public bool EmailNotifications { get; set; } = true;

        [Display(Name = "SMS Bildirimleri")]
        public bool SmsNotifications { get; set; } = false;
    }
} 