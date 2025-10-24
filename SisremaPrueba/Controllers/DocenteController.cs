using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisremaPrueba.Models;
using SistemaEmpresarial.Data;

namespace SisremaPrueba.Controllers
{
    public class DocenteController : Controller
    {
        private readonly AppDbContext _context;

        public DocenteController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Docente
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Docentes.Include(d => d.MODALIDADCONTRATO).Include(d => d.SEXO);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Docente/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes
                .Include(d => d.MODALIDADCONTRATO)
                .Include(d => d.SEXO)
                .FirstOrDefaultAsync(m => m.IDDOCENTE == id);
            if (docente == null)
            {
                return NotFound();
            }

            return View(docente);
        }

        // GET: Docente/Create
        public IActionResult Create()
        {
            ViewData["IDMODALIDADCONTRATO"] = new SelectList(_context.ModalidadContratos, "IDMODALIDADCONTRATO", "DESCRIPCION");
            ViewData["IIDSEXO"] = new SelectList(_context.Genero, "IIDSEXO", "NOMBRE");
            return View();
        }

        // POST: Docente/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IDDOCENTE,NOMBRE,APPATERNO,APMATERNO,IIDSEXO,DIRECCION,TELEFONOCELULAR,TELEFONOFIJO,EMAIL,FECHACONTRATO,IDMODALIDADCONTRATO,BMODALIDAD")] Docente docente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(docente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IDMODALIDADCONTRATO"] = new SelectList(_context.ModalidadContratos, "IDMODALIDADCONTRATO", "DESCRIPCION", docente.IDMODALIDADCONTRATO);
            ViewData["IIDSEXO"] = new SelectList(_context.Genero, "IIDSEXO", "NOMBRE", docente.IIDSEXO);
            return View(docente);
        }

        // GET: Docente/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes.FindAsync(id);
            if (docente == null)
            {
                return NotFound();
            }
            ViewData["IDMODALIDADCONTRATO"] = new SelectList(_context.ModalidadContratos, "IDMODALIDADCONTRATO", "DESCRIPCION", docente.IDMODALIDADCONTRATO);
            ViewData["IIDSEXO"] = new SelectList(_context.Genero, "IIDSEXO", "NOMBRE", docente.IIDSEXO);
            return View(docente);
        }

        // POST: Docente/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IDDOCENTE,NOMBRE,APPATERNO,APMATERNO,IIDSEXO,DIRECCION,TELEFONOCELULAR,TELEFONOFIJO,EMAIL,FECHACONTRATO,IDMODALIDADCONTRATO,BMODALIDAD")] Docente docente)
        {
            if (id != docente.IDDOCENTE)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(docente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocenteExists(docente.IDDOCENTE))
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
            ViewData["IDMODALIDADCONTRATO"] = new SelectList(_context.ModalidadContratos, "IDMODALIDADCONTRATO", "DESCRIPCION", docente.IDMODALIDADCONTRATO);
            ViewData["IIDSEXO"] = new SelectList(_context.Genero, "IIDSEXO", "NOMBRE", docente.IIDSEXO);
            return View(docente);
        }

        // GET: Docente/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var docente = await _context.Docentes
                .Include(d => d.MODALIDADCONTRATO)
                .Include(d => d.SEXO)
                .FirstOrDefaultAsync(m => m.IDDOCENTE == id);
            if (docente == null)
            {
                return NotFound();
            }

            return View(docente);
        }

        // POST: Docente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var docente = await _context.Docentes.FindAsync(id);
            if (docente != null)
            {
                _context.Docentes.Remove(docente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocenteExists(int id)
        {
            return _context.Docentes.Any(e => e.IDDOCENTE == id);
        }
    }
}
