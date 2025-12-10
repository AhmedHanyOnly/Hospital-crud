using Hospital.Models;
using Hospital.Models.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IFileService _fileService;
        // Constructor يستخدم ال-interface
        public ProductsController(IProductService productService, IFileService fileService)
        {
            _productService = productService;
            _fileService = fileService;
        }

        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var products = _productService.GetProductById(id);
            return View(products);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(); // لازم يكون فيه View اسمه Create
        }

        [HttpPost]
        public async Task<IActionResult> Create(Products product)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (product.File != null)
                    {
                        var path = await _fileService.Upload(product.File, "Images");
                        if (path != null)
                        {
                            product.Path = path;

                        }

                    }
                    _productService.AddProduct(product);
                    return RedirectToAction("Index");

                }
                return View(product);
            }
            catch (Exception)
            {
                return View(product);
            }
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var products = _productService.GetProductById(id);
            return View(products);
        }
        [HttpPost]
        public IActionResult Edit(Products product)
        {

            try
            {
                _productService.UpdateProduct(product);

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return View(product);
            }

        }
        [HttpGet]
        public IActionResult DeletePage(int id)
        {
            var product = _productService.GetProductById(id);

            return View(product);

        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = _productService.GetProductById(id);
            if (product != null)
            {
                _fileService.DeleteFile(product.Path!);
                _productService.DeleteProduct(product);
            }
            return RedirectToAction("Index");

        }
    }
}
