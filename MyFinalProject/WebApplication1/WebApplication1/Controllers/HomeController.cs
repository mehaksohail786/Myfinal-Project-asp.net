using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private Mydbcontext db;//null
        private IWebHostEnvironment env;//null
        private EmailService email;//null
        public HomeController(Mydbcontext mydb, IWebHostEnvironment myenv,EmailService e)
        {
            db = mydb;
            env = myenv;
            email = e;
        }



        public IActionResult Index()
        {
           var cata= db.Catagories.ToList();
           var prod= db.Products.ToList();
            DataViewModel data = new DataViewModel() {
            catagory=cata,
            product=prod
            
            };
            


            return View(data);
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(UsersModelBridge user)
        {

            if (ModelState.IsValid)
            {
                //handle user image
                var folderpath = Path.Combine(env.WebRootPath, "UserImages");
                var filename = Guid.NewGuid() + "_" + user.Image.FileName;
                var filepath = Path.Combine(folderpath, filename);
                var f = new FileStream(filepath, FileMode.Create);
                user.Image.CopyTo(f);



                //***********password hash
                var passhash = new PasswordHasher<UsersModelBridge>();
                var hashpassword = passhash.HashPassword(user, user.Password);

                //************************************
                UsersModel u = new UsersModel() {
                Name=user.Name,
                Email=user.Email,
                Password=hashpassword,
                Contact=user.Contact,
                Gender=user.Gender,
                Status="User",
               Image=filename
                };

                //**************************
                //email.SendEmail(user.Email, "verfication", "your verification code is  7765");


                //*************************************
                db.Users.Add(u);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            else
            {
                return View(user);
            }
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(UsersModel user)
        {
           var data= db.Users.FirstOrDefault(a => a.Email == user.Email);

            if (data!=null)
            {

                var passhasher = new PasswordHasher<UsersModel>();
               var result= passhasher.VerifyHashedPassword(user, data.Password, user.Password);

                if (result==PasswordVerificationResult.Success)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("Password", "Invalid Password");
                    return View(user);
                }

            }
            else
            {
                ModelState.AddModelError("Email", "Invalid Email Address");
                return View(user);
            }
        }




    }
}