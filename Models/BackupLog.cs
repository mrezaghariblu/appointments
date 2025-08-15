using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    [Table("BackupLog")]
    public class BackupLog
    {
        [Key]
        public int BackupID { get; set; }

        [Required]
        public DateTime BackupDate { get; set; }

        [Required, MaxLength(255)]
        public string BackupPath { get; set; }

        [Required, MaxLength(20)]
        public string BackupType { get; set; }

        public long? BackupSize { get; set; }

        [MaxLength(20)]
        public string Status { get; set; }

        public string Notes { get; set; }
    }
}
