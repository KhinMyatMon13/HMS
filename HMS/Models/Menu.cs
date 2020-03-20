using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.Models
{
    public class Menu
    {
        public int MenuID { get; set; }
        public int MenuTypeID { get; set; }
        public string MenuName { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public string Remark { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
