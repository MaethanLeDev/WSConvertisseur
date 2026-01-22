namespace WSConvertisseur.Models
{
    public class Devise
    {
        private int id;
        private string? NomDevise;
        private double Taux;

        public int Id { get => id; set => id = value; }
        public string? Nom { get => NomDevise; set => NomDevise = value; }
        public double TauxChange { get => Taux; set => Taux = value; }


    }
}
