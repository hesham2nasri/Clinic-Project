using AppointmentsBusinessLayer.AppointmentBusinessLayer;
using ClincApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedLayer.DTOs.Appointments;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/appointments")]
    public class AppointmentsController : ControllerBase
    {
        [HttpGet("all", Name = "GetAllAppointments")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<IEnumerable<AppointmentDTO>> GetAll()
        {
            var list = Appointment.GetAll();
            if (list.Count == 0)
                return NotFound("No appointments found.");

            return Ok(list);
        }

        [HttpGet("{id}", Name = "GetAppointmentById")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<AppointmentDTO>> GetById(
            int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            var appointment = Appointment.Find(id);
            if (appointment == null)
                return NotFound($"Appointment {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.AppointmentOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(appointment.DTO);
        }

        [HttpGet("doctor/{doctorId}", Name = "GetAllAppointmentForDoctor")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<IEnumerable<AppointmentDetailsDTO>> GetDoctorAppointments(int doctorId)
        {
            var list = Appointment.GetDoctorAppointments(doctorId);
            if (list.Count == 0)
                return NotFound("No appointments found for this doctor.");

            return Ok(list);
        }

        [HttpGet("patient/{patientId}", Name = "GetAllAppointmentForPatient")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<IEnumerable<AppointmentDetailsDTO>>> GetPatientAppointments(
            int patientId,
            [FromServices] IAuthorizationService authorizationService)
        {
            var authResult = await authorizationService.AuthorizeAsync(
                User,
                patientId,
                AppPolicies.PatientOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            var list = Appointment.GetPatientAppointments(patientId);
            if (list.Count == 0)
                return NotFound("No appointments found for this patient.");

            return Ok(list);
        }

        [HttpPost("AddAppointment")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<AppointmentDTO>> Create(
            Appointment.CreateAppointmentRequest request,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.AppointmentDate < DateTime.Now)
                return BadRequest("Appointment date cannot be in the past.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                request.PatientID,
                AppPolicies.PatientOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            var appointment = new Appointment
            {
                Mode = Appointment.enMode.AddNew,
                PatientID = request.PatientID,
                DoctorID = request.DoctorID,
                AppointmentDate = request.AppointmentDate
            };

            if (!appointment.Save())
                return StatusCode(500, "Failed to create appointment.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = appointment.AppointmentID },
                appointment.DTO
            );
        }

        [HttpPut("{id}", Name = "UpdateAppointment")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<AppointmentDTO>> Update(
            int id,
            Appointment.UpdateAppointmentRequest request,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var appointment = Appointment.Find(id);
            if (appointment == null)
                return NotFound($"Appointment {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.AppointmentOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            if (request.AppointmentDate.Date < DateTime.Today &&
                request.Status == "Scheduled")
                return BadRequest("Appointment date cannot be in the past.");

            appointment.AppointmentDate = request.AppointmentDate;
            appointment.Status = request.Status;

            appointment.Save();
            return Ok(appointment.DTO);
        }

        [HttpPatch("{id}/cancel")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<IActionResult> Cancel(
            int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (id < 1)
                return BadRequest("Invalid appointment id.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.AppointmentOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            if (!Appointment.Cancel(id))
                return NotFound("Appointment not found or cannot be cancelled.");

            return Ok($"Appointment {id} cancelled.");
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public IActionResult Complete(int id)
        {
            if (id < 1)
                return BadRequest("Invalid appointment id.");

            if (!Appointment.Complete(id))
                return NotFound("Appointment not found or cannot be completed.");

            return Ok($"Appointment {id} marked as completed.");
        }
    }
}
