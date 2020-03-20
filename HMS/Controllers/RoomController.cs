using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HMS.Models;
using HMS.ViewModel;


namespace HMS.Controllers
{
    public class RoomController : Controller
    {
        private readonly DatabaseContext _context;

        public RoomController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: Room
        public async Task<IActionResult> Index()
        {
            var vm = (from ep in _context.Room
                      join e in _context.RoomTypes on ep.RoomTypeID equals e.RoomType_ID
                      select new RoomViewModel
                      {
                          RoomTypeName = e.RoomType_Name,
                          RoomName = ep.RoomName,
                          RoomID = ep.RoomID,
                          RoomCode = ep.RoomCode,
                          NoOfBedRoom = ep.NoOfBedRoom,
                          NoOfBed = ep.NoOfBed
                      }).ToList();
            return View(vm);
        }

        // GET: Room/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Room
                .FirstOrDefaultAsync(m => m.RoomID == id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // GET: Room/Create
        public IActionResult Create()
        {
            //    Room roomModel = new Room();
            //    roomModel.RoomTypeCollection = new List<RoomType>();
            //    return View(roomModel);

            List<RoomType> roomtypeList = new List<RoomType>();

            roomtypeList = (from product in _context.RoomTypes
                            where product.Active== true
                            select product).ToList();
            roomtypeList.Insert(0, new RoomType { RoomType_ID = 0, RoomType_Name = "--Select Room Type--" });
            ViewBag.ListofCountry = roomtypeList;


            return View();
        }

        // POST: Room/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoomID,RoomTypeID,RoomName,RoomCode,NoOfBed,NoOfBedRoom,NoOfBathroom,ExtraBed,PoolView,MountainView,GardenView,SeaView")] Room room)
        {
            if (ModelState.IsValid)
            {
                
                int selec = room.RoomTypeID;

                ViewBag.SelectedValue = room.RoomTypeID;

                if (room.RoomTypeID == 0)
                {
                    ModelState.AddModelError("", "Please select room type.");
                    return View(room);
                }
                else
                {
                    _context.Add(room);
                    await _context.SaveChangesAsync();

                    //List<RoomType> roomtypeList = new List<RoomType>();

                    //roomtypeList = (from product in _context.RoomTypes
                    //                select product).ToList();
                    //roomtypeList.Insert(0, new RoomType { RoomType_ID = 0, RoomType_Name = "--Select Room Type--" });
                    //ViewBag.ListofCountry = roomtypeList;
                    return RedirectToAction(nameof(Index));
                }
                
            }
            return View(room);
        }

        // GET: Room/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Room.FindAsync(id);
            List<RoomType> roomtypeList = new List<RoomType>();

            roomtypeList = (from product in _context.RoomTypes
                            where product.Active == true
                            select product).ToList();
            roomtypeList.Insert(0, new RoomType { RoomType_ID = 0, RoomType_Name = "--Select Room Type--" });
            ViewBag.ListofCountry = roomtypeList;

            if (room == null)
            {
                return NotFound();
            }
            return View(room);
        }

        // POST: Room/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RoomID,RoomTypeID,RoomName,RoomCode,NoOfBed,NoOfBedRoom,NoOfBathroom,ExtraBed,PoolView,MountainView,GardenView,SeaView")] Room room)
        {
            if (id != room.RoomID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(room);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RoomExists(room.RoomID))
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
            return View(room);
        }

        // GET: Room/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var room = await _context.Room.FindAsync(id);
            _context.Room.Remove(room);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

       

        private bool RoomExists(int id)
        {
            return _context.Room.Any(e => e.RoomID == id);
        }
    }
}
