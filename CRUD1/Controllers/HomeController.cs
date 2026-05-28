using CRUD1.DbModels;
using CRUD1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Reflection;

namespace CRUD1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly Crud1Context _dbContect;
        public HomeController(ILogger<HomeController> logger, Crud1Context context)
        {
            _logger = logger;
            _dbContect = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(LoginModel model)
        {
            try
            {
                var user = _dbContect.SysLogins.Where(x => x.UserId == model.LoginId || x.Email == model.LoginId).FirstOrDefault();
                if (user != null)
                {
                    bool isPassValid = BCrypt.Net.BCrypt.Verify(model.HashPassword, user.HashPassword);
                    if (isPassValid == true)
                    {
                        return RedirectToAction("Dashboard", "Home");
                    }
                }
                ViewBag.Message = "Invalid UserId/Email or Passowrd";
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(model);
            }
        }
        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            try
            {
                var user = _dbContect.SysLogins.Where(x => x.Email == model.Email || x.UserId == model.UserId).FirstOrDefault();
                if (user != null)
                {
                    ViewBag.Message = "User is already exist";
                    return View(model);
                }
                
                    string fileName = "";
                    var hashPassowrd = BCrypt.Net.BCrypt.HashPassword(model.HashPassword);
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if(!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoUrl.FileName);
                    string filePath = Path.Combine(folderPath, fileName);
                    using(FileStream stream=new FileStream(filePath, FileMode.Create))
                    {
                         model.PhotoUrl.CopyToAsync(stream);
                    }
                    var dbModel = new SysUser
                    {
                        UserId = model.UserId,
                        FullName = model.FullName,
                        Email = model.Email,
                        Mobile = model.Mobile,
                        Age=model.Age,
                        Address=model.Address,
                        Gender=model.Gender,
                        Hobbies=model.Hobbies,
                    };
                    _dbContect.SysUsers.Add(dbModel);
                    _dbContect.SaveChanges();
                    var dbLogin = new SysLogin
                    {
                        SysId = dbModel.SysId,
                        UserId=model.UserId,
                        Email=model.Email,
                        HashPassword=hashPassowrd
                    };
                    _dbContect.SysLogins.Add(dbLogin);
                    _dbContect.SaveChanges();
                    TempData["Success"] = "Resgistration Successfully";
                  return RedirectToAction("Index","Home");
                
              
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult Dashboard()
        {
            var users = _dbContect.SysUsers.ToList();
            
            return View(users);
        }
        [HttpPost]
        public IActionResult Edit(Guid Id)
        {
            try
            {
                var user = _dbContect.SysUsers.Where(x => x.SysId == Id).FirstOrDefault();
                if (user == null)
                {
                    return NotFound();
                }
                EditUserModel model = new EditUserModel()
                {
                    SysId = user.SysId,
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Mobile = user.Mobile,
                    Age = user.Age,
                    Address = user.Address,
                    Gender = user.Gender,
                    PhotoUrl = user.PhotoUrl,
                    Hobbies = user.Hobbies
                };
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View();
            }
        }
        [HttpPost]
        public IActionResult Delete(Guid Id)
        {
            try
            {
                var user = _dbContect.SysUsers.Where(x => x.SysId == Id).FirstOrDefault();
                var loginUser = _dbContect.SysLogins.Where(x => x.SysId == Id).FirstOrDefault();
                if (user == null)
                {
                    return NotFound();
                }
                _dbContect.SysUsers.Remove(user);
                _dbContect.SysLogins.Remove(loginUser);
                _dbContect.SaveChanges();
                TempData["Success"] = "Deleted successfully";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View();
            }
        }
        [HttpPost]
        public IActionResult UpdateUser(UpdateUserModel model)
        {
            try
            {
                var user = _dbContect.SysUsers.Where(x => x.SysId == model.SysId).FirstOrDefault();
                if (user == null)
                {
                    ViewBag.Message = "User not found";
                    return View(model);
                }
                var loginUser = _dbContect.SysLogins.Where(x => x.Email == model.Email || x.UserId == model.UserId).FirstOrDefault();
                if (loginUser != null)
                {
                    ViewBag.Message = "User is already exist";
                    return View(model);
                }
                string fileName = user.PhotoUrl!;
                if (model.PhotoUrl != null)
                {
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                        fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoUrl.FileName);
                        string filePath = Path.Combine(folderPath, fileName);
                        using(FileStream stream=new FileStream(filePath, FileMode.Create))
                        {
                            model.PhotoUrl.CopyToAsync(stream);
                        }
                    }
                }
                user.SysId = model.SysId;
                user.UserId = model.UserId;
                user.FullName = model.FullName;
                user.Email = model.Email;
                user.Mobile = model.Mobile;
                user.Age = model.Age;
                user.Address = model.Address;
                user.Gender = model.Gender;
                user.PhotoUrl = fileName;
                user.Hobbies = model.Hobbies;

                var dbLogin = _dbContect.SysLogins.Where(x => x.SysId == model.SysId).FirstOrDefault();
                if (dbLogin != null)
                {
                    dbLogin.UserId = model.UserId;
                    dbLogin.Email = model.Email;
                }

                _dbContect.SysLogins.Update(dbLogin);
                _dbContect.SysUsers.Update(user);
                _dbContect.SaveChanges();
                TempData["Success"] = "User updated successfully";
                return RedirectToAction("Dashboard", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(model);
            }
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
