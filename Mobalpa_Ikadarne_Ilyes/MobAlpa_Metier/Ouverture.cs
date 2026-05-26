namespace MobAlpa.Metier
{
    public class Ouverture
    {
        public int IdOuverture { get; set; }
        public string TypeOuverture { get; set; }

        public Ouverture() { }

        public Ouverture(int idOuverture, string typeOuverture)
        {
            IdOuverture = idOuverture;
            TypeOuverture = typeOuverture;
        }

        public override string ToString() { return TypeOuverture; }
    }
}
