using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartDairy.Interface;
using SmartDairy.Response;

namespace SmartDairy.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportRepository _reportRepository;

        public ReportsController(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        // =========================
        // Daily Report
        // =========================

        [Authorize(Roles = "Admin,Operator")]
        [HttpGet("daily")]
        public async Task<IActionResult> DailyReport(DateTime date)
        {
            var data = await _reportRepository.GetDailyReportAsync(date);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Daily report fetched successfully.",
                Data = data
            });
        }

        // =========================
        // Monthly Report
        // =========================

        [Authorize(Roles = "Admin,Operator")]
        [HttpGet("monthly")]
        public async Task<IActionResult> MonthlyReport(int month, int year)
        {
            var data = await _reportRepository.GetMonthlyReportAsync(month, year);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Monthly report fetched successfully.",
                Data = data
            });
        }

        // =========================
        // Farmer Ledger
        // =========================

        [Authorize(Roles = "Admin,Operator")]
        [HttpGet("ledger/{farmerId}")]
        public async Task<IActionResult> FarmerLedger(int farmerId)
        {
            var data = await _reportRepository.GetFarmerLedgerAsync(farmerId);

            if (data == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Farmer not found."
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Farmer ledger fetched successfully.",
                Data = data
            });
        }
    }
}