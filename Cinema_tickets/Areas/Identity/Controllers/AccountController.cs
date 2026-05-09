using Cinema_tickets.Models;
using Cinema_tickets.Repository;
using Cinema_tickets.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using NuGet.Common;

namespace Cinema_tickets.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signManager;
        private readonly IEmailSender _emailSender;
        private readonly IRepository<ApplicationUserOTP> _applicationUserOtpRepository;


        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signManager, IEmailSender emailSender, IRepository<ApplicationUserOTP> applicationUserOtpRepository)
        {
            _userManager = userManager;
            _signManager = signManager;
            _emailSender = emailSender;
            _applicationUserOtpRepository = applicationUserOtpRepository;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterAsync(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }
            ApplicationUser user = new ApplicationUser()
            {
                Name = registerVM.Name,
                Address = registerVM.Address,
                Email = registerVM.EmailAddress,
                UserName = registerVM.UserName
            };
            var result = await _userManager.CreateAsync(user, registerVM.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(registerVM);
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action(nameof(ConfirmEmail), "Account", new { area = "Identity", userid = user.Id, token }, Request.Scheme);
            await _emailSender.SendEmailAsync(registerVM.EmailAddress,
                "Confirming Email",
                $"<h1>click <a href = {link}> here </a> to confirm your email</h1>");

            return RedirectToAction(nameof(Login));
        }
        public async Task<IActionResult> ConfirmEmail(string userid, string token)
        {
            var user = await _userManager.FindByIdAsync(userid);
            if (user is null)
            {
                TempData["Error-Notification"] = "Invalid User";
                return RedirectToAction(nameof(Login));
            }
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                TempData["Error-Notification"] = "Can't confirm your email";
            }
            TempData["Success-Notification"] = "Email Confirmed Successfully";
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        public async Task<IActionResult> ResendEmailConfirmation()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationVM resendEmailConfirmationVM)
        {
            var user = await _userManager.FindByEmailAsync(resendEmailConfirmationVM.UserNameOrEmail) ??
                await _userManager.FindByNameAsync(resendEmailConfirmationVM.UserNameOrEmail);
            if (user is null)
            {
                ModelState.AddModelError("", "Invalid UserName");
                return View(resendEmailConfirmationVM);
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action(nameof(ConfirmEmail), "Account", new { area = "Identity", userid = user.Id, token }, Request.Scheme);
            await _emailSender.SendEmailAsync(user.Email,
                "Confirming Email",
                $"<h1>click <a href = {link}> here </a> to confirm your email</h1>");
            TempData["Success-Notification"] = "Resend Email Confirmation Successfully";
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LoginAsync(LoginVM loginvm)
        {
            var user = await _userManager.FindByEmailAsync(loginvm.UserNameOrEmail) ??
                await _userManager.FindByNameAsync(loginvm.UserNameOrEmail);
            if (user is null)
            {
                ModelState.AddModelError("", "Invalid UserName Or Password");
                return View(loginvm);
            }
            var result = await _signManager.PasswordSignInAsync(user, loginvm.Password, loginvm.RememberMe, true);
            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Too many attempts try again later");
                }
                else if (result.IsNotAllowed)
                {
                    ModelState.AddModelError("", "Please confirm your Email first");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid UserName Or Password");
                }

                return View(loginvm);
            }
            TempData["Success-Notification"] = "Login Successfully";
            return RedirectToAction("Customers", "Home", new { area = "Customer" });
        }
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPasswordAsync(ForgetPasswordVM forgetPasswordVM)
        {
            var user = await _userManager.FindByEmailAsync(forgetPasswordVM.UserNameOrEmail) ??
                await _userManager.FindByNameAsync(forgetPasswordVM.UserNameOrEmail);
            if (user is null)
            {
                ModelState.AddModelError("", "Invalid UserName Or Password");
                return View(forgetPasswordVM);
            }
            var applicationUserOtps = await _applicationUserOtpRepository.GetAsync(a => a.ApplicationUserId == user.Id);
            var count = applicationUserOtps.Count(a =>(DateTime.UtcNow - a.CreatedAt).TotalHours <= 24);
            if(count >= 5)
            {
                ModelState.AddModelError("", "Too ,any attempts please try again later");
                return View(forgetPasswordVM);
            }
            var otp = new Random().Next(1000, 9999).ToString();
            var applicationUserOtp = new ApplicationUserOTP(user.Id, otp);
            await _applicationUserOtpRepository.AddAsync(applicationUserOtp);
            await _applicationUserOtpRepository.CommittAsync();
            await _emailSender.SendEmailAsync(user.Email,
                "Reset Password",
                $"<h1>use this otp <span style = \"color:red\">{otp}</span> to reset your password</h1>");
            return RedirectToAction(nameof(ValidateOTP), new {userId = user.Id});
        }
        [HttpGet]
        public IActionResult ValidateOTP(string userId)
        {
            return View(new ValidateOTPVM() { UserId = userId});
        }
        [HttpPost]
        public async Task<IActionResult> ValidateOTP(ValidateOTPVM validateOtpVM)
        {
            var user = await _userManager.FindByIdAsync(validateOtpVM.UserId);
            if (user is null)
            {
                ModelState.AddModelError("", "Invalid User");
                return View(validateOtpVM);
            }
            var otps = await _applicationUserOtpRepository.GetAsync(e=>
                e.ApplicationUserId == user.Id &&
                e.IsValid == true &&
                e.IsValidtTo >= DateTime.UtcNow
            );
            var otp = otps.OrderByDescending(e=>e.CreatedAt).FirstOrDefault();
            if (otp is null || otp.OTP != validateOtpVM.OTP)
            {
                ModelState.AddModelError("", "Invalid / Expired OTP");
                return View(validateOtpVM);
            }
            otp.IsValid = false;
            await _applicationUserOtpRepository.CommittAsync();
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            TempData["token"] = token;
            return RedirectToAction(nameof(NewPassword), new {userId = user.Id});
        }
        [HttpGet]
        public IActionResult NewPassword(string userId)
        {
            var token = TempData["token"] as string;
            if(token is null)
            {
                return RedirectToAction(nameof(Login));
            }
            return View(new NewPasswordVM() { UserId = userId , Token = token});
        }
        [HttpPost]
        public async Task<IActionResult> NewPasswordAsync(NewPasswordVM newPasswordVM)
        {
            if (newPasswordVM.Token is null)
            {
                return RedirectToAction(nameof(Login));
            }
            var user = await _userManager.FindByIdAsync(newPasswordVM.UserId);
            if (user is null)
            {
                ModelState.AddModelError("", "Invalid User");
                return View(newPasswordVM);
            }
            var result = await _userManager.ResetPasswordAsync(user, newPasswordVM.Token, newPasswordVM.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(newPasswordVM);
            }
            return RedirectToAction(nameof(Login));
        }
    }
}
