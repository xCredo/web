using ValeraApi.Models;

namespace ValeraApi.Services
{
    public interface IValeraService
    {
        IEnumerable<Valera> GetAllValeras(string? searchName = null);
        Valera? GetValeraById(int id);
        void CreateValera(string name);
        
        // Действия
        void PerformAction(int id, string actionType);
    }
}