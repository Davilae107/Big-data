using Microsoft.EntityFrameworkCore;
using VentasAplication.Data;
using VentasAplication.Interface;
using VentasDomain.Entities.Database;

namespace VentasAplication.Services
{
    public class SaleService : ISaleService
    {
        private readonly SalesDbContext _context;

        public SaleService(SalesDbContext context)
        {
            _context = context;
        }

        #region ISaleRepository Implementation

        public async Task<IEnumerable<Sale>> GetAllSalesAsync()
        {
            return await _context.Sales.ToListAsync();
        }

        #endregion
    }
}
