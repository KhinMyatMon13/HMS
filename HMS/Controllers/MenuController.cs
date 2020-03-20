using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HMS.Models;
using Microsoft.AspNetCore.Hosting;
using HMS.ViewModel;
using System.IO;
using System.Web;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.AspNetCore.Http;

namespace HMS.Controllers
{
    public class MenuController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IHostingEnvironment hostingEnvironment;

        public MenuController(DatabaseContext context,IHostingEnvironment hostingEnvironment)
        {
            _context = context;
            this.hostingEnvironment = hostingEnvironment;
        }

        // GET: Menu
        public async Task<IActionResult> Index()
        {
            string imagePath = @"\Upload\Images\";
            string uploadPath = hostingEnvironment.WebRootPath + imagePath;

            using (var db= _context)
            {
                var m = (from ep in db.Menus
                         join e in db.MenuTypes on ep.MenuTypeID equals e.MenuTypeID
                         select new MenuViewModel
                         {
                             MenuID = ep.MenuID,
                             MenuTypeName = e.MenuTypeName,
                             MenuName = ep.MenuName,
                             Price = ep.Price,
                             Remark = ep.Remark,
                             Image = new FormFile(System.IO.File.OpenRead($"{uploadPath + ep.Image}"), 0, System.IO.File.OpenRead($"{uploadPath + ep.Image}").Length, null, Path.GetFileName(System.IO.File.OpenRead($"{uploadPath + ep.Image}").Name))
                         }).ToList();
                return View(m);
            }
            //var m = (from ep in _context.Menus
            //         join e in _context.MenuTypes on ep.MenuTypeID equals e.MenuTypeID
            //         select new MenuViewModel
            //         {
            //             MenuID = ep.MenuID,
            //             MenuTypeName = e.MenuTypeName,
            //             MenuName = ep.MenuName,
            //             Price = ep.Price,
            //             Remark = ep.Remark,
            //             Image = new FormFile(System.IO.File.OpenRead($"{uploadPath + ep.Image}"), 0, System.IO.File.OpenRead($"{uploadPath + ep.Image}").Length, null, Path.GetFileName(System.IO.File.OpenRead($"{uploadPath + ep.Image}").Name))
            //         }).ToList();
            //return View(m);
        }

        // GET: Menu/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var menu = await _context.Menus.FirstOrDefaultAsync(m => m.MenuID == id);
            string imagePath = @"\Upload\Images\";
            string uploadPath = hostingEnvironment.WebRootPath + imagePath;

            var menu = "";
            using (var db= _context)
            {
                var m = (from ep in db.Menus
                         join e in db.MenuTypes on ep.MenuTypeID equals e.MenuTypeID
                         where ep.MenuID == id
                         select new MenuViewModel
                         {
                             MenuID = ep.MenuID,
                             MenuTypeName = e.MenuTypeName,
                             MenuName = ep.MenuName,
                             Price = ep.Price,
                             Remark = ep.Remark,
                             Image = new FormFile(System.IO.File.OpenRead($"{uploadPath + ep.Image}"), 0, System.IO.File.OpenRead($"{uploadPath + ep.Image}").Length, null, Path.GetFileName(System.IO.File.OpenRead($"{uploadPath + ep.Image}").Name))
                         }).FirstOrDefault();
            }

            if (menu == null)
            {
                return NotFound();
            }

            return View(menu);
        }

        // GET: Menu/Create
        public IActionResult Create()
        {
            List<MenuType> menutypeList = new List<MenuType>();

            menutypeList = (from product in _context.MenuTypes
                            select product).ToList();
            menutypeList.Insert(0, new MenuType { MenuTypeID = 0, MenuTypeName = "--Select Menu Type--" });
            ViewBag.ListofCountry = menutypeList;


            return View();
        }

        // POST: Menu/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuViewModel menuvm)
        {
            if (ModelState.IsValid)
            {

                string uniqueFileName = null;
                if (menuvm.Image != null)
                {
                    string imagePath = @"\Upload\Images\";
                    string uploadPath = hostingEnvironment.WebRootPath + imagePath;

                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + menuvm.Image.FileName;
                    string filePath = Path.Combine(uploadPath + uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await menuvm.Image.CopyToAsync(stream);
                    }
                }

                Menu menu = new Menu { MenuID = menuvm.MenuID };
                _context.Menus.Attach(menu);
                
                menu.CreatedBy = 1;
                menu.CreatedDate = DateTime.Now;
                menuvm.Image = null;
                _context.Entry(menu).CurrentValues.SetValues(menuvm);
                menu.Image = uniqueFileName;
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            return View(menuvm);
        }

        // POST: Menu/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MenuID,MenuTypeID,MenuName,Image,Price,Remark,UpdatedBy,UpdatedDate")] MenuViewModel vm)
        {
            if (id != vm.MenuID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    string uniqueFileName = null;
                    //FileInfo file = null;
                    //var fullPath = "";
                    string imagePath = @"\Upload\Images\";
                    string uploadPath = hostingEnvironment.WebRootPath + imagePath;

                    ////Firstly remove the image in the directory
                    //var dbData = _context.Menus.AsNoTracking().SingleOrDefault(x => x.MenuID == vm.MenuID);

                    //fullPath = Path.Combine(uploadPath + dbData.Image);
                    //file = new FileInfo(fullPath);

                    //if (file.Exists)
                    //{
                    //    GC.Collect();
                    //    GC.WaitForPendingFinalizers();
                    //    System.IO.File.Delete(fullPath);
                    //    file.Delete();
                    //}

                    //and then update with the new image
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
                    string filePath = Path.Combine(uploadPath + uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.Image.CopyToAsync(stream);
                    }

                    
                    Menu menu = new Menu { MenuID = vm.MenuID };
                    _context.Menus.Attach(menu);
                    menu.UpdatedBy = 1;
                    menu.UpdatedDate = DateTime.Now;
                    vm.Image = null;
                    _context.Entry(menu).CurrentValues.SetValues(vm);
                    menu.Image = uniqueFileName;
                    _context.SaveChanges();
                   
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenuExists(vm.MenuID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        // GET: Menu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            using (var db = _context)
            {
                var menu = await db.Menus.FindAsync(id);
                List<MenuType> menutypeList = new List<MenuType>();

                menutypeList = (from product in db.MenuTypes
                                select product).ToList();
                menutypeList.Insert(0, new MenuType { MenuTypeID = 0, MenuTypeName = "--Select Menu Type--" });
                ViewBag.ListofCountry = menutypeList;

                MenuViewModel vm = menu;


                //MenuViewModel vm = new MenuViewModel();
                //vm.MenuID = menu.MenuID;
                //vm.MenuName = menu.MenuName;
                //vm.MenuTypeID = menu.MenuTypeID;
                //vm.Price = menu.Price;
                //vm.Remark = menu.Remark;

                //string uploadPath = @"wwwroot\Upload\Images\";
                //IFormFile formFile = null;

                //Stream stmcheck = System.IO.File.OpenRead(Path.Combine(uploadPath,menu.Image));
                //try
                //{
                //    formFile = new FormFile(stmcheck,0,stmcheck.Length,null,menu.Image);
                //}
                //finally
                //{
                //    stmcheck.Close();
                //}
                //vm.Image = formFile;

                if (menu == null)
                {
                    return NotFound();
                }
                return View(vm);
            }
        }

       


        // GET: Menu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var menu = await _context.Menus.FindAsync(id);
            _context.Menus.Remove(menu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private bool MenuExists(int id)
        {
            return _context.Menus.Any(e => e.MenuID == id);
        }
    }
}
