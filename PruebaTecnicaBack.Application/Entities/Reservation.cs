using System;

namespace PruebaTecnicaBack.Application.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime ReservationDate { get; set; }

        public string Status { get; set; } = "Pendiente";
    }
}