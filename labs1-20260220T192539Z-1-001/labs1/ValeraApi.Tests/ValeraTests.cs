using ValeraApi.Models;
using Xunit;

namespace ValeraApi.Tests
{
    public class ValeraTests
    {
        [Fact]
        public void Work_DecreasesEnergy()
        {
            var valera = new Valera("Valera");

            valera.Work();

            Assert.Equal(80, valera.Energy);
        }

        [Fact]
        public void Rest_IncreasesEnergy()
        {
            var valera = new Valera("Valera");
            valera.Work();

            valera.Rest();

            Assert.Equal(95, valera.Energy);
        }

        [Fact]
        public void Valera_BecomesUnhappy_WhenEnergyLow()
        {
            var valera = new Valera("Valera");

            for (int i = 0; i < 4; i++)
                valera.Work();

            Assert.False(valera.IsHappy);
        }
    }
}