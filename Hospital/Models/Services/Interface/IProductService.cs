namespace Hospital.Models.Services.Interface
{
    public interface IProductService
    {
        List<Products> GetAllProducts();
        Products GetProductById(int id);
        void AddProduct(Products product);
        void UpdateProduct(Products product);
        void DeleteProduct(Products product);
    }
}
