using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionExpedientes.Data;
using GestionExpedientes.Models;

namespace GestionExpedientes.Controllers
{
    public class AlumnosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlumnosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Alumnos
        public async Task<IActionResult> Index()
        {
            return View(await _context.Alumnos.ToListAsync());
        }

        // GET: Alumnos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos
                .FirstOrDefaultAsync(m => m.AlumnoId == id);
            if (alumno == null)
            {
                return NotFound();
            }

            return View(alumno);
        }

        // GET: Alumnos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Alumnos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlumnoId,Nombre,Apellido,Email,FechaRegistro")] Alumno alumno)
        {
            if (ModelState.IsValid)
            {
                _context.Add(alumno);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(alumno);
        }

        // GET: Alumnos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null)
            {
                return NotFound();
            }
            return View(alumno);
        }

        // POST: Alumnos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AlumnoId,Nombre,Apellido,Email,FechaRegistro")] Alumno alumno)
        {
            if (id != alumno.AlumnoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(alumno);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlumnoExists(alumno.AlumnoId))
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
            return View(alumno);
        }

        // GET: Alumnos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos
                .FirstOrDefaultAsync(m => m.AlumnoId == id);
            if (alumno == null)
            {
                return NotFound();
            }

            return View(alumno);
        }

        // POST: Alumnos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno != null)
            {
                _context.Alumnos.Remove(alumno);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AlumnoExists(int id)
        {
            return _context.Alumnos.Any(e => e.AlumnoId == id);
        }
        // GET: Alumnos/Promedios
        public async Task<IActionResult> Promedios()
        {
            var alumnosConPromedios = await _context.Alumnos
                .Include(a => a.Expedientes)
                .Select(alumno => new
                {
                    Alumno = alumno,
                    Promedio = alumno.Expedientes.Any() ?
                              alumno.Expedientes.Average(e => e.NotaFinal) : 0,
                    TotalMaterias = alumno.Expedientes.Count
                })
                .ToListAsync();

            // Calcular métricas adicionales para el dashboard
            var promedios = alumnosConPromedios.Select(x => x.Promedio).ToList();

            ViewBag.Promedios = alumnosConPromedios;
            ViewBag.TotalAlumnos = await _context.Alumnos.CountAsync();
            ViewBag.TotalMaterias = await _context.Materias.CountAsync();
            ViewBag.PromedioGeneral = promedios.Any() ? promedios.Average() : 0;
            ViewBag.MejorPromedio = promedios.Any() ? promedios.Max() : 0;

            // Distribución por niveles
            ViewBag.Sobresalientes = alumnosConPromedios.Count(x => x.Promedio >= 90);
            ViewBag.BuenRendimiento = alumnosConPromedios.Count(x => x.Promedio >= 70 && x.Promedio < 90);
            ViewBag.NecesitaMejorar = alumnosConPromedios.Count(x => x.Promedio >= 60 && x.Promedio < 70);
            ViewBag.BajoRendimiento = alumnosConPromedios.Count(x => x.Promedio < 60);

            return View();
        }
    }
}

