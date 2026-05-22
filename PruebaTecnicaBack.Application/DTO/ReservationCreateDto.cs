using System;

namespace PruebaTecnicaBack.Application.DTOs
{
    public class ReservationCreateDto
    {
        public string CustomerName { get; set; } = string.Empty;

        public DateTime ReservationDate { get; set; }
    }
}