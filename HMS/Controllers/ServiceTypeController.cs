using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HMS.Models;
using HMS.ViewModels;

namespace HMS.Controllers
{
    public class ServiceTypeController : Controller
    {
        private readonly DatabaseContext _context;

        public ServiceTypeController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: ServiceType
        public async Task<IActionResult> Index()
        {
            var vm = (from m in _context.ServiceTypes
                      select new ServiceTypeViewModel
                      {
                          ServiceTypeID = m.ServiceTypeID,
                          ServiceTypeName = m.ServiceTypeName,
                          Active = m.Active
                      }).ToList();

            return View(vm);
        }

        
        

        // GET: ServiceType/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ServiceType/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ServiceTypeID,ServiceTypeName,Active,CreatedBy,CreatedDate")] ServiceType serviceType)
        {
            if (ModelState.IsValid)
            {
                serviceType.CreatedBy = 1;
                serviceType.CreatedDate = DateTime.Now;

                _context.Add(serviceType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(serviceType);
        }

        // GET: ServiceType/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceType = await _context.ServiceTypes.FindAsync(id);
            ServiceTypeViewModel vm = serviceType;
            if (serviceType == null)
            {
                return NotFound();
            }
            return View(vm);
        }

        // POST: ServiceType/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ServiceTypeID,ServiceTypeName,Active,UpdatedBy,UpdatedDate")] ServiceType serviceType)
        {
            if (id != serviceType.ServiceTypeID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    ServiceType service = new ServiceType { ServiceTypeID = serviceType.ServiceTypeID };
                    _context.ServiceTypes.Attach(service);
                    service.UpdatedBy = 1;
                    service.UpdatedDate = DateTime.Now;
                    _context.Entry(service).CurrentValues.SetValues(serviceType);
                    _context.SaveChanges();

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceTypeExists(serviceType.ServiceTypeID))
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
            return View(serviceType);
        }

        // POST: ServiceType/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var servicetype = await _context.ServiceTypes.FindAsync(id);
            _context.ServiceTypes.Remove(servicetype);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServiceTypeExists(int id)
        {
            return _context.ServiceTypes.Any(e => e.ServiceTypeID == id);
        }
    }
}
