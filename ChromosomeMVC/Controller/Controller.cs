namespace Pr11_1.Controller
{
    public class OrganismController
    {
        private readonly List<Model.Organism> _organisms;
        private readonly View.IView _view;

        public OrganismController(List<Model.Organism> organisms, View.IView view)
        {
            _organisms = organisms;
            _view = view;
        }

        public void RunSimulation()
        {
            _view.DisplayHeader("До мутацiї:\n");
            foreach (var org in _organisms)
            {
                _view.DisplayInfo(org);
                Console.WriteLine();
            }

            _view.DisplaySeparator();

            foreach (var org in _organisms)
            {
                org.Mutate();
            }

            _view.DisplayHeader("Пiсля мутацiї:\n");
            foreach (var org in _organisms)
            {
                _view.DisplayInfo(org);
                Console.WriteLine();
            }
        }
    }
}