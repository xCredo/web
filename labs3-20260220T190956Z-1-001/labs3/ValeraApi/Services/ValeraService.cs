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
        }

        public IEnumerable<Valera> GetAllValeras(string? searchName = null)
        {
            var query = _context.Valeras.AsQueryable();
            if (!string.IsNullOrEmpty(searchName))
                query = query.Where(v => v.Name.ToLower().Contains(searchName.ToLower()));
            return query.ToList();
        }

        public Valera? GetValeraById(int id)
        {
            return _context.Valeras.Find(id);
        }

        public void CreateValera(string name)
        {
            _context.Valeras.Add(new Valera(name));
            _context.SaveChanges();
        }

        public void PerformAction(int id, string actionType)
        {
            var valera = GetValeraById(id);
            if (valera == null) return;

            switch (actionType.ToLower())
            {
                case "work":
                    // Валидация: нельзя работать, если устал или пьян
                    if (valera.Fatigue >= 10 || valera.Alcohol >= 50)
                        throw new InvalidOperationException("Валера слишком устал или пьян для работы!");
                    valera.Work();
                    break;
                case "nature": valera.ContemplateNature(); break;
                case "wine": valera.DrinkWineAndWatchSeries(); break;
                case "bar": valera.GoToBar(); break;
                case "marginal": valera.DrinkWithMarginals(); break;
                case "sing": valera.SingInSubway(); break;
                case "sleep": valera.Sleep(); break;
                default: break;
            }

            _context.SaveChanges();
        }
    }
}