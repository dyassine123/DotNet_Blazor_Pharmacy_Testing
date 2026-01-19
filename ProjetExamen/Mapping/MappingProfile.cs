namespace ProjetExamen.Mapping
{
    using AutoMapper;
    using ProjetExamen.DTOs;
    using ProjetExamen.Models;

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Pharmacist
            CreateMap<Pharmacist, PharmacistDTO>()
            .ForMember(dest => dest.Email, opt => opt.Ignore());

            CreateMap<RegisterPharmacistDTO, Pharmacist>()
                .ForMember(dest => dest.DateInscription, opt => opt.MapFrom(_ => DateTime.UtcNow));

            CreateMap<PharmacistUpdateDTO, Pharmacist>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Patient
            CreateMap<Patient, PatientDTO>();
            CreateMap<PatientCreateDTO, Patient>();
            CreateMap<PatientUpdateDTO, Patient>();

            // Medication
            CreateMap<Medication, MedicationDTO>();
            CreateMap<MedicationCreateDTO, Medication>();
            CreateMap<MedicationUpdateDTO, Medication>();

            // Prescription
            CreateMap<Prescription, PrescriptionDTO>();
            CreateMap<PrescriptionDetail, PrescriptionDetailDTO>();

            CreateMap<PrescriptionCreateDTO, Prescription>()
                .ForMember(dest => dest.DatePrescription, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<PrescriptionDetailCreateDTO, PrescriptionDetail>();
        }
    }

}
