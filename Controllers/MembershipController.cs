// Controllers/MembershipController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLibrarySystem.DTOs;
using OnlineLibrarySystem.Services;
using System.Security.Claims;
//using System.Web.Http;

namespace OnlineLibrarySystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembershipController : ControllerBase
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _membershipService.GetAllPlans();
            return Ok(plans);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeDto subscribeDto)
        {
            var customerId = GetCurrentUserId();
            var result = await _membershipService.Subscribe(customerId,
                subscribeDto.MembershipId, subscribeDto.Duration);

            if (result)
                return Ok(new { message = "Subscription successful" });
            return BadRequest(new { message = "Subscription failed" });
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("cancel")]
        public async Task<IActionResult> CancelSubscription()
        {
            var customerId = GetCurrentUserId();
            var result = await _membershipService.CancelSubscription(customerId);

            if (result)
                return Ok(new { message = "Subscription cancelled" });
            return BadRequest(new { message = "Cancellation failed" });
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("renew")]
        public async Task<IActionResult> RenewSubscription()
        {
            var customerId = GetCurrentUserId();
            var result = await _membershipService.RenewSubscription(customerId);

            if (result)
                return Ok(new { message = "Subscription renewed" });
            return BadRequest(new { message = "Renewal failed" });
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim);
        }
    }
}
