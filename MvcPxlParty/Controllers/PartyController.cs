
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCPxlParty.Models;
using MVCPxlParty.Data;

public class PartyController : Controller
{
    private readonly PartyContext _context;

    public PartyController(PartyContext context)
    {
        _context = context;
    }

    // GET: PARTYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Parties.ToListAsync());
    }

    // GET: PARTYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var party = await _context.Parties
            .FirstOrDefaultAsync(m => m.Id == id);
        if (party == null)
        {
            return NotFound();
        }

        return View(party);
    }

    // GET: PARTYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PARTYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,EventName,PartyDate")] Party party)
    {
        if (ModelState.IsValid)
        {
            _context.Add(party);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(party);
    }

    // GET: PARTYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var party = await _context.Parties.FindAsync(id);
        if (party == null)
        {
            return NotFound();
        }
        return View(party);
    }

    // POST: PARTYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,EventName,PartyDate")] Party party)
    {
        if (id != party.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(party);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PartyExists(party.Id))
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
        return View(party);
    }

    // GET: PARTYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var party = await _context.Parties
            .FirstOrDefaultAsync(m => m.Id == id);
        if (party == null)
        {
            return NotFound();
        }

        return View(party);
    }

    // POST: PARTYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var party = await _context.Parties.FindAsync(id);
        if (party != null)
        {
            _context.Parties.Remove(party);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PartyExists(int? id)
    {
        return _context.Parties.Any(e => e.Id == id);
    }
}
