using HotelBooking.Dtos;
using HotelBooking.Models;
using HotelBooking.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HotelBooking.Controllers
{
    [ApiController]
    [Route("rooms")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _roomService.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _roomService.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound(new { message = $"Room {id} was not found" });
            }
            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateRoomDto dto)
        {
            var result = await _roomService.IsRoomCreatedAsync(dto.Number);
            if (result)
            {
                return Conflict(new { message = $"The room {dto.Number} already exists" });
            }
            var room = new Room
            {
                Number = dto.Number,
                Type = dto.Type,
                Capacity = dto.Capacity,
                Price = dto.Price,
            };
            return Ok(await _roomService.CreateAsync(room));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateRoomDto dto)
        {
            var secRes = await _roomService.IsRoomCreatedAsync(dto.Number, id);
            if (secRes)
            {
                return Conflict(new { message = $"The room {dto.Number} already exists" });
            }
            var room = new Room
            {
                Number = dto.Number,
                Type = dto.Type,
                Capacity = dto.Capacity,
                Price = dto.Price,
            };
            var result = await _roomService.UpdateAsync(id, room);
            if (result == null)
            {
                return NotFound(new { message = $"Room {id} was not found" });
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var secRes = await _roomService.IsRoomHaveBooking(id);
            if (secRes)
            {
                return Conflict(new { message = "This room has bookings and cannot be deleted" });
            }
            var result = await _roomService.DeleteAsync(id);
            if (result == null)
            {
                return NotFound(new { message = $"Room {id} was not found" });
            }
            return Ok(result);
        }
    }
}