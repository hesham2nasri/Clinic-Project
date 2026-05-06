using ClincApi.Authorization;
using MedicalRecordBusinessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedLayer.DTOs.MedicalRecords;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/MedicalRecords")]
    public class MedicalRecordsController : ControllerBase
    {
        [HttpGet("AllMedicalRecord")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<IEnumerable<MedicalRecordDTO>> GetAll()
        {
            var list = MedicalRecord.GetAll();

            if (list == null || list.Count == 0)
                return NotFound("No medical records found.");

            return Ok(list);
        }

        [HttpGet("MedicalRecordById/{id}")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<MedicalRecordDTO>> GetById(
            int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            var record = MedicalRecord.Find(id);

            if (record == null)
                return NotFound($"Medical record {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.MedicalRecordOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(new MedicalRecordDTO
            {
                MedicalRecordID = record.MedicalRecordID,
                AppointmentID = record.AppointmentID,
                VisitDescription = record.VisitDescription,
                Diagnosis = record.Diagnosis,
                AdditionalNotes = record.AdditionalNotes
            });
        }

        [HttpGet("MedicalRecordByAppointmentId/{appointmentId}")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<MedicalRecordDTO>> GetByAppointment(
            int appointmentId,
            [FromServices] IAuthorizationService authorizationService)
        {
            var record = MedicalRecord.FindByAppointment(appointmentId);

            if (record == null)
                return NotFound($"No medical record found for appointment {appointmentId}.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                record.MedicalRecordID,
                AppPolicies.MedicalRecordOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(new MedicalRecordDTO
            {
                MedicalRecordID = record.MedicalRecordID,
                AppointmentID = record.AppointmentID,
                VisitDescription = record.VisitDescription,
                Diagnosis = record.Diagnosis,
                AdditionalNotes = record.AdditionalNotes
            });
        }

        [HttpPost("Create")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<MedicalRecordDTO> Create(CreateMedicalRecordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var record = new MedicalRecord
            {
                Mode = MedicalRecord.enMode.AddNew,
                AppointmentID = request.AppointmentID,
                VisitDescription = request.VisitDescription,
                Diagnosis = request.Diagnosis,
                AdditionalNotes = request.AdditionalNotes
            };

            if (!record.Save())
                return StatusCode(500, "Failed to create medical record.");

            var created = MedicalRecord.Find(record.MedicalRecordID);

            return Ok(new MedicalRecordDTO
            {
                MedicalRecordID = created.MedicalRecordID,
                AppointmentID = created.AppointmentID,
                VisitDescription = created.VisitDescription,
                Diagnosis = created.Diagnosis,
                AdditionalNotes = created.AdditionalNotes
            });
        }

        [HttpPut("UpdateMedicalRecord/{id}")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<MedicalRecordDTO> Update(int id, UpdateMedicalRecordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var record = MedicalRecord.Find(id);
            if (record == null)
                return NotFound($"Medical record {id} not found.");

            record.VisitDescription = request.VisitDescription;
            record.Diagnosis = request.Diagnosis;
            record.AdditionalNotes = request.AdditionalNotes;

            if (!record.Save())
                return StatusCode(500, "Failed to update medical record.");

            var updated = MedicalRecord.Find(id);

            return Ok(new MedicalRecordDTO
            {
                MedicalRecordID = updated.MedicalRecordID,
                AppointmentID = updated.AppointmentID,
                VisitDescription = updated.VisitDescription,
                Diagnosis = updated.Diagnosis,
                AdditionalNotes = updated.AdditionalNotes
            });
        }
    }
}
