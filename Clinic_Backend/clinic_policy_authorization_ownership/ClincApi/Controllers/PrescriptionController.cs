using ClincApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrescriptionBusinessLayer;
using SharedLayer.DTOs.Prescriptions;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Prescriptions")]
    public class PrescriptionsController : ControllerBase
    {
        [HttpGet("All")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<IEnumerable<PrescriptionDTO>> GetAll()
        {
            var list = Prescription.GetAll();
            return list.Count == 0 ? NotFound("No prescriptions found.") : Ok(list);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<PrescriptionDTO>> GetById(
            int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            var presc = Prescription.Find(id);
            if (presc == null)
                return NotFound($"Prescription {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.PrescriptionOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(new PrescriptionDTO
            {
                PrescriptionID = presc.PrescriptionID,
                MedicalRecordID = presc.MedicalRecordID,
                MedicationName = presc.MedicationName,
                Dosage = presc.Dosage,
                Frequency = presc.Frequency,
                StartDate = presc.StartDate,
                EndDate = presc.EndDate,
                SpecialInstructions = presc.SpecialInstructions
            });
        }

        [HttpPost("Create")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<PrescriptionDTO> Create(CreatePrescriptionRequest request)
        {
            var presc = new Prescription
            {
                Mode = Prescription.enMode.AddNew,
                MedicalRecordID = request.MedicalRecordID,
                MedicationName = request.MedicationName,
                Dosage = request.Dosage,
                Frequency = request.Frequency,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                SpecialInstructions = request.SpecialInstructions
            };

            if (!presc.Save())
                return StatusCode(500, "Failed to create prescription.");

            var dto = new PrescriptionDTO
            {
                PrescriptionID = presc.PrescriptionID,
                MedicalRecordID = presc.MedicalRecordID,
                MedicationName = presc.MedicationName,
                Dosage = presc.Dosage,
                Frequency = presc.Frequency,
                StartDate = presc.StartDate,
                EndDate = presc.EndDate,
                SpecialInstructions = presc.SpecialInstructions
            };

            return CreatedAtAction(nameof(GetById), new { id = presc.PrescriptionID }, dto);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        public ActionResult<PrescriptionDTO> Update(int id, UpdatePrescriptionRequest request)
        {
            var presc = Prescription.Find(id);
            if (presc == null)
                return NotFound($"Prescription {id} not found.");

            presc.Mode = Prescription.enMode.Update;
            presc.MedicationName = request.MedicationName;
            presc.Dosage = request.Dosage;
            presc.Frequency = request.Frequency;
            presc.StartDate = request.StartDate;
            presc.EndDate = request.EndDate;
            presc.SpecialInstructions = request.SpecialInstructions;

            if (!presc.Save())
                return StatusCode(500, "Failed to update prescription.");

            return Ok(new PrescriptionDTO
            {
                PrescriptionID = presc.PrescriptionID,
                MedicalRecordID = presc.MedicalRecordID,
                MedicationName = presc.MedicationName,
                Dosage = presc.Dosage,
                Frequency = presc.Frequency,
                StartDate = presc.StartDate,
                EndDate = presc.EndDate,
                SpecialInstructions = presc.SpecialInstructions
            });
        }
    }
}
