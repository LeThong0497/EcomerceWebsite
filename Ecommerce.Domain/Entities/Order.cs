using Ecommmerce.Domain.Entities;

namespace Ecommerce.Domain.Entities
{
    public class Order
    {
        private Guid Id { get; set; }

        private Guid UserId { get; set; }

        private DateTime OrderDate { get; set; } = DateTime.Now;

        private DateTime? UpdatedDate { get; set; }

        private IEnumerable<Product> Products { get; set; }

        public Order()
        {

        }
    }
}
