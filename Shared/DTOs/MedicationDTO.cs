namespace ProjetExamen.DTOs
{
    public class MedicationDTO
    {
        public int MedicationId { get; set; }
        public string Nom { get; set; }
        public string NomGenerique { get; set; }
        public string Fabricant { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Forme { get; set; }
        public string Dosage { get; set; }
        public string UnitéDosage { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public string ClasseTherapeutique { get; set; }
    }

    public class MedicationCreateDTO
    {
        public string Nom { get; set; }
        public string NomGenerique { get; set; }
        public string Fabricant { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Forme { get; set; }
        public string Dosage { get; set; }
        public int Stock { get; set; }
        public string UnitéDosage { get; set; }
        public string Description { get; set; }
        public string ClasseTherapeutique { get; set; }
    }

    public class MedicationUpdateDTO
    {
        public string Nom { get; set; }
        public string NomGenerique { get; set; }
        public string Fabricant { get; set; }
        public DateTime DateExpiration { get; set; }
        public string Forme { get; set; }
        public string Dosage { get; set; }
        public int Stock { get; set; }
        public string UnitéDosage { get; set; }
        public string Description { get; set; }
        public string ClasseTherapeutique { get; set; }
    }

    public class UpdateStockDTO
    {
        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }

    public class MedicationStockDTO
    {
        public int MedicationId { get; set; }
        public string Nom { get; set; }
        public int Stock { get; set; }
    }

}
