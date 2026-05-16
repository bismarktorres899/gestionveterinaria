
using AutoMapper;
using GestionVeterinaria.Application.DTOs.Medicamento;
using GestionVeterinaria.Domain.Entities;
using GestionVeterinaria.Application.DTOs.Mascota;
using GestionVeterinaria.Domain;

namespace GestionVeterinaria.Application.Mapping
{
    public class MappingProfile: Profile
    {

            public MappingProfile()
            {


             // Este es el bloque que ves en su pantalla:
              CreateMap<Medicamento, MedicamentoDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore()); // Ignora el ID al mapear de vuelta

               // Estos son para las acciones de Crear y Editar
              CreateMap<MedicamentoCrearDto, Medicamento>();

               CreateMap<MedicamentoEditarDto, Medicamento>()
                  .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            // Lo anterior es para que no sobreescriba con nulos (lo que ves en su línea 17)







            // Mapeos para el módulo de Mascotas
            CreateMap<Mascota, MascotaDto>().ReverseMap();
            CreateMap<MascotaCrearDto, Mascota>();
            CreateMap<MascotaEditarDto, Mascota>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

















        }



    }
}
