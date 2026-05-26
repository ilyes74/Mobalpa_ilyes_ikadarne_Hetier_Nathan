using System;
using System.Collections.Generic;

namespace MobAlpa.Metier
{
    public class Devis
    {
        public int IdDevis { get; set; }
        public DateTime DateCreationDevis { get; set; }
        public Salarie Salarie { get; set; }
        public Client Client { get; set; }
        public List<LigneDevis> Lignes { get; set; }

        public Devis()
        {
            Lignes = new List<LigneDevis>();
            DateCreationDevis = DateTime.Now;
        }

        public Devis(int idDevis, Salarie salarie, Client client)
        {
            IdDevis = idDevis;
            Salarie = salarie;
            Client = client;
            Lignes = new List<LigneDevis>();
            DateCreationDevis = DateTime.Now;
        }

        public void AjouterLigne(LigneDevis ligne) { }
        public void SupprimerLigne(LigneDevis ligne) { }
        public decimal GetTotalHT() { return 0; }
        public decimal GetMontantTva() { return 0; }
        public decimal GetTotalTTC() { return 0; }

        public override string ToString()
        {
            return $"DEV-{DateCreationDevis.Year}-{IdDevis:D3}";
        }
    }
}
