namespace CarStore.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository : EntityRepository<Order>,
    IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }
}
