namespace MobAlpa.Metier
{
    public class Poignee
    {
        public int IdPoignee { get; set; }
        public string ModelePoignee { get; set; }

        public Poignee() { }

        public Poignee(int idPoignee, string modelePoignee)
        {
            IdPoignee = idPoignee;
            ModelePoignee = modelePoignee;
        }

        public override string ToString() { return ModelePoignee; }
    }
}
