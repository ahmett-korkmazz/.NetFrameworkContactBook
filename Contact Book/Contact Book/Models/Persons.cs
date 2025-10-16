using System;
using System.ComponentModel.DataAnnotations;

namespace Contact_Book.Models
{
    public class Persons
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Lütfen Ad alanını doldurunuz!"), StringLength(50), Display(Name = "Ad")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Lütfen Soyad alanını doldurunuz!"), StringLength(50), Display(Name = "Soyad")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Lütfen Email alanını doldurunuz!"), EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Lütfen Telefon alanını doldurunuz!"), Display(Name = "Telefon")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Lütfen TC kimlik alanını doldurunuz!"), MinLength(11, ErrorMessage = "Tc kimlik 11 haneli olmali"), MaxLength(11, ErrorMessage = "Tc kimlik alanı 11 haneli olmali"), Display(Name = "TC Kimlik")]
        public string TrIDNumber { get; set; }
        [Required(ErrorMessage = "Lütfen Doğum Tarihi alanını doldurunuz!"), Display(Name = "Doğum Tarihi")]
        public DateTime dateBirth { get; set; }
        [Required(ErrorMessage = "Lütfen Kullanıcı Adını alanını doldurunuz!"), Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Lütfen Şifre alanını doldurunuz!"), Display(Name = "Şifre")]
        public string Password { get; set; }
    }
}