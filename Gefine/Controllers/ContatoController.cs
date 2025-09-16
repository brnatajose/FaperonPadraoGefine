using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    [Authorize(Policy = "PodeEditar")]

    public class ContatoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ContatoController> _logger;
        private readonly IUserSindicatoService _sindicatoService;


        public ContatoController(
            ApplicationDbContext context,
            ILogger<ContatoController> logger, IUserSindicatoService sindicatoService)
        {
            _context = context;
            _sindicatoService = sindicatoService;
            _logger = logger;
        }

        // GET: Contato
        public async Task<IActionResult> Index()
        {
            try
            {
                var contatos = await _context.Contatos
                    .AsNoTracking().Where(x => x.EntidadeId == User.GetSindicatoId())
                    .OrderBy(c => c.Tipo)
                    .ThenBy(c => c.Valor)
                    .ToListAsync();

                return View(contatos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar lista de contatos");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a lista de contatos.";
                return RedirectToAction("Index", "Home");
            }
        }


        // GET: Contato/Create
        public IActionResult Create()
        {
            return View(new Contato());
        }

        // POST: Contato/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Tipo,Valor,Descricao")] Contato contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    contato.Id = Guid.NewGuid();
                    contato.EntidadeId = User.GetSindicatoId();
                    _context.Add(contato);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Contato cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar novo contato");
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao salvar o contato. Tente novamente.");
            }

            return View(contato);
        }

        // GET: Contato/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Contato não especificado.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var contato = await _context.Contatos.FindAsync(id);


                if (contato == null)
                {
                    TempData["ErrorMessage"] = "Contato não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(contato);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar edição do contato {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar o contato para edição.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Contato/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Tipo,Valor,Descricao")] Contato contato)
        {
            if (id != contato.Id)
            {
                TempData["ErrorMessage"] = "Contato não encontrado.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(contato);
            }

            try
            {
                contato.EntidadeId = User.GetSindicatoId();

                _context.Update(contato);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Contato atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!ContatoExists(contato.Id))
                {
                    TempData["ErrorMessage"] = "Contato não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogError(ex, $"Erro de concorrência ao editar contato {id}");
                ModelState.AddModelError(string.Empty, "O registro foi modificado por outro usuário. Recarregue os dados e tente novamente.");
                return View(contato);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao editar contato {id}");
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao atualizar o contato. Tente novamente.");
                return View(contato);
            }
        }

        // GET: Contato/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Contato não especificado.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var contato = await _context.Contatos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (contato == null)
                {
                    TempData["ErrorMessage"] = "Contato não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(contato);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar exclusão do contato {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar o contato para exclusão.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Contato/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                var contato = await _context.Contatos.FindAsync(id);

                if (contato == null)
                {
                    TempData["ErrorMessage"] = "Contato não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Contatos.Remove(contato);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Contato excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Erro ao excluir contato {id} - Possível uso em outras entidades");
                TempData["ErrorMessage"] = "Não é possível excluir este contato pois está sendo utilizado por outras entidades.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao excluir contato {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao excluir o contato. Tente novamente.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool ContatoExists(Guid id)
        {
            return _context.Contatos.Any(e => e.Id == id);
        }
    }
}