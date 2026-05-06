using ClincApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentBusinessLayer;
using SharedLayer.DTOs.Payments;

namespace ClincApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/Payments")]
    public class PaymentsController : ControllerBase
    {
        [HttpGet("All")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        public ActionResult<IEnumerable<PaymentDTO>> GetAll()
        {
            var list = Payment.GetAll();
            if (list.Count == 0)
                return NotFound("No payments found.");

            return Ok(list);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = AppPolicies.AuthenticatedOnly)]
        public async Task<ActionResult<PaymentDTO>> GetById(
            int id,
            [FromServices] IAuthorizationService authorizationService)
        {
            var payment = Payment.Find(id);
            if (payment == null)
                return NotFound($"Payment {id} not found.");

            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                AppPolicies.PaymentOwnerOrAdmin);

            if (!authResult.Succeeded)
                return Forbid();

            return Ok(new PaymentDTO
            {
                PaymentID = payment.PaymentID,
                AppointmentID = payment.AppointmentID,
                PaymentDate = payment.PaymentDate,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod
            });
        }

        [HttpPost("Create")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        public ActionResult<PaymentDTO> Create(CreatePaymentRequest request)
        {
            if (request.Amount <= 0)
                return BadRequest("Amount must be greater than 0.");

            var payment = new Payment
            {
                Mode = Payment.enMode.AddNew,
                AppointmentID = request.AppointmentID,
                PaymentDate = request.PaymentDate,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod
            };

            if (!payment.Save())
                return StatusCode(500, "Failed to create payment.");

            var dto = new PaymentDTO
            {
                PaymentID = payment.PaymentID,
                AppointmentID = payment.AppointmentID,
                PaymentDate = payment.PaymentDate,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod
            };

            return CreatedAtAction(nameof(GetById), new { id = payment.PaymentID }, dto);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        public ActionResult<PaymentDTO> Update(int id, UpdatePaymentRequest request)
        {
            var payment = Payment.Find(id);
            if (payment == null)
                return NotFound($"Payment {id} not found.");

            payment.Mode = Payment.enMode.Update;

            if (request.AppointmentID.HasValue)
                payment.AppointmentID = request.AppointmentID.Value;

            if (request.PaymentDate.HasValue)
                payment.PaymentDate = request.PaymentDate.Value;

            if (request.Amount.HasValue)
            {
                if (request.Amount.Value <= 0)
                    return BadRequest("Amount must be greater than 0.");

                payment.Amount = request.Amount.Value;
            }

            if (!string.IsNullOrEmpty(request.PaymentMethod))
                payment.PaymentMethod = request.PaymentMethod;

            if (!payment.Save())
                return StatusCode(500, "Failed to update payment.");

            return Ok(payment.PaymentDTO);
        }

        [HttpDelete("{id}", Name = "DeletePayment")]
        [Authorize(Policy = AppPolicies.AdminOnly)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePayment(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted ID {id}");

            if (Payment.Delete(id))
                return Ok($"Payment with ID {id} has been deleted.");

            return NotFound($"Payment with ID {id} not found. no rows deleted!");
        }
    }
}
