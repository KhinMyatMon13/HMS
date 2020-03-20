using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.Models
{
    public class Guest
    {
        [Key]
        public int GuestID { get; set; }
        public string GuestName { get; set; }
        public string NRC { get; set; }
        public int Phone { get; set; }
        public string Address { get; set; }
        public byte[] Image { get; set; }
        public string Comment { get; set; }
        public string Remark { get; set; }
        public bool Show { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
