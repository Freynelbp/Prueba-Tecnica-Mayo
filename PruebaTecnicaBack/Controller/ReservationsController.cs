using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaBack.Application.DTOs;
using PruebaTecnicaBack.Application.Entities;
using PruebaTecnicaBack.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PruebaTecnicaBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationRepository _repository;
        private readonly IMapper _mapper;

        public ReservationsController(IReservationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetAll()
        {
            var reservations = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ReservationDto>>(reservations);
            return Ok(dtos);
        }

        
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ReservationDto>> Create([FromBody] ReservationCreateDto createDto)
        {
            if (createDto == null || string.IsNullOrEmpty(createDto.CustomerName))
            {
                return BadRequest("Datos de reserva inválidos");
            }

            var reservation = _mapper.Map<Reservation>(createDto);
            reservation.Status = "Pendiente"; 
            await _repository.AddAsync(reservation);

            var resultDto = _mapper.Map<ReservationDto>(reservation);
            return CreatedAtAction(nameof(GetAll), new { id = resultDto.Id }, resultDto);
        }

        
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReservationCreateDto updateDto)
        {
            var existingReservation = await _repository.GetByIdAsync(id);
            if (existingReservation == null) return NotFound();

            _mapper.Map(updateDto, existingReservation);

            await _repository.UpdateAsync(existingReservation);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingReservation = await _repository.GetByIdAsync(id);
            if (existingReservation == null)
            {
                return NotFound("La reserva especificada no existe");
            }

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}