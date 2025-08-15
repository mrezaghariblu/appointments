using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.enums
{
    public enum Enums
    {
        Incoming, // incoming - آمدن به دفتر
        Outgoing  // outgoing - رفتن بیرون
    }

    public enum ParticipantTypeEnum
    {
        Individual,    // individual - فرد
        Organization   // organization - سازمان
    }

    public enum LocationTypeEnum
    {
        Internal,  // دفتر_داخلی
        External   // خارج_شهری
    }

    public enum PriorityLevel
    {
        Normal,    // عادی
        Important, // مهم
        Urgent     // فوری
    }

    public enum AppointmentStatus
    {
        Scheduled,   // تایید شده
        Pending,     // در انتظار
        Completed,   // انجام شده
        Cancelled,   // لغو شده
        NoShow       // حضور نداشت
    }
}
