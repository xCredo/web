using ValeraApi.Models;

namespace ValeraApi.Services
{
    public interface IValeraService
    {
        Valera GetValera();
        void Work();
        void Rest();
    }
}