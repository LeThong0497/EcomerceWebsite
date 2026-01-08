using Ecommmerce.Domain.Entities;

namespace Ecommerce.Domain.Entities
{
    public class OrderProduct
    {
        public Guid OrderId { get; set; }

        public Guid ProductId { get; set; }

        public virtual Product Product { get; set; }

        public virtual Order Order { get; set; }
    }
}
