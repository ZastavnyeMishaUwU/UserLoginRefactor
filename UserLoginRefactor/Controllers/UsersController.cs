using Microsoft.AspNetCore.Mvc;
using UserLoginRefactor.Models;
using UserLoginRefactor.Services;

namespace UserLoginRefactor.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserService userService;

        public UsersController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<User> users = userService.GetAll();

            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            User? existingUser = userService.GetByEmail(model.Email);

            if (existingUser != null)
            {
                ViewBag.Message = "Користувач з таким Email вже існує";
                return View(model);
            }

            userService.Add(model);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool isSuccess = userService.LoginByPasswordHash(
                model.Email,
                model.Password,
                out User? user);

            if (!isSuccess || user == null)
            {
                ViewBag.Message = "Невірний Email або пароль";
                return View(model);
            }

            ViewBag.Message = "OK";

            return View("LoginResult", user);
        }

        [HttpGet]
        public IActionResult LoginByInitialPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LoginByInitialPassword(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool isSuccess = userService.LoginByInitialPassword(
                model.Email,
                model.Password,
                out User? user);

            if (!isSuccess || user == null)
            {
                ViewBag.Message = "Перевірка за початковим паролем не пройдена";
                return View(model);
            }

            ViewBag.Message = "OK";

            return View("LoginResult", user);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            User? user = userService.GetById(id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
    }
}