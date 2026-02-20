namespace ValeraApi.Models
{
    public class Valera
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Energy { get; set; }
        public bool IsHappy { get; set; }

        public Valera() { }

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