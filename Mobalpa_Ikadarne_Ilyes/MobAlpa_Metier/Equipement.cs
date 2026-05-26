namespace MobAlpa.Metier
{
    public class Equipement
    {
        public int IdEquipement { get; set; }
        public string NomEquipement { get; set; }
        public string DescriptionEquipement { get; set; }
        public decimal LongueurEquipement { get; set; }
        public decimal ProfondeurEquipement { get; set; }
        public decimal HauteurEquipement { get; set; }
        public Materiau Materiau { get; set; }
        public Categorie Categorie { get; set; }

        public Equipement() { }

        public Equipement(int idEquipement, string nomEquipement, string descriptionEquipement,
                          decimal longueur, decimal profondeur, decimal hauteur,
                          Materiau materiau, Categorie categorie)
        {
            IdEquipement = idEquipement;
            NomEquipement = nomEquipement;
            DescriptionEquipement = descriptionEquipement;
            LongueurEquipement = longueur;
            ProfondeurEquipement = profondeur;
            HauteurEquipement = hauteur;
            Materiau = materiau;
            Categorie = categorie;
        }

        public string GetDimensions() { return ""; }

        public override string ToString() { return NomEquipement; }
    }
}
