namespace projem_12c_513.Models
{
    public class Aidat
    {
        public int Id { get; set; }
        public int DaireId { get; set; }
        public virtual Daire? Daire { get; set; }
        public bool Ocak { get; set; }
        public bool Subat { get; set; }
        public bool Mart { get; set; }
        public bool Nisan { get; set; }
        public bool Mayis { get; set; }
        public bool Haziran { get; set; }
        public bool Temmuz { get; set; }
        public bool Agustos { get; set; }
        public bool Eylul { get; set; }
        public bool Ekim { get; set; }
        public bool Kasim { get; set; }
        public bool Aralik { get; set; }
    }
}
