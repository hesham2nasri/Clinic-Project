using ClincApi.Authorization;
using DoctoBusinessLayer;
using SharedLayer.DTOs.Doctors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SharedLayer.DTOs.Doctors;

namespace ClincApi.Controllers
{
    
        [ApiController]
    [Authorize(Policy = AppPolicies.AdminOrDoctor)]
        [Route("api/Doctors")]
        public class DoctorsController : Controller
        {
            /* ===================== GET ALL ===================== */

            [HttpGet("All", Name = "GetAllDoctors")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public ActionResult<IEnumerable<DoctorDTO>> GetAllDoctors()
            {
                List<DoctorDTO> doctors = Doctor.GetAllDoctors();

                if (doctors.Count == 0)
                    return NotFound("No Doctors Found!");

                return Ok(doctors);
            }

            /* ===================== GET BY ID ===================== */

            [HttpGet("{id}", Name = "GetDoctorById")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public ActionResult<DoctorDTO> GetDoctorById(int id)
            {
                if (id < 1)
                    return BadRequest($"Not accepted ID {id}");

                Doctor doctor = Doctor.Find(id);

                if (doctor == null)
                    return NotFound($"Doctor with ID {id} not found.");

                return Ok(doctor.DoctorDTO);
            }

            /* ===================== CREATE ===================== */

            [HttpPost(Name = "AddDoctor")]
            [Authorize(Policy = AppPolicies.AdminOnly)]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            public ActionResult<DoctorDTO> AddDoctor(CreateDoctorRequest request)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (request.DateOfBirth.HasValue &&
                    request.DateOfBirth.Value > DateTime.Today)
                    return BadRequest("Date of birth cannot be in the future.");

                var doctor = new Doctor
                {
                    Mode = Doctor.enMode.AddNew,
                    UserId = request.UserId,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Gender = request.Gender,
                    DateOfBirth = request.DateOfBirth,
                    Specialization = request.Specialization
                };

                if (!doctor.Save())
                    return StatusCode(500, "Failed to create doctor.");

                return CreatedAtRoute(
                    "GetDoctorById",
                    new { id = doctor.DoctorId },
                    doctor.DoctorDTO
                );
            }

            /* ===================== UPDATE ===================== */

            [HttpPut("{id}", Name = "UpdateDoctor")]
            [Authorize(Policy = AppPolicies.AdminOnly)]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public ActionResult<DoctorDTO> UpdateDoctor(int id, UpdateDoctorDTO updatedDoctor)
            {
                if (id < 1 || updatedDoctor == null ||
                    string.IsNullOrEmpty(updatedDoctor.FirstName) ||
                    string.IsNullOrEmpty(updatedDoctor.LastName) ||
                    string.IsNullOrEmpty(updatedDoctor.Gender))
                {
                    return BadRequest("Invalid Doctor data.");
                }

                Doctor doctor = Doctor.Find(id);

                if (doctor == null)
                    return NotFound($"Doctor with ID {id} not found.");

                doctor.FirstName = updatedDoctor.FirstName;
                doctor.LastName = updatedDoctor.LastName;
                doctor.Gender = updatedDoctor.Gender;
                doctor.DateOfBirth = updatedDoctor.DateOfBirth;
                doctor.Specialization = updatedDoctor.Specialization;

                doctor.Save();

                return Ok(doctor.DoctorDTO);
            }

            /* ===================== DELETE ===================== */

            [HttpDelete("{id}", Name = "DeleteDoctor")]
            [Authorize(Policy = AppPolicies.AdminOnly)]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            public ActionResult DeleteDoctor(int id)
            {
                if (id < 1)
                    return BadRequest($"Not accepted ID {id}");

                if (DoctoBusinessLayer.Doctor.Delete(id))
                    return Ok($"Doctor with ID {id} has been deleted.");

                return NotFound($"Doctor with ID {id} not found. No rows deleted!");
            }
        }
    }




