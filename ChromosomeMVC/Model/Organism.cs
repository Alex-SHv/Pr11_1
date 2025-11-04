namespace Pr11_1.Model
{
    public abstract class Organism
    {
        public string Name { get; set; }
        public string DNA { get; set; }
        protected Organism(string name, string dna)
        {
            Name = name;
            DNA = dna;
        }

        public abstract void Mutate();

        public override string ToString()
        {
            return $"{Name} : {DNA}";
        }
    }
}