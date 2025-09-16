using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    [Authorize(Policy = "PodeEditarFinanceiro")]

    public class EventoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EventoController> _logger;

        public EventoController(ApplicationDbContext context, ILogger<EventoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Evento
        public async Task<IActionResult> Index()
        {
            try
            {
                var eventos = await _context.Eventos
                    .Include(e => e.Sindicato)
                    .AsNoTracking()
                    .ToListAsync();

                return View(eventos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar eventos");
                TempData["ErrorMessage"] = "Erro ao carregar lista de eventos";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Evento/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var evento = await _context.Eventos
                    .Include(e => e.Sindicato)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (evento == null)
                {
                    TempData["ErrorMessage"] = "Evento não encontrado";
                    return RedirectToAction(nameof(Index));
                }

                return View(evento);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao visualizar evento {id}");
                TempData["ErrorMessage"] = "Erro ao visualizar evento";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Evento/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                Evento evento = new Evento
                {
                    SindicatoId = User.GetSindicatoId()
                };


                return View(evento);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar formulário de criação");
                TempData["ErrorMessage"] = "Erro ao carregar formulário";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Evento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evento evento)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    evento.Id = Guid.NewGuid();
                    evento.SindicatoId = User.GetSindicatoId();
                    _context.Add(evento);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Evento criado com sucesso";
                    return RedirectToAction(nameof(Details), new { id = evento.Id });
                }

                ViewBag.Sindicatos = await _context.Sindicatos
                    .AsNoTracking()
                    .ToListAsync();

                return View(evento);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar evento");
                TempData["ErrorMessage"] = "Erro ao criar evento";

                ViewBag.Sindicatos = await _context.Sindicatos
                    .AsNoTracking()
                    .ToListAsync();

                return View(evento);
            }
        }

        // GET: Evento/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var evento = await _context.Eventos.FindAsync(id);
                if (evento == null)
                {
                    TempData["ErrorMessage"] = "Evento não encontrado";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Sindicatos = await _context.Sindicatos
                    .AsNoTracking()
                    .ToListAsync();

                return View(evento);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao editar evento {id}");
                TempData["ErrorMessage"] = "Erro ao carregar edição";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Evento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Evento evento)
        {
            if (id != evento.Id)
            {
                TempData["ErrorMessage"] = "ID do evento não corresponde";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (ModelState.IsValid)
                {
                    _context.Update(evento);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Evento atualizado com sucesso";
                    return RedirectToAction(nameof(Details), new { id = evento.Id });
                }

                ViewBag.Sindicatos = await _context.Sindicatos
                    .AsNoTracking()
                    .ToListAsync();

                return View(evento);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!EventoExists(evento.Id))
                {
                    TempData["ErrorMessage"] = "Evento não encontrado";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogError(ex, $"Conflito de concorrência ao editar evento {id}");
                TempData["ErrorMessage"] = "Evento foi modificado por outro usuário. Recarregue e tente novamente";
                return RedirectToAction(nameof(Edit), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar evento {id}");
                TempData["ErrorMessage"] = "Erro ao atualizar evento";

                ViewBag.Sindicatos = await _context.Sindicatos
                    .AsNoTracking()
                    .ToListAsync();

                return View(evento);
            }
        }

        // GET: Evento/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var evento = await _context.Eventos
                    .Include(e => e.Sindicato)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (evento == null)
                {
                    TempData["ErrorMessage"] = "Evento não encontrado";
                    return RedirectToAction(nameof(Index));
                }

                return View(evento);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar exclusão do evento {id}");
                TempData["ErrorMessage"] = "Erro ao carregar exclusão";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Evento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                var evento = await _context.Eventos.FindAsync(id);
                if (evento != null)
                {
                    _context.Eventos.Remove(evento);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Evento excluído com sucesso";
                }
                else
                {
                    TempData["ErrorMessage"] = "Evento não encontrado";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao excluir evento {id}");
                TempData["ErrorMessage"] = "Erro ao excluir evento. Pode haver dependências.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        private bool EventoExists(Guid id)
        {
            return _context.Eventos.Any(e => e.Id == id);
        }
    }
}