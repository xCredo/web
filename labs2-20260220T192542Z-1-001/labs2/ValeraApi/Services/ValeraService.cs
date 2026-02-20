using ValeraApi.Data;
using ValeraApi.Models;

namespace ValeraApi.Services
{
    public class ValeraService : IValeraService
    {
        private readonly AppDbContext _context;

        public ValeraService(AppDbContext context)
        {
            _context = context;

            // Если Valera ещё нет в БД — создаём
            if (!_context.Valeras.Any())
            {
                _context.Valeras.Add(new Valera("Valera"));
                _context.SaveChanges();
            }
        }

        public Valera GetValera()
        {
            return _context.Valeras.First();
        }

        public void Work()
        {
            var valera = GetValera();
            valera.Work();
            _context.SaveChanges();
        }

        public void Rest()
        {
            var valera = GetValera();
            valera.Rest();
            _context.SaveChanges();
        }
    }
}