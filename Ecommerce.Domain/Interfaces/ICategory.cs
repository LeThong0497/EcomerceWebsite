using Ecommmerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces
{
    public interface ICategory
    {
        public Task<ProductCategory> GetAll();

        public Task<ProductCategory> GetById(Guid id);

        public Task<ProductCategory> GetByName(string name);

        public Task DeleteById(Guid id);

        public Task<Guid> Update(ProductCategory category);

        public Task<Guid> Create(ProductCategory category);
    }
}
