using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
        private Mydbcontext db;//null
        private IWebHostEnvironment env;//null
        public AdminController(Mydbcontext mydb,IWebHostEnvironment myenv)
        {
            db = mydb;
            env = myenv;
        }

        public IActionResult AddCata()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCata(CatagoriesModel cat)
        {
            if (ModelState.IsValid)
            {
                db.Catagories.Add(cat);
                db.SaveChanges();
                return Json(cat);
            }
            else
            {
                return View(cat);
            }
        }
        public IActionResult AddProd()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProd(ProductModelBridge prod)
        {

            if (ModelState.IsValid)
            {
                var folderpath = Path.Combine(env.WebRootPath, "UploadImages");
                var filename=Guid.NewGuid()+"_"+prod.ProductImage.FileName;
                var filepath = Path.Combine(folderpath, filename);
                var f = new FileStream(filepath,FileMode.Create);
                prod.ProductImage.CopyTo(f);
                ProductsModel p = new ProductsModel() {//null
                ProductName=prod.ProductName,
                ProductDescription=prod.ProductDescription,
                ProductPrice=prod.ProductPrice,
                CatagoryId=prod.CatagoryId,
                ProductImage=filename
             
                };
                db.Products.Add(p);
                db.SaveChanges();


                return Json(prod);
            }
            else
            {
                return View(prod);
            }




        }
        public IActionResult GetCata()
        {
            var data = db.Catagories.ToList();
            return Json(data);
        }
    }
}