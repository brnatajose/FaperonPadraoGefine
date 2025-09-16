using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Infrastructure.Data;
using Web.ViewModels;
using Microsoft.Extensions.Logging;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    [Authorize(Policy = "PodeEditar")]

    public class FornecedorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FornecedorController> _logger;

        public FornecedorController(
            ApplicationDbContext context,
            ILogger<FornecedorController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Fornecedor
        public async Task<IActionResult> Index()
        {
            try
            {
                var fornecedores = await _context.Fornecedores
                    .AsNoTracking()
                    .Include(f => f.Endereco)
                    .OrderBy(f => f.Nome)
                    .ToListAsync();

                return View(fornecedores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar lista de fornecedores");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a lista de fornecedores.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Fornecedor/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Fornecedor não especificado.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var fornecedor = await _context.Fornecedores
                    .AsNoTracking()
                    .Include(f => f.Endereco)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (fornecedor == null)
                {
                    TempData["ErrorMessage"] = "Fornecedor não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(fornecedor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao exibir detalhes do fornecedor {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar os detalhes do fornecedor.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Fornecedor/Create
        public IActionResult Create()
        {
            var model = new FornecedorViewModel
            {
                Contatos = new List<ContatoViewModel> { new ContatoViewModel() },
                Endereco = new EnderecoViewModel()
            };
            return View(model);
        }

        // POST: Fornecedor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FornecedorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Contatos ??= new List<ContatoViewModel> { new ContatoViewModel() };
                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var fornecedor = new Fornecedor
                {
                    Id = Guid.NewGuid(),
                    Nome = model.Nome,
                    Segmento = model.Segmento,
                    Observacoes = model.Observacoes,
                    Endereco = new Endereco
                    {
                        Id = Guid.NewGuid(),
                        Logradouro = model.Endereco.Logradouro,
                        Numero = model.Endereco.Numero,
                        Complemento = model.Endereco.Complemento,
                        Bairro = model.Endereco.Bairro,
                        Cep = model.Endereco.Cep,
                        Cidade = model.Endereco.Cidade,
                        Estado = model.Endereco.Estado
                    }
                };

                _context.Fornecedores.Add(fornecedor);

                // Processa contatos
                if (model.Contatos != null)
                {
                    foreach (var contatoVm in model.Contatos)
                    {
                        if (!string.IsNullOrWhiteSpace(contatoVm.Valor))
                        {
                            var contato = new Contato
                            {
                                Id = Guid.NewGuid(),
                                Tipo = contatoVm.Tipo,
                                Valor = contatoVm.Valor,
                                Descricao = contatoVm.Descricao,
                                FornecedorId = fornecedor.Id,
                                TipoEntidade = TipoEntidade.Fornecedor
                            };
                            _context.Contatos.Add(contato);
                        }
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Fornecedor cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Erro ao criar fornecedor");
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao salvar o fornecedor.");
                model.Contatos ??= new List<ContatoViewModel> { new ContatoViewModel() };
                return View(model);
            }
        }
        // GET: Fornecedor/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var fornecedor = await _context.Fornecedores
                .Include(f => f.Endereco)
                .Include(f => f.Contatos.Where(c => c.TipoEntidade == TipoEntidade.Fornecedor))
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fornecedor == null) return RedirectToAction(nameof(Index));

            var model = new FornecedorViewModel
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Segmento = fornecedor.Segmento,
                Observacoes = fornecedor.Observacoes,
                Endereco = new EnderecoViewModel
                {
                    Logradouro = fornecedor.Endereco.Logradouro,
                    Numero = fornecedor.Endereco.Numero,
                    Complemento = fornecedor.Endereco.Complemento,
                    Bairro = fornecedor.Endereco.Bairro,
                    Cep = fornecedor.Endereco.Cep,
                    Cidade = fornecedor.Endereco.Cidade,
                    Estado = fornecedor.Endereco.Estado
                },
                Contatos = fornecedor.Contatos?.Select(c => new ContatoViewModel
                {
                    Id = c.Id,
                    Tipo = c.Tipo,
                    Valor = c.Valor,
                    Descricao = c.Descricao
                }).ToList() ?? new List<ContatoViewModel>()
            };

            if (!model.Contatos.Any())
            {
                model.Contatos.Add(new ContatoViewModel());
            }

            return View(model);
        }
        // POST: Fornecedor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, FornecedorViewModel model)
        {
            if (id != model.Id) return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                model.Contatos ??= new List<ContatoViewModel> { new ContatoViewModel() };
                return View(model);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var fornecedor = await _context.Fornecedores
                    .Include(f => f.Endereco)
                    .Include(f => f.Contatos.Where(c => c.TipoEntidade == TipoEntidade.Fornecedor))
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (fornecedor == null) return RedirectToAction(nameof(Index));

                // Atualiza dados básicos
                fornecedor.Nome = model.Nome;
                fornecedor.Segmento = model.Segmento;
                fornecedor.Observacoes = model.Observacoes;

                // Atualiza endereço
                fornecedor.Endereco.Logradouro = model.Endereco.Logradouro;
                fornecedor.Endereco.Numero = model.Endereco.Numero;
                fornecedor.Endereco.Complemento = model.Endereco.Complemento;
                fornecedor.Endereco.Bairro = model.Endereco.Bairro;
                fornecedor.Endereco.Cep = model.Endereco.Cep;
                fornecedor.Endereco.Cidade = model.Endereco.Cidade;
                fornecedor.Endereco.Estado = model.Endereco.Estado;

                // Processa contatos
                var contatosExistentes = fornecedor.Contatos?.ToList() ?? new List<Contato>();
                var contatosParaManter = new List<Guid>();

                if (model.Contatos != null)
                {
                    foreach (var contatoVm in model.Contatos)
                    {
                        if (!string.IsNullOrWhiteSpace(contatoVm.Valor))
                        {
                            if (contatoVm.Id == Guid.Empty) // Novo contato
                            {
                                var novoContato = new Contato
                                {
                                    Id = Guid.NewGuid(),
                                    Tipo = contatoVm.Tipo,
                                    Valor = contatoVm.Valor,
                                    Descricao = contatoVm.Descricao,
                                    FornecedorId = fornecedor.Id,
                                    TipoEntidade = TipoEntidade.Fornecedor
                                };
                                _context.Contatos.Add(novoContato);
                                contatosParaManter.Add(novoContato.Id);
                            }
                            else // Contato existente
                            {
                                var contatoExistente = contatosExistentes.FirstOrDefault(c => c.Id == contatoVm.Id);
                                if (contatoExistente != null)
                                {
                                    contatoExistente.Tipo = contatoVm.Tipo;
                                    contatoExistente.Valor = contatoVm.Valor;
                                    contatoExistente.Descricao = contatoVm.Descricao;
                                    contatosParaManter.Add(contatoExistente.Id);
                                }
                            }
                        }
                    }
                }

                // Remove contatos não enviados no formulário
                var contatosParaRemover = contatosExistentes
                    .Where(c => !contatosParaManter.Contains(c.Id))
                    .ToList();

                if (contatosParaRemover.Any())
                {
                    _context.Contatos.RemoveRange(contatosParaRemover);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Fornecedor atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, $"Erro ao editar fornecedor {id}");
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao atualizar o fornecedor.");
                model.Contatos ??= new List<ContatoViewModel> { new ContatoViewModel() };
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult GetContatoTemplate(int index)
        {
            ViewData["Index"] = index;
            return PartialView("_ContatoTemplate", new ContatoViewModel());
        }
        // GET: Fornecedor/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Fornecedor não especificado.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var fornecedor = await _context.Fornecedores
                    .AsNoTracking()
                    .Include(f => f.Endereco)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (fornecedor == null)
                {
                    TempData["ErrorMessage"] = "Fornecedor não encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                return View(fornecedor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar exclusão do fornecedor {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar o fornecedor para exclusão.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Fornecedor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var fornecedor = await _context.Fornecedores
                    .Include(f => f.Endereco)
                    .Include(f => f.Contatos.Where(c => c.TipoEntidade == TipoEntidade.Fornecedor))
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (fornecedor == null)
                {
                    return NotFound();
                }

                // Remove contatos primeiro
                if (fornecedor.Contatos?.Any() == true)
                {
                    _context.Contatos.RemoveRange(fornecedor.Contatos);
                }

                // Remove endereço
                _context.Enderecos.Remove(fornecedor.Endereco);

                // Remove fornecedor
                _context.Fornecedores.Remove(fornecedor);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Fornecedor excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, $"Erro ao excluir fornecedor {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao excluir o fornecedor.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool FornecedorExists(Guid id)
        {
            return _context.Fornecedores.Any(e => e.Id == id);
        }
    }
}