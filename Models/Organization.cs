using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    [Table("Organizations")]
    public class Organization
    {
        [Key]
        public int OrganizationID { get; set; }

        [Required, MaxLength(100)]
        public string OrganizationName { get; set; }

        [MaxLength(30)]
        public string OrganizationType { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        [MaxLength(15)]
        public string PhoneNumber { get; set; }

        [MaxLength(100)]
        public string ContactPerson { get; set; }

        [MaxLength(15)]
        public string ContactPersonPhone { get; set; }

        [MaxLength(100)]
        public string Website { get; set; }

        public string Notes { get; set; }

        public DateTime? CreateDate { get; set; }
        public DateTime? LastMeetingDate { get; set; }
        public int? MeetingCount { get; set; }
        public bool IsActive { get; set; }

        // Navigation Properties
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
