namespace MobAlpa.Metier
{
    public class Materiau
    {
        public int IdMateriau { get; set; }
        public string NomMateriau { get; set; }
        public string DescriptionMateriel { get; set; }

        public Materiau() { }

        public Materiau(int idMateriau, string nomMateriau, string descriptionMateriel)
        {
            IdMateriau = idMateriau;
            NomMateriau = nomMateriau;
            DescriptionMateriel = descriptionMateriel;
        }

        public override string ToString() { return NomMateriau; }
    }
}
