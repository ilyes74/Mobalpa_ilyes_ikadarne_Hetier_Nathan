namespace MobAlpa.Metier
{
    /// <summary>
    /// Représente l'association "contient" entre Devis et Element (MCD).
    /// Contient les attributs de l'association : quantite, prix_unitaire_ht_saisi, taux_tva.
    /// </summary>
    public class LigneDevis
    {
        public Element Element { get; set; }
        public int Quantite { get; set; }
        public decimal PrixUnitaireHtSaisi { get; set; }
        public decimal TauxTva { get; set; }

        public LigneDevis() { }

        public LigneDevis(Element element, int quantite,
                          decimal prixUnitaireHtSaisi, decimal tauxTva)
        {
            Element = element;
            Quantite = quantite;
            PrixUnitaireHtSaisi = prixUnitaireHtSaisi;
            TauxTva = tauxTva;
        }

        public decimal GetSousTotalHT() { return 0; }
        public decimal GetMontantTva() { return 0; }
        public decimal GetSousTotalTTC() { return 0; }

        public override string ToString()
        {
            return $"{Element} x{Quantite}";
        }
    }
}
