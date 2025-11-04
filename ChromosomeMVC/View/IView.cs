namespace Pr11_1.View
{
    public interface IView
    {
        void DisplayInfo(Model.Organism organism);
        void DisplayHeader(string header);
        void DisplaySeparator();
    }
}