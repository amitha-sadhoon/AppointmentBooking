using AppointmentBooking.Data.Models;
using AppointmentBooking.Data.Repository;
using Microsoft.AspNetCore.Mvc;
using System;

namespace AppointmentBooking.Api.Controllers
{
    [Route("api/appointments")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentRepository _AppointmentRepo;
        public AppointmentController(IAppointmentRepository AppointmentRepo)
        {
            _AppointmentRepo = AppointmentRepo;
        }
       

        [HttpGet]
        public async Task<IActionResult> GetAppointment()
        {
            try
            {
                var appointment = await _AppointmentRepo.GetAppointment();
                return Ok(appointment);
            }
            catch (Exception ex)
            {
                return StatusCode
                    (StatusCodes.Status500InternalServerError, new ResponseModel
                    { StatusCode = 500, Message = "Something went wrong" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }
            try
            {
                await _AppointmentRepo.AddAppointment(appointment);
                return CreatedAtAction(nameof(CreateAppointment), appointment);
            }
            catch (Exception ex)
            {
                {
                    return StatusCode
                            (StatusCodes.Status500InternalServerError, new ResponseModel
                            { StatusCode = 500, Message = "Something went wrong" });
                }
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, [FromBody] Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }
            try
            {
                var existingAppointment = await _AppointmentRepo.GetAppointmentById(appointment.Id);
                if (existingAppointment == null)
                {
                    return NotFound(new ResponseModel { StatusCode = 404, Message = "No resource found" });
                }
                appointment.Id = id; // Ensure ID matches
                await _AppointmentRepo.UpdateAppointment(appointment);
                return Ok(new ResponseModel
                {
                    StatusCode = 200,
                    Message = "Updated Successfully"
                });
            }
            catch (Exception ex)
            {

                return StatusCode
                        (StatusCodes.Status500InternalServerError, new ResponseModel
                        { StatusCode = 500, Message = "Something went wrong" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointment(int id)
        {
            try
            {
                var person = await _AppointmentRepo.GetAppointmentById(id);
                if (person == null)
                {
                    return NotFound(new ResponseModel { StatusCode = 404, Message = "No resource found" });
                }
                return Ok(person);
            }
            catch (Exception ex)
            {
                return StatusCode
                                      (StatusCodes.Status500InternalServerError, new ResponseModel
                                      { StatusCode = 500, Message = "Something went wrong" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            try
            {
                var person = await _AppointmentRepo.GetAppointmentById(id);
                if (person == null)
                {
                    return NotFound(new ResponseModel { StatusCode = 404, Message = "No resource found" });
                }
                await _AppointmentRepo.DeleteAppointment(id);
                return Ok(new ResponseModel { StatusCode = 200, Message = "Deleted Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode
                                      (StatusCodes.Status500InternalServerError, new ResponseModel
                                      { StatusCode = 500, Message = "Something went wrong" });
            }
        }
    }
}
