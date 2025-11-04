namespace Pr11_1.Model
{
    public class Plant : Organism
    {
        public bool HasPhotosynthesis { get; set; }

        public Plant(string name, string dna, bool hasPhotosynthesis) : base(name, dna)
        {
            HasPhotosynthesis = hasPhotosynthesis;
        }

        public override void Mutate()
        {
            Random rand = new Random();
            char[] nucleotides = { 'A', 'T', 'C', 'G' };

            if (rand.Next(2) == 0 && DNA.Length > 1)
            {
                int index = rand.Next(DNA.Length);
                DNA = DNA.Remove(index, 1);
            }
            else
            {
                char newNuc = nucleotides[rand.Next(nucleotides.Length)];
                int index = rand.Next(DNA.Length + 1);
                DNA = DNA.Insert(index, newNuc.ToString());
            }
        }
    }
}