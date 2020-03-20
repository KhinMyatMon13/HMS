using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.Models
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }

        [DisplayName("Room Type")]
        public int RoomTypeID { get; set; }

        [Column(TypeName = "nvarchar(250)")]
        [DisplayName("Room Name")]
        [Required(ErrorMessage = "This field is required.")]
        public string RoomName { get; set; }

        [DisplayName("Room Code")]
        [Column(TypeName = "varchar(25)")]
        [Required(ErrorMessage = "This field is required.")]
        public string RoomCode { get; set; }

        [DisplayName("Bed")]
        public int NoOfBed { get; set; }

        [DisplayName("Bed Room")]
        public int NoOfBedRoom { get; set; }

        [DisplayName("No of Bathroom")]
        public int NoOfBathroom { get; set; }

        public bool ExtraBed { get; set; }

        public bool PoolView { get; set; }
        public bool MountainView { get; set; }
        public bool GardenView { get; set; }
        public bool SeaView { get; set; }

        public virtual RoomType RoomType { get; set; }
        //[NotMapped]
        //public List<RoomType> RoomTypeCollection { get; set; }
        //[NotMapped]
        //public List<Room> RoomCollection { get; set; }

        

    }
}
