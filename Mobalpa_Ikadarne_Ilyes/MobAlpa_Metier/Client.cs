using System;

namespace MobAlpa.Metier
{
    public class Client
    {
        public int IdClient { get; set; }
        public string NomClient { get; set; }
        public string PrenomClient { get; set; }
        public string TelephoneClient { get; set; }
        public string NumeroClient { get; set; }
        public string RueClient { get; set; }
        public string CpClient { get; set; }
        public string VilleClient { get; set; }
        public string MailClient { get; set; }
        public DateTime DateCreationClient { get; set; }

        public Client() { }

        public Client(int idClient, string nomClient, string prenomClient,
                      string telephoneClient, string numeroClient, string rueClient,
                      string cpClient, string villeClient, string mailClient)
        {
            IdClient = idClient;
            NomClient = nomClient;
            PrenomClient = prenomClient;
            TelephoneClient = telephoneClient;
            NumeroClient = numeroClient;
            RueClient = rueClient;
            CpClient = cpClient;
            VilleClient = villeClient;
            MailClient = mailClient;
            DateCreationClient = DateTime.Now;
        }

        public string GetAdresseComplete() { return ""; }

        public override string ToString()
        {
            return $"{NomClient} {PrenomClient}";
        }
    }
}
