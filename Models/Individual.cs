using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryApp.Models
{
    [Table("Individuals")]
    public class Individual
    {
        [Key, MaxLength(10)]
        public string NationalCode { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(100)]
        public string OrganizationDept { get; set; }

        [MaxLength(15)]
        public string PhoneNumber { get; set; }

        [MaxLength(50)]
        public string Position { get; set; }

        [MaxLength(20)]
        public string PersonnelCode { get; set; }

        public string Notes { get; set; }

        public DateTime? CreateDate { get; set; }
        public DateTime? LastVisitDate { get; set; }
        public int? VisitCount { get; set; }
        public bool IsActive { get; set; }

        // Navigation Properties
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}
