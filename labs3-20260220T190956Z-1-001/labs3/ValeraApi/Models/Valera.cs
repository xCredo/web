namespace ValeraApi.Models
{
    public class Valera
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        // Новые параметры (0-100)
        public int Health { get; set; } = 100;
        public int Alcohol { get; set; } = 0;
        public int Cheerfulness { get; set; } = 0; // Жизнерадостность
        public int Fatigue { get; set; } = 0;      // Усталость
        public decimal Money { get; set; } = 0;    // Деньги

        public Valera() { }
        public Valera(string name) 
        { 
            Name = name; 
        }

        // Вспомогательный метод, чтобы параметры не улетали за границы
        private void ValidateBounds()
        {
            Health = Math.Clamp(Health, 0, 100);
            Alcohol = Math.Clamp(Alcohol, 0, 100);
            Cheerfulness = Math.Clamp(Cheerfulness, -10, 100); // Может быть немного грустным
            Fatigue = Math.Clamp(Fatigue, 0, 100);
        }

        // --- ДЕЙСТВИЯ ---

        public void Work()
        {
            // Проверку на возможность работы сделаем в Сервисе или Контроллере,
            // но здесь сама логика изменения
            Fatigue += 20;
            Alcohol -= 10;
            Cheerfulness -= 10;
            Money += 200; // Заработал
            ValidateBounds();
        }

        public void ContemplateNature()
        {
            Cheerfulness += 15;
            Fatigue -= 5;
            Alcohol -= 5;
            ValidateBounds();
        }

        public void DrinkWineAndWatchSeries()
        {
            Cheerfulness += 20;
            Alcohol += 15;
            Fatigue += 5;
            Health -= 5;
            Money -= 30;
            ValidateBounds();
        }

        public void GoToBar()
        {
            Cheerfulness += 30;
            Alcohol += 30;
            Fatigue += 10;
            Health -= 10;
            Money -= 100;
            ValidateBounds();
        }

        public void DrinkWithMarginals()
        {
            Cheerfulness += 40;
            Alcohol += 50;
            Health -= 30; // Опасно
            Fatigue += 20;
            Money -= 10;
            ValidateBounds();
        }

        public void SingInSubway()
        {
            Cheerfulness += 10;
            Alcohol -= 5;
            Money += 15; // Подкинули мелочь
            Fatigue += 10;
            ValidateBounds();
        }

        public void Sleep()
        {
            Health += 10;
            Alcohol -= 20;
            Fatigue = 0; // Выспался
            Cheerfulness -= 5; // С утра грустно
            ValidateBounds();
        }
    }
}