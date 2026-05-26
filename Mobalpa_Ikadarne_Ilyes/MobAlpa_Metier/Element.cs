namespace MobAlpa.Metier
{
    public class Element
    {
        public int IdElement { get; set; }
        public decimal PrixElement { get; set; }
        public Equipement Equipement { get; set; }
        public Finition Finition { get; set; }
        public Couleur Couleur { get; set; }
        public Ouverture Ouverture { get; set; }
        public Poignee Poignee { get; set; }

        public Element() { }

        public Element(int idElement, decimal prixElement, Equipement equipement)
        {
            IdElement = idElement;
            PrixElement = prixElement;
            Equipement = equipement;
        }

        public override string ToString()
        {
            return Equipement?.NomEquipement ?? $"Element {IdElement}";
        }
    }
}
