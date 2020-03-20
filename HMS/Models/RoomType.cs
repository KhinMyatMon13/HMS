using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.Models
{
    public class RoomType
    {
        [Key]
        public int RoomType_ID { get; set; }

        [Required(ErrorMessage ="This field is required.")]
        [Column(TypeName = "nvarchar(250)")]
        [DisplayName("Room Type Name")]
        public string RoomType_Name { get; set; }
        public bool Active { get; set; }
    }
}
