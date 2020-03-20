using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.ViewModel
{
    public class RoomViewModel
    {
        //public Room RoomCollection { get; set; }
        //public RoomType RoomTypeCollection { get; set; }
        public int RoomID { get; set; }

        [DisplayName("Room Type Name")]
        public string RoomTypeName { get; set; }

        
        [DisplayName("Room Name")]
        public string RoomName { get; set; }


        [DisplayName("Room Code")]
        public string RoomCode { get; set; }

        [DisplayName("Bed")]
        public int NoOfBed { get; set; }

        [DisplayName("Bed Room")]
        public int NoOfBedRoom { get; set; }
    }
}
