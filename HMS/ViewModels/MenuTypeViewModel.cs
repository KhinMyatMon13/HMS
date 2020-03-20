using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using HMS.Models;

namespace HMS.ViewModel
{
    public class MenuTypeViewModel
    {
        public int MenuTypeID { get; set; }

        [DisplayName("Menu Type Name")]
        public string MenuTypeName { get; set; }
        public bool Active { get; set; }


        public static implicit operator MenuTypeViewModel(MenuType menutype)
        {
            return new MenuTypeViewModel
            {
                MenuTypeID = menutype.MenuTypeID,
                MenuTypeName = menutype.MenuTypeName,
                Active = menutype.Active
            };
        }


        public static implicit operator MenuType(MenuTypeViewModel vm)
        {
            return new MenuType
            {
                MenuTypeID = vm.MenuTypeID,
                MenuTypeName = vm.MenuTypeName,
                Active = vm.Active
            };
        }
    }
}
