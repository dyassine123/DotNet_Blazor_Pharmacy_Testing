namespace ProjetExamen.DTOs
{
    public class PharmacistDTO
    {
        public int PharmacistId { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; }

        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Telephone { get; set; }
        public DateTime DateInscription { get; set; }
    }
}
