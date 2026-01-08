using Ecommmerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces
{
    public interface IProduct
    {
        public Task<Product> GetAll();

        public Task<Product> GetById(Guid id);

        public Task<Product> GetByName(string name);

        public Task DeleteById(Guid id);

        public Task<Guid> Update(Product product);

        public Task<Guid> Create(Product product);
    }
}
