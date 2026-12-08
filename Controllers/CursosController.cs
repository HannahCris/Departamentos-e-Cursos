using Academico.Data;
using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers
{
    public class CursosController : Controller
    {
        private readonly AcademicoContext _context;
        public CursosController(AcademicoContext context) => _context = context;

        private void PopularDepartamentos(long? selecionado = null)
            => ViewData["DepartamentoId"] = new SelectList(
                _context.Departamentos.OrderBy(d => d.Nome), "Id", "Nome", selecionado);

        public async Task<IActionResult> Index()
            => View(await _context.Cursos
                .Include(c => c.Departamento)
                .OrderBy(c => c.Nome)
                .ToListAsync());

        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Cursos
                .Include(c => c.Departamento).ThenInclude(d => d!.Instituicao)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            PopularDepartamentos();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,CargaHoraria,DepartamentoId")] Curso curso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(curso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopularDepartamentos(curso.DepartamentoId);
            return View(curso);
        }

        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Cursos.FindAsync(id);
            if (item == null) return NotFound();
            PopularDepartamentos(item.DepartamentoId);
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,Nome,CargaHoraria,DepartamentoId")] Curso curso)
        {
            if (id != curso.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(curso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Cursos.AnyAsync(c => c.Id == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopularDepartamentos(curso.DepartamentoId);
            return View(curso);
        }

        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Cursos
                .Include(c => c.Departamento)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var item = await _context.Cursos.FindAsync(id);
            if (item != null)
            {
                _context.Cursos.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
