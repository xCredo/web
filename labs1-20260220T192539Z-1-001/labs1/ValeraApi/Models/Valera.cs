namespace ValeraApi.Models
{
    public class Valera
    {
        public string Name { get; private set; }
        public int Energy { get; private set; }
        public bool IsHappy { get; private set; }

        public Valera(string name)
        {
            Name = name;
            Energy = 100;
            IsHappy = true;
        }

        public void Work()
        {
            Energy -= 20;
            UpdateMood();
        }

        public void Rest()
        {
            Energy += 15;
            if (Energy > 100)
                Energy = 100;

            UpdateMood();
        }

        private void UpdateMood()
        {
            IsHappy = Energy > 30;
        }
    }
}