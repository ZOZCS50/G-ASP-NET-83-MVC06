using G_ASP_NET_83_MVC06.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC06.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? predicate=null,CancellationToken ct=default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
