using Academico.Data;
using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers
{
    public class DepartamentosController : Controller
    {
        private readonly AcademicoContext _context;
        public DepartamentosController(AcademicoContext context) => _context = context;

        private void PopularInstituicoes(long? selecionada = null)
            => ViewData["InstituicaoId"] = new SelectList(
                _context.Instituicoes.OrderBy(i => i.Nome), "Id", "Nome", selecionada);

        public async Task<IActionResult> Index()
            => View(await _context.Departamentos
                .Include(d => d.Instituicao)
                .OrderBy(d => d.Nome)
                .ToListAsync());

        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departamentos
                .Include(d => d.Instituicao)
                .Include(d => d.Cursos)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create()
        {
            PopularInstituicoes();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,InstituicaoId")] Departamento departamento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(departamento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopularInstituicoes(departamento.InstituicaoId);
            return View(departamento);
        }

        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departamentos.FindAsync(id);
            if (item == null) return NotFound();
            PopularInstituicoes(item.InstituicaoId);
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,Nome,InstituicaoId")] Departamento departamento)
        {
            if (id != departamento.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(departamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Departamentos.AnyAsync(d => d.Id == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopularInstituicoes(departamento.InstituicaoId);
            return View(departamento);
        }

        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();
            var item = await _context.Departamentos
                .Include(d => d.Instituicao)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var item = await _context.Departamentos.FindAsync(id);
            if (item != null)
            {
                _context.Departamentos.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
