using HMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HMS.ViewModel
{
    public class MenuViewModel
    {
        public int MenuID { get; set; }

        [DisplayName("Menu Type Name")]
        public string MenuTypeName { get; set; }

        [DisplayName("Menu Type Name")]
        public int MenuTypeID { get; set; }

        [DisplayName("Menu Name")]
        public string MenuName { get; set; }
        
        //[DataType(DataType.Upload)]
        public IFormFile Image { get; set; }
        public decimal Price { get; set; }
        public string Remark { get; set; }

        public static implicit operator MenuViewModel(Menu menu)
        {
            string uploadPath = @"wwwroot\Upload\Images\";
            //string uploadPath = hostingEnvironment.WebRootPath + imagePath;

            return new MenuViewModel
            {
                MenuID=menu.MenuID,
                MenuTypeID=menu.MenuTypeID,
                MenuName = menu.MenuName,
                Price =menu.Price,
                Remark=menu.Remark,
                Image= new FormFile(System.IO.File.OpenRead($"{uploadPath + menu.Image}"), 0, System.IO.File.OpenRead($"{uploadPath + menu.Image}").Length, null, Path.GetFileName(System.IO.File.OpenRead($"{uploadPath + menu.Image}").Name))
            };
        }


        public static implicit operator Menu(MenuViewModel vm)
        {
            return new Menu
            {
                MenuID = vm.MenuID,
                MenuTypeID = vm.MenuTypeID,
                MenuName=vm.MenuName,
                Price = vm.Price,
                Remark = vm.Remark,
                Image=vm.Image.FileName
            };
        }
    }
}
