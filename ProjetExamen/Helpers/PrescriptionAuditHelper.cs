using Newtonsoft.Json;
using ProjetExamen.DTOs;
using ProjetExamen.Models;

namespace ProjetExamen.Helpers
{
    public static class PrescriptionAuditHelper
    {
        public static string ComputeDiffWithPrescription(
            Prescription pres,
            PrescriptionUpdateDTO dto,
            string oldPatientName,
            string newPatientName,
            List<PrescriptionDetailDTO> oldDetails,
            List<PrescriptionDetailCreateDTO> newDetails,
            DateTime? oldExpiration,
            DateTime? newExpiration,
            string oldStatut,
            string newStatut
        )
        {
            var diff = new Dictionary<string, object>();

            // Track patient name change
            if (oldPatientName != newPatientName)
                diff["Patient"] = new { Old = oldPatientName, New = newPatientName };

            // Track expiration date change
            if (oldExpiration != newExpiration)
                diff["DateExpiration"] = new { Old = oldExpiration?.ToString("yyyy-MM-dd"), New = newExpiration?.ToString("yyyy-MM-dd") };

            // Track statut change
            if (oldStatut != newStatut)
                diff["Statut"] = new { Old = oldStatut, New = newStatut };

            // Track medication changes
            diff["MedicationChanges"] = GetMedicationDifferences(oldDetails, newDetails);

            return JsonConvert.SerializeObject(diff, Formatting.Indented);
        }

        private static Dictionary<string, object> GetMedicationDifferences(
            List<PrescriptionDetailDTO> oldDetails,
            List<PrescriptionDetailCreateDTO> newDetails)
        {
            var diff = new Dictionary<string, object>();

            var removed = oldDetails
                .Where(o => !newDetails.Any(n => n.MedicationId == o.MedicationId))
                .Select(m => new { m.MedicationId, m.Quantite, m.Posologie, m.Frequence, m.Duree })
                .ToList();

            var added = newDetails
                .Where(n => !oldDetails.Any(o => o.MedicationId == n.MedicationId))
                .Select(m => new { m.MedicationId, m.Quantite, m.Posologie, m.Frequence, m.Duree })
                .ToList();

            var modified = GetModifiedMedications(oldDetails, newDetails);

            if (removed.Any()) diff["Removed"] = removed;
            if (added.Any()) diff["Added"] = added;
            if (modified.Any()) diff["Modified"] = modified;

            return diff;
        }

        private static List<object> GetModifiedMedications(
            List<PrescriptionDetailDTO> oldDetails,
            List<PrescriptionDetailCreateDTO> newDetails)
        {
            var modified = new List<object>();

            foreach (var oldMed in oldDetails)
            {
                var newMed = newDetails.FirstOrDefault(n => n.MedicationId == oldMed.MedicationId);
                if (newMed == null) continue;

                var changes = GetPropertyChanges(oldMed, newMed);

                if (changes.Any())
                {
                    modified.Add(new
                    {
                        MedicationId = oldMed.MedicationId,
                        Changes = changes
                    });
                }
            }

            return modified;
        }

        private static Dictionary<string, object> GetPropertyChanges(
            PrescriptionDetailDTO oldMed,
            PrescriptionDetailCreateDTO newMed)
        {
            var changes = new Dictionary<string, object>();

            if (oldMed.Quantite != newMed.Quantite)
                changes["Quantite"] = new { Old = oldMed.Quantite, New = newMed.Quantite };

            if (oldMed.Posologie != newMed.Posologie)
                changes["Posologie"] = new { Old = oldMed.Posologie, New = newMed.Posologie };

            if (oldMed.Frequence != newMed.Frequence)
                changes["Frequence"] = new { Old = oldMed.Frequence, New = newMed.Frequence };

            if (oldMed.Duree != newMed.Duree)
                changes["Duree"] = new { Old = oldMed.Duree, New = newMed.Duree };

            return changes;
        }
    }
}
