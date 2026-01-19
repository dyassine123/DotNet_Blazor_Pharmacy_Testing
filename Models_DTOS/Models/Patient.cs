namespace ProjetExamen.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateNaissance { get; set; }
        public string Sexe { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Adresse { get; set; }

        public ICollection<Prescription> Prescriptions { get; set; }
        public ICollection<MedicationTracking> Tracking { get; set; }
    }

}
