using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HMS.Models;
using HMS.ViewModel;

namespace HMS.Controllers
{
    public class MenuTypeController : Controller
    {
        private readonly DatabaseContext _context;

        public MenuTypeController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: MenuType
        public async Task<IActionResult> Index()
        {
            var vm = (from m in _context.MenuTypes
                      select new MenuTypeViewModel
                      {
                          MenuTypeID = m.MenuTypeID,
                          MenuTypeName = m.MenuTypeName,
                          Active = m.Active
                      }).ToList();

            return View(vm);
            //return View(await _context.MenuTypes.ToListAsync());

        }


        // GET: MenuType/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MenuType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MenuTypeID,MenuTypeName,Active,CreatedBy,CreatedDate")] MenuType menuType)
        {
            if (ModelState.IsValid)
            {
                menuType.CreatedBy = 1;
                menuType.CreatedDate = DateTime.Now;

                _context.Add(menuType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(menuType);
        }

        // GET: MenuType/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menuType = await _context.MenuTypes.FindAsync(id);
            MenuTypeViewModel vm = menuType;

            if (menuType == null)
            {
                return NotFound();
            }
            return View(vm);
        }

        // POST: MenuType/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MenuTypeID,MenuTypeName,Active,UpdatedBy,UpdatedDate")]  MenuTypeViewModel menuType)
        {
            if (id != menuType.MenuTypeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    MenuType menu = new MenuType { MenuTypeID = menuType.MenuTypeID };
                    _context.MenuTypes.Attach(menu);
                    menu.UpdatedBy = 1;
                    menu.UpdatedDate = DateTime.Now;
                    _context.Entry(menu).CurrentValues.SetValues(menuType);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenuTypeExists(menuType.MenuTypeID))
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
            return View(menuType);
        }

        // GET: MenuType/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var menu = _context.Menus.Where(s=>s.MenuTypeID==id).ToList();
            if (menu.Count == 0)
            { 
                var menutype = await _context.MenuTypes.FindAsync(id);
                _context.MenuTypes.Remove(menutype);
                await _context.SaveChangesAsync();
                TempData["msg"] = "success";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MenuTypeExists(int id)
        {
            return _context.MenuTypes.Any(e => e.MenuTypeID == id);
        }
    }
}
