using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    [Table("SystemSettings")]
    public class SystemSetting
    {
        [Key]
        public int SettingID { get; set; }

        [Required, MaxLength(50)]
        public string SettingName { get; set; }

        [MaxLength(255)]
        public string SettingValue { get; set; }

        [MaxLength(255)]
        public string SettingDescription { get; set; }

        [MaxLength(30)]
        public string Category { get; set; }

        public DateTime? LastModified { get; set; }
    }
}
