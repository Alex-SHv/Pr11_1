namespace Pr11_1.View
{
    public class ConsoleView : IView
    {
        public void DisplayInfo(Model.Organism organism)
        {
            if (organism is Model.Animal animal)
            {
                Console.WriteLine($"Тварина: {animal.Name}");
                Console.WriteLine($"Хромосоми: {animal.Chromosomes}");
                Console.WriteLine($"ДНК: {animal.DNA}");
            }
            else if (organism is Model.Plant plant)
            {
                Console.WriteLine($"Рослина: {plant.Name}");
                Console.WriteLine($"Фотосинтез: {(plant.HasPhotosynthesis ? "так" : "нi")}");
                Console.WriteLine($"ДНК: {plant.DNA}");
            }
        }

        public void DisplayHeader(string header)
        {
            Console.WriteLine(header);
        }

        public void DisplaySeparator()
        {
            Console.WriteLine("-----------------------");
        }
    }
}
