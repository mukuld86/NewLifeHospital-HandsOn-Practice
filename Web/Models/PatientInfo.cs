using System.ComponentModel.DataAnnotations;

namespace NewLifeHospital.Web.Models
{
    public class PatientInfo
    {
        [Key]
        public int RegistrationId { get; set; }
        [Required]
        [StringLength(25)]
        public string PatientName { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [StringLength(10)]
        public string Gender { get; set; }
        [StringLength(4)]
        public string BloodGroup { get; set; }
        [Required][StringLength(10)]
        public string ContactNumber { get; set; }
        [Required][StringLength(30)][EmailAddress]
        public string EmailID { get; set; }
    }
}
