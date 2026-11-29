using Microsoft.AspNetCore.Mvc;
using MVCPxlParty.ViewModels;

namespace MVCPxlParty.Controllers
{
    public class AccountController : Controller
    {
        #region Login
        public IActionResult Login()
        {  return View(); }
        [HttpPost]
        public IActionResult Login(LoginViewModel login)
        { return View(); }
        #endregion
        #region Register
        public IActionResult Register()
        { return View(); }
        [HttpPost]
        public IActionResult Register(RegisterViewModel register)
        { return View(); }
        #endregion
    }
}
