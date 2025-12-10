using Hospital.Models.Services.Interface;

namespace Hospital.Models.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly List<Products> _products;
        public ProductService()
        {
            _products = new List<Products>
            {
                new Products { Id = 1, Name = "Product 1" },
                new Products { Id = 2, Name = "Product 2" },
                new Products { Id = 3, Name = "Product 3" }
            };
        }
        public List<Products> GetAllProducts()
        {
            return _products;
        }
        public Products GetProductById(int id)
        {
            var product = _products.Find(p => p.Id == id);
            if (product == null)
                throw new InvalidOperationException($"Product with Id {id} not found.");
            return product;
        }
        public void AddProduct(Products product)
        {
            _products.Add(product);
        }
        public void UpdateProduct(Products product)
        {
            var existingProduct = GetProductById(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Path = product.Path;
            }
        }
        public void DeleteProduct(Products product)
        {

            if (product != null)
            {
                _products.Remove(product);


            }
        }


    }
}
