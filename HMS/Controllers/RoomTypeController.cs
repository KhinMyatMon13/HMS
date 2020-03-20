using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HMS.Models;

namespace HMS.Controllers
{
    public class RoomTypeController : Controller
    {
        private readonly DatabaseContext _context;

        public RoomTypeController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: RoomType
        public async Task<IActionResult> Index()
        {
            return View(await _context.RoomTypes.ToListAsync());
        }

      

        // GET: RoomType/Create
        public IActionResult AddorEdit(int id=0)
        {
            if (id == 0)
                return View(new RoomType());
            else
                return View(_context.RoomTypes.Find(id));
        }

        // POST: RoomType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddorEdit([Bind("RoomType_ID,RoomType_Name,Active")] RoomType roomType)
        {
            if (ModelState.IsValid)
            {
                if(roomType.RoomType_ID==0)
                    _context.Add(roomType);
                else
                    _context.Update(roomType);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

       
        // GET: RoomType/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var roomtype = await _context.RoomTypes.FindAsync(id);
            _context.RoomTypes.Remove(roomtype);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
