using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        public int AppointmentID { get; set; }

        // نوع ملاقات
        [Required, MaxLength(20)]
        public string AppointmentType { get; set; } // incoming (آمدن به دفتر), outgoing (رفتن بیرون)

        // طرف ملاقات
        [Required, MaxLength(15)]
        public string ParticipantType { get; set; } // individual (فرد), organization (سازمان)

        [MaxLength(10)]
        public string IndividualNationalCode { get; set; } // اگر فرد باشد

        public int? OrganizationID { get; set; } // اگر سازمان باشد

        // اطلاعات گروهی
        public bool IsGroupMeeting { get; set; }
        public int? GroupSize { get; set; }

        [MaxLength(200)]
        public string GroupDescription { get; set; }

        // اطلاعات زمان‌بندی
        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required, MaxLength(10)]
        public string AppointmentDateShamsi { get; set; }

        [Required]
        public DateTime ScheduledStartTime { get; set; }

        public DateTime? ScheduledEndTime { get; set; }
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualEndTime { get; set; }

        // مکان و جزئیات
        [Required]
        public int LocationID { get; set; }

        [Required, MaxLength(200)]
        public string Subject { get; set; }

        public string Description { get; set; }

        [MaxLength(20)]
        public string MeetingType { get; set; }

        // وضعیت و اولویت
        [MaxLength(20)]
        public string AppointmentStatus { get; set; }

        [MaxLength(10)]
        public string Priority { get; set; }

        // اطلاعات اضافی برای سفرها
        [MaxLength(20)]
        public string TransportType { get; set; }

        [MaxLength(200)]
        public string AccompanyingPersons { get; set; }

        [MaxLength(15)]
        public string SecurityLevel { get; set; }

        // امکانات
        public bool RefreshmentNeeded { get; set; }

        [MaxLength(200)]
        public string EquipmentNeeded { get; set; }

        // متاداده
        public string Notes { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }

        [MaxLength(50)]
        public string CreatedBy { get; set; }

        public bool ReminderSent { get; set; }

        // Foreign Keys & Navigation Properties
        [ForeignKey("IndividualNationalCode")]
        public virtual Individual Individual { get; set; }

        [ForeignKey("OrganizationID")]
        public virtual Organization Organization { get; set; }

        [ForeignKey("LocationID")]
        public virtual Location Location { get; set; }



        [NotMapped]
        public string ParticipantName => ParticipantType == "individual" ? Individual?.FullName : Organization?.OrganizationName;

        [NotMapped]
        public string ParticipantIcon => ParticipantType == "individual" ? "👤" : "🏢";


        [NotMapped]
        public string GroupInfo => IsGroupMeeting ? $"👥 {GroupSize} نفر" : "👤 فردی";

        [NotMapped]
        public int ScheduledDurationMinutes => ScheduledEndTime.HasValue && ScheduledStartTime != null
            ? (int)(ScheduledEndTime.Value - ScheduledStartTime).TotalMinutes : 0;

        [NotMapped]
        public int ActualDurationMinutes => ActualEndTime.HasValue && ActualStartTime.HasValue
            ? (int)(ActualEndTime.Value - ActualStartTime.Value).TotalMinutes : 0;
    }
}
