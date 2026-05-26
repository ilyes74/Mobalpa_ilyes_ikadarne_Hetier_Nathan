namespace MobAlpa.Metier
{
    public class Couleur
    {
        public int IdCouleur { get; set; }
        public string NomCouleur { get; set; }

        public Couleur() { }

        public Couleur(int idCouleur, string nomCouleur)
        {
            IdCouleur = idCouleur;
            NomCouleur = nomCouleur;
        }

        public override string ToString() { return NomCouleur; }
    }
}
