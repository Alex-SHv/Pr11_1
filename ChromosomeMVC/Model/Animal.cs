namespace Pr11_1.Model
{
    public class Animal : Organism
    {

        public int Chromosomes { get; set; }

        public Animal(string name, string dna, int chromosomes) : base(name, dna)
        {
            Chromosomes = chromosomes;
        }

        public override void Mutate()
        {
            Random rand = new Random();
            char[] dnaArray = DNA.ToCharArray();
            int index = rand.Next(dnaArray.Length);
            char[] nucleotides = { 'A', 'T', 'C', 'G' };
            char newNucleotide;

            do
            {
                newNucleotide = nucleotides[rand.Next(nucleotides.Length)];
            }
            while (newNucleotide == dnaArray[index]);

            dnaArray[index] = newNucleotide;
            DNA = new string(dnaArray);
        }
    }
}
