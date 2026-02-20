using ValeraApi.Models;

namespace ValeraApi.Services
{
    public class ValeraService : IValeraService
    {
        private readonly Valera _valera;

        public ValeraService()
        {
            _valera = new Valera("Valera");
        }

        public Valera GetValera() => _valera;

        public void Work() => _valera.Work();

        public void Rest() => _valera.Rest();
    }
}