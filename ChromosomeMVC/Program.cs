namespace Pr11_1
{
    class Program
    {
        static void Main()
        {
            var organisms = new List<Model.Organism>
            {
                new Model.Animal("Кiт", "ATCGGCTA", 38),
                new Model.Plant("Троянда", "ATCGTTA", true)
            };

            var view = new View.ConsoleView();
            var controller = new Controller.OrganismController(organisms, view);

            controller.RunSimulation();
        }
    }
}