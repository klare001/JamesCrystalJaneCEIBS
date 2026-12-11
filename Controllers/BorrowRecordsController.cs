using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowRecords
                .Include(b => b.Borrower)
                .Include(b => b.Equipment)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
            return View(records);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new BorrowRecord { BorrowDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowRecord record)
        {
            var equipment = await _context.Equipments.FindAsync(record.EquipmentId);

            if (equipment == null)
            {
                ModelState.AddModelError(nameof(record.EquipmentId), "Selected equipment was not found.");
            }
            else
            {
                if (!equipment.IsOperational)
                {
                    ModelState.AddModelError(string.Empty, $"Cannot borrow '{equipment.ItemName}' because it is currently Under Repair.");
                }

                if (equipment.AvailableStock < record.Quantity)
                {
                    ModelState.AddModelError(nameof(record.Quantity),
                        $"Insufficient stock. Only {equipment.AvailableStock} unit(s) available.");
                }
            }

            if (ModelState.IsValid && equipment != null)
            {
                equipment.AvailableStock -= record.Quantity;
                record.IsReturned = false;

                _context.BorrowRecords.Add(record);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(record.BorrowerId, record.EquipmentId);
            return View(record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (record == null) return NotFound();

            if (!record.IsReturned && record.Equipment != null)
            {
                record.IsReturned = true;
                record.Equipment.AvailableStock = Math.Min(
                    record.Equipment.TotalQuantity,
                    record.Equipment.AvailableStock + record.Quantity);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? borrowerId = null, int? equipmentId = null)
        {
            ViewData["BorrowerId"] = new SelectList(
                await _context.Borrowers.OrderBy(b => b.FullName).ToListAsync(),
                "Id",
                "FullName",
                borrowerId);

            var equipmentItems = await _context.Equipments
                .OrderBy(e => e.ItemName)
                .Select(e => new
                {
                    e.Id,
                    Display = $"{e.AssetTag} - {e.ItemName} (Avail: {e.AvailableStock}, {(e.IsOperational ? "Operational" : "Under Repair")})"
                })
                .ToListAsync();

            ViewData["EquipmentId"] = new SelectList(equipmentItems, "Id", "Display", equipmentId);
        }
    }
}