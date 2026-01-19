using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProjetExamen.Data;
using ProjetExamen.Models;
using ProjetExamen.Services;
using System.Text.Json;
using System.Text.Json.Serialization;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _http;

    public AuditService(ApplicationDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    private async Task<(int? Id, string? Name)> GetPharmacistIdentity()
    {
        string? userId = _http.HttpContext?.User?
            .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return (null, null);

        var pharm = await _db.Pharmacists
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (pharm == null)
            return (null, null);

        return (pharm.PharmacistId, $"{pharm.Nom} {pharm.Prenom}");
    }

    // Update audit (with old/new diffs)
    public async Task LogUpdateAsync(
        string table,
        object entity,
        PropertyValues originalValues,
        DbContext context)
    {
        var entry = context.Entry(entity);

        var diffs = new Dictionary<string, object?>();

        foreach (var prop in entry.OriginalValues.Properties)
        {
            var oldVal = originalValues[prop]?.ToString();
            var newVal = entry.CurrentValues[prop]?.ToString();

            if (oldVal != newVal)
            {
                diffs[prop.Name] = new { Old = oldVal, New = newVal };
            }
        }

        var (pharmacistId, pharmacistName) = await GetPharmacistIdentity();

        var auditLog = new AuditLog
        {
            TableName = table,
            Action = "Update",
            PharmacistId = pharmacistId,
            PharmacistName = pharmacistName,
            AuditData = JsonSerializer.Serialize(new
            {
                BeforeAfter = diffs,
                Entity = entity
            }),
            Timestamp = DateTime.UtcNow
        };

        _db.AuditLogs.Add(auditLog);
        await _db.SaveChangesAsync();
    }

    // Create & Delete audit (if you need them)
    public async Task LogAsync(string table, string action, object entity)
    {
        var (pharmacistId, pharmacistName) = await GetPharmacistIdentity();

        var auditLog = new AuditLog
        {
            TableName = table,
            Action = action,
            PharmacistId = pharmacistId,
            PharmacistName = pharmacistName,
            AuditData = JsonSerializer.Serialize(
                entity,
                new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles
                }),
            Timestamp = DateTime.UtcNow
        };

        _db.AuditLogs.Add(auditLog);
        await _db.SaveChangesAsync();
    }

    public async Task LogPrescriptionUpdateAsync(
    Prescription oldPres,
    Prescription pres,
    int pharmacistId)
    {
        var diff = new Dictionary<string, object?>();

        // -------------------------------------------------
        // Top-level scalar fields (safe)
        // -------------------------------------------------
        if (oldPres.PatientId != pres.PatientId)
        {
            diff["PatientId"] = new
            {
                Old = oldPres.PatientId,
                New = pres.PatientId
            };
        }

        if (oldPres.DateExpiration != pres.DateExpiration)
        {
            diff["DateExpiration"] = new
            {
                Old = oldPres.DateExpiration,
                New = pres.DateExpiration
            };
        }

        if (oldPres.Statut != pres.Statut)
        {
            diff["Statut"] = new
            {
                Old = oldPres.Statut,
                New = pres.Statut
            };
        }

        // -------------------------------------------------
        // Details diff (NO EF entities serialized)
        // -------------------------------------------------
        var detailsDiff = new List<object>();

        var oldMap = oldPres.Details
            .ToDictionary(d => d.MedicationId);

        var newMap = pres.Details
            .ToDictionary(d => d.MedicationId);

        foreach (var medicationId in oldMap.Keys.Union(newMap.Keys))
        {
            oldMap.TryGetValue(medicationId, out var oldD);
            newMap.TryGetValue(medicationId, out var newD);

            // Added
            if (oldD == null && newD != null)
            {
                detailsDiff.Add(new
                {
                    MedicationId = medicationId,
                    Old = (object?)null,
                    New = new
                    {
                        newD.MedicationId,
                        newD.Quantite,
                        newD.Posologie,
                        newD.Frequence,
                        newD.Duree
                    }
                });
            }
            // Removed
            else if (oldD != null && newD == null)
            {
                detailsDiff.Add(new
                {
                    MedicationId = medicationId,
                    Old = new
                    {
                        oldD.MedicationId,
                        oldD.Quantite,
                        oldD.Posologie,
                        oldD.Frequence,
                        oldD.Duree
                    },
                    New = (object?)null
                });
            }
            // Modified
            else if (oldD != null && newD != null &&
                (oldD.Quantite != newD.Quantite ||
                 oldD.Posologie != newD.Posologie ||
                 oldD.Frequence != newD.Frequence ||
                 oldD.Duree != newD.Duree))
            {
                detailsDiff.Add(new
                {
                    MedicationId = medicationId,
                    Old = new
                    {
                        oldD.MedicationId,
                        oldD.Quantite,
                        oldD.Posologie,
                        oldD.Frequence,
                        oldD.Duree
                    },
                    New = new
                    {
                        newD.MedicationId,
                        newD.Quantite,
                        newD.Posologie,
                        newD.Frequence,
                        newD.Duree
                    }
                });
            }
        }

        if (detailsDiff.Count > 0)
        {
            diff["Details"] = detailsDiff;
        }

        // -------------------------------------------------
        // Pharmacist name (safe)
        // -------------------------------------------------
        string? pharmacistName = pres.Pharmacist == null
            ? null
            : $"{pres.Pharmacist.Nom} {pres.Pharmacist.Prenom}".Trim();

        // -------------------------------------------------
        // Persist audit log
        // -------------------------------------------------
        _db.AuditLogs.Add(new AuditLog
        {
            TableName = "Prescriptions",
            Action = "Update",
            PharmacistId = pharmacistId,
            PharmacistName = pharmacistName,
            AuditData = JsonSerializer.Serialize(
                new { BeforeAfter = diff },
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }),
            Timestamp = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
    }

}
