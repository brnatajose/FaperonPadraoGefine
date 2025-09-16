using Microsoft.AspNetCore.Authorization;
using Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.ViewModels;
using Infrastructure.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Rendering;
using Core.Enums;
namespace Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Usuario> _signInManager;
        private readonly UserManager<Usuario> _userManager;
        private readonly ILogger<AccountController> _logger;
        private readonly ApplicationDbContext _context;

        public AccountController(
            SignInManager<Usuario> signInManager,
            UserManager<Usuario> userManager,
            ILogger<AccountController> logger,
            ApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl ?? Url.Content("~/");
            return View();
        }
        [Authorize(Policy = "AdminOrFaperon")]

        [HttpGet]
        public IActionResult Index()
        {
            var usuarios = _userManager.Users
            .Include(u => u.Sindicato)
            .ToList();

            return View(usuarios);
        }
        [Authorize(Policy = "AdminOrFaperon")]

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                NomeCompleto = user.NomeCompleto,
                Email = user.Email,
                SindicatoId = user.SindicatoId,
                TipoUsuario = user.TipoUsuario,
                Sindicatos = await GetSindicatosAsync()
            };

            return View(model);
        }
        [Authorize(Policy = "AdminOrFaperon")]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Sindicatos = await GetSindicatosAsync();
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            // Atualiza propriedades básicas
            user.NomeCompleto = model.NomeCompleto;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.SindicatoId = model.SindicatoId;
            user.TipoUsuario = model.TipoUsuario;

            // Atualiza o usuário
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                model.Sindicatos = await GetSindicatosAsync();
                return View(model);
            }

            // Atualiza a senha se fornecida
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var removePasswordResult = await _userManager.RemovePasswordAsync(user);
                if (removePasswordResult.Succeeded)
                {
                    var addPasswordResult = await _userManager.AddPasswordAsync(user, model.NewPassword);
                    if (!addPasswordResult.Succeeded)
                    {
                        foreach (var error in addPasswordResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        model.Sindicatos = await GetSindicatosAsync();
                        return View(model);
                    }
                }
            }

            // Atualiza roles
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, model.TipoUsuario.ToString());

            TempData["SuccessMessage"] = "Usuário atualizado com sucesso!";
            return RedirectToAction("Index"); // Você precisará criar esta action
        }

        private async Task<List<SelectListItem>> GetSindicatosAsync()
        {
            return await _context.Sindicatos
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Nome
                })
                .ToListAsync();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Tenta encontrar por email ou username
                var user = await _userManager.FindByEmailAsync(model.Email) ??
                           await _userManager.FindByNameAsync(model.Email);

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Credenciais inválidas");
                    return View(model);
                }

                if (_userManager.Options.SignIn.RequireConfirmedEmail && !user.EmailConfirmed)
                {
                    ModelState.AddModelError(string.Empty, "Por favor, confirme seu email antes de fazer login");
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    await HttpContext.Session.LoadAsync(); // Garante sessão carregada

                    if (user.SindicatoId != Guid.Empty)
                    {
                        await AddSindicatoClaim(user);
                        await SetSindicatoContext(user.SindicatoId);
                    }

                    _logger.LogInformation("User {UserId} logged in.", user.Id);
                    return LocalRedirect(returnUrl);
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account {UserId} locked out.", user.Id);
                    return RedirectToPage("./Lockout");
                }

                ModelState.AddModelError(string.Empty, "Credenciais inválidas");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for {Email}. Error: {Error}",
                    model.Email, ex.Message);
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao processar seu login");
                return View(model);
            }
        }

        private async Task AddSindicatoClaim(Usuario user)
        {
            var claims = new[]
            {
        new Claim("SindicatoId", user.SindicatoId.ToString()),
        new Claim("SindicatoNome",
            (await _context.Sindicatos.FindAsync(user.SindicatoId))?.Nome ?? "")
    };

            await _userManager.AddClaimsAsync(user, claims);
        }


        private async Task SetSindicatoContext(Guid sindicatoId)
        {
            var sindicato = await _context.Sindicatos
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == sindicatoId);

            if (sindicato != null)
            {
                // Store in HttpContext.Items for current request
                HttpContext.Items["SindicatoId"] = sindicato.Id.ToString();

                // Store in session for subsequent requests
                HttpContext.Session.SetString("SindicatoId", sindicato.Id.ToString());
                HttpContext.Session.SetString("SindicatoNome", sindicato.Nome);

                // Add to ViewData for immediate view access
                ViewData["SindicatoNome"] = sindicato.Nome;
            }
        }

       

        [HttpPost]
        [Authorize(Policy = "AdminOrFaperon")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            

            if (!ModelState.IsValid)
            {
                ViewBag.Sindicatos = _context.Sindicatos
                    .Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = s.Nome
                    })
                    .ToList();
                return View(model);
            }

            var user = new Usuario
            {
                NomeCompleto = model.NomeCompleto,
                Email = model.Email,
                UserName = model.Email,
                SindicatoId = model.SindicatoId,
                TipoUsuario = model.TipoUsuario,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.TipoUsuario.ToString());

                _logger.LogInformation("Novo usuário criado por {CurrentUserId}: {Email}", currentUser.Id, model.Email);
                TempData["SuccessMessage"] = "Usuário criado com sucesso!";
                return RedirectToAction("Index");
            }

            
            return View(model);
        }
        [Authorize(Policy = "AdminOrFaperon")]
        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Sindicatos = _context.Sindicatos
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Nome
                })
                .ToList();

            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var model = MapToEditProfileViewModel(user);

            if (user.SindicatoId != Guid.Empty)
            {
                var sindicato = await _context.Sindicatos
                    .FirstOrDefaultAsync(s => s.Id == user.SindicatoId);

                model.Sindicato = sindicato?.Nome ?? "Nenhum sindicato associado";
            }
            else
            {
                model.Sindicato = "Nenhum sindicato associado";
            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            user.NomeCompleto = model.NomeCompleto;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                // Refresh sign-in to update claims if email changed
                await _signInManager.RefreshSignInAsync(user);
                TempData["Success"] = "Perfil atualizado com sucesso!";
                return RedirectToAction(nameof(EditProfile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            // Clear session data
            HttpContext.Session.Remove("SindicatoId");
            HttpContext.Session.Remove("SindicatoNome");

            _logger.LogInformation("User logged out.");
            return RedirectToAction("Index", "Home");
        }

        // Helper methods
        private static EditProfileViewModel MapToEditProfileViewModel(Usuario user) => new()
        {
            Id = user.Id,
            NomeCompleto = user.NomeCompleto,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            UserName = user.UserName,
            SindicatoId = user.SindicatoId
        };

    }
}