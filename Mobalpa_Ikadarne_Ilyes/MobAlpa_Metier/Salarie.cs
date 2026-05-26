namespace MobAlpa.Metier
{
    public class Salarie
    {
        public int IdSalarie { get; set; }
        public string NomSalarie { get; set; }
        public string PrenomSalarie { get; set; }
        public string LoginSalarie { get; set; }
        public string RoleSalarie { get; set; }

        public Salarie() { }

        public Salarie(int idSalarie, string nomSalarie, string prenomSalarie,
                       string loginSalarie, string roleSalarie)
        {
            IdSalarie = idSalarie;
            NomSalarie = nomSalarie;
            PrenomSalarie = prenomSalarie;
            LoginSalarie = loginSalarie;
            RoleSalarie = roleSalarie;
        }

        public bool EstCommercial() { return false; }
        public bool EstResponsable() { return false; }

        public override string ToString()
        {
            return $"{PrenomSalarie} {NomSalarie} ({RoleSalarie})";
        }
    }
}
