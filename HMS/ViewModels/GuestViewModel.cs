using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.ViewModels
{
    public class GuestViewModel
    {
        public int GuestID { get; set; }

        [DisplayName("Guest Name")]
        public string GuestName { get; set; }
        public string NRC { get; set; }
        public int Phone { get; set; }
        public string Address { get; set; }
        public byte[] Image { get; set; }
        public string Comment { get; set; }
        public string Remark { get; set; }

        [DisplayName("Show in Front-End")]
        public bool Show { get; set; }
    }
}
