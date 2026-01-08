using Ecommmerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces
{
    public interface IUser
    {
        public Task<User> GetAll();

        public Task<User> GetById(Guid id);

        public Task DeleteById(Guid id);

        public Task<Guid> Update(User user);

        public Task<Guid> Create(User user);
    }
}
