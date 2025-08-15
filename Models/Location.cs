using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    [Table("Locations")]
    public class Location
    {
        [Key]
        public int LocationID { get; set; }

        [Required, MaxLength(50)]
        public string LocationName { get; set; }

        [Required, MaxLength(20)]
        public string LocationType { get; set; } // دفتر_داخلی، خارج_شهری

        [MaxLength(200)]
        public string Address { get; set; }

        [MaxLength(100)]
        public string ContactInfo { get; set; }

        public int? Capacity { get; set; }
        public bool HasProjector { get; set; }
        public bool HasScreen { get; set; }
        public bool HasMicrophone { get; set; }
        public int? TravelTimeMinutes { get; set; }
        public bool IsActive { get; set; }
        public int? ParentOrganizationID { get; set; }

        // Navigation Properties
        public virtual ICollection<Appointment> Appointments { get; set; }

        [NotMapped]
        public string LocationTypeDisplay {get
            {
                string v = "";
                switch (LocationType)
                {
                    case "دفتر_داخلی":
                        v = "داخلی";
                        break;
                    case "خارج_شهری":
                        v = "خارجی";
                        break;
                    default:
                        v = "داخلی";
                        break;
                }
                return v;
            }
        }
    }

}
