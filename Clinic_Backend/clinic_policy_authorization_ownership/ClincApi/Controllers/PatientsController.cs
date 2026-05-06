using ClincApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatientBusinessLayer;
using SharedLayer.DTOs.Patients;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Patients")]
    public class Patients : ControllerBase
    {
        [HttpGet("All", Name = "GetAllPatients")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<PatientDTO>> GetAllPatients()
        {
            List<PatientDTO> patientsList = Patient.GetAllPatients();

            if (patientsList.Count == 0)
                return NotFound("No Patients Found!");

            return Ok(patientsList);
        }

        [HttpGet("{id}", Name = "GetPatientsById")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDTO>> GetPatientById(
            int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (id < 1)
                return BadRequest($"Not accepted ID {id}");

            Patient patient = Patient.Find(id);

            if (patient == null)
                return NotFound($"Patient with ID {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.PatientOwnerOrAdminOrDoctor);

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(patient.PatientDTO);
        }

        [HttpPost(Name = "AddPatient")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<PatientDTO> AddPatient(CreatePatientRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.DateOfBirth.HasValue && request.DateOfBirth.Value > DateTime.Today)
                return BadRequest("Date of birth cannot be in the future.");

            var patient = new Patient
            {
                Mode = Patient.enMode.AddNew,
                UserId = request.UserId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth,
                Phone = request.Phone
            };

            if (!patient.Save())
                return StatusCode(500, "Failed to create patient.");

            return CreatedAtRoute(
                "GetPatientsById",
                new { id = patient.PatientId },
                patient.PatientDTO
            );
        }

        [HttpPut("{id}", Name = "UpdatePatient")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDTO>> UpdatePatient(
            int id,
            UpdatePatientDTO updatePatient,
            [FromServices] IAuthorizationService authorizationService)
        {
            if (id < 1 || updatePatient == null ||
                string.IsNullOrEmpty(updatePatient.FirstName) ||
                string.IsNullOrEmpty(updatePatient.LastName) ||
                string.IsNullOrEmpty(updatePatient.Phone) ||
                string.IsNullOrEmpty(updatePatient.Gender) ||
                updatePatient.DateOfBirth > DateTime.Now)
            {
                return BadRequest("Invalid Patient data.");
            }

            Patient patient = Patient.Find(id);

            if (patient == null)
                return NotFound($"Patient with ID {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.PatientOwnerOrAdmin);

            if (!authResult.Succeeded)
                return Forbid();

            patient.FirstName = updatePatient.FirstName;
            patient.LastName = updatePatient.LastName;
            patient.Gender = updatePatient.Gender;
            patient.DateOfBirth = updatePatient.DateOfBirth;
            patient.Phone = updatePatient.Phone;
            patient.Save();

            return Ok(patient.PatientDTO);
        }

        [HttpDelete("{id}", Name = "DeletePatient")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePatient(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted ID {id}");

            if (Patient.Delete(id))
                return Ok($"Patient with ID {id} has been deleted.");

            return NotFound($"Patient with ID {id} not found. no rows deleted!");
        }
    }
}
