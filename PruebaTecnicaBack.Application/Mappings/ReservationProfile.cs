using AutoMapper;
using PruebaTecnicaBack.Application.DTOs;
using PruebaTecnicaBack.Application.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PruebaTecnicaBack.Application.Mappings
{
    public class ReservationProfile : Profile
    {
        public ReservationProfile()
        {
          
            CreateMap<Reservation, ReservationDto>();

            CreateMap<ReservationCreateDto, Reservation>();
        }
    }
}