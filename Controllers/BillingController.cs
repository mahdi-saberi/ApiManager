using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiManager.Data;
using ApiManager.Models;
using Microsoft.AspNetCore.Authorization;

namespace ApiManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ApiAccess")]
    public class BillingController : ControllerBase
    {
        private readonly ApiManagerContext _context;
        private readonly ILogger<BillingController> _logger;

        public BillingController(ApiManagerContext context, ILogger<BillingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Billing
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<BillingRecord>>> GetBillingRecords(
            [FromQuery] string? status = null,
            [FromQuery] string? type = null,
            [FromQuery] int? developerId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.BillingRecords
                    .Include(b => b.Developer)
                    .Include(b => b.ApiSubscription)
                    .Include(b => b.ApiDefinition)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(status))
                    query = query.Where(b => b.Status == status);

                if (!string.IsNullOrEmpty(type))
                    query = query.Where(b => b.Type == type);

                if (developerId.HasValue)
                    query = query.Where(b => b.DeveloperId == developerId.Value);

                if (startDate.HasValue)
                    query = query.Where(b => b.BillingDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(b => b.BillingDate <= endDate.Value);

                // Apply pagination
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                var billingRecords = await query
                    .OrderByDescending(b => b.BillingDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Total-Pages", totalPages.ToString());
                Response.Headers.Add("X-Current-Page", page.ToString());

                _logger.LogInformation("Retrieved {Count} billing records", billingRecords.Count);
                return Ok(billingRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving billing records");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Billing/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BillingRecord>> GetBillingRecord(int id)
        {
            try
            {
                var billingRecord = await _context.BillingRecords
                    .Include(b => b.Developer)
                    .Include(b => b.ApiSubscription)
                    .Include(b => b.ApiDefinition)
                    .Include(b => b.LineItems)
                    .Include(b => b.PaymentAttempts)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (billingRecord == null)
                {
                    _logger.LogWarning("Billing record with ID {Id} not found", id);
                    return NotFound();
                }

                _logger.LogInformation("Retrieved billing record with ID {Id}", id);
                return Ok(billingRecord);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving billing record with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Billing
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<BillingRecord>> CreateBillingRecord(BillingRecord billingRecord)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    billingRecord.CreatedAt = DateTime.UtcNow;
                    billingRecord.Status = "Pending";

                    // Generate invoice number if not provided
                    if (string.IsNullOrEmpty(billingRecord.InvoiceNumber))
                    {
                        billingRecord.InvoiceNumber = GenerateInvoiceNumber();
                    }

                    _context.BillingRecords.Add(billingRecord);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Created new billing record with ID {Id}", billingRecord.Id);
                    return CreatedAtAction(nameof(GetBillingRecord), new { id = billingRecord.Id }, billingRecord);
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating billing record");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/Billing/5
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdateBillingRecord(int id, BillingRecord billingRecord)
        {
            try
            {
                if (id != billingRecord.Id)
                {
                    return BadRequest();
                }

                var existingBillingRecord = await _context.BillingRecords.FindAsync(id);
                if (existingBillingRecord == null)
                {
                    _logger.LogWarning("Billing record with ID {Id} not found for update", id);
                    return NotFound();
                }

                // Update fields
                existingBillingRecord.Type = billingRecord.Type;
                existingBillingRecord.Status = billingRecord.Status;
                existingBillingRecord.Amount = billingRecord.Amount;
                existingBillingRecord.TaxAmount = billingRecord.TaxAmount;
                existingBillingRecord.TotalAmount = billingRecord.TotalAmount;
                existingBillingRecord.DiscountAmount = billingRecord.DiscountAmount;
                existingBillingRecord.RefundAmount = billingRecord.RefundAmount;
                existingBillingRecord.Currency = billingRecord.Currency;
                existingBillingRecord.RequestCount = billingRecord.RequestCount;
                existingBillingRecord.OverageRequests = billingRecord.OverageRequests;
                existingBillingRecord.PricePerRequest = billingRecord.PricePerRequest;
                existingBillingRecord.UsagePeriod = billingRecord.UsagePeriod;
                existingBillingRecord.PaymentMethod = billingRecord.PaymentMethod;
                existingBillingRecord.TransactionId = billingRecord.TransactionId;
                existingBillingRecord.PaymentGateway = billingRecord.PaymentGateway;
                existingBillingRecord.PaymentStatus = billingRecord.PaymentStatus;
                existingBillingRecord.BillingAddress = billingRecord.BillingAddress;
                existingBillingRecord.BillingCity = billingRecord.BillingCity;
                existingBillingRecord.BillingCountry = billingRecord.BillingCountry;
                existingBillingRecord.BillingPostalCode = billingRecord.BillingPostalCode;
                existingBillingRecord.TaxId = billingRecord.TaxId;
                existingBillingRecord.TaxRate = billingRecord.TaxRate;
                existingBillingRecord.TaxDescription = billingRecord.TaxDescription;
                existingBillingRecord.Notes = billingRecord.Notes;
                existingBillingRecord.Metadata = billingRecord.Metadata;
                existingBillingRecord.UpdatedAt = DateTime.UtcNow;

                // Update timestamps based on status changes
                if (existingBillingRecord.Status != billingRecord.Status)
                {
                    switch (billingRecord.Status)
                    {
                        case "Paid":
                            existingBillingRecord.PaidDate = DateTime.UtcNow;
                            break;
                    }
                }

                _context.Entry(existingBillingRecord).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BillingRecordExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                _logger.LogInformation("Updated billing record with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating billing record with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/Billing/5
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteBillingRecord(int id)
        {
            try
            {
                var billingRecord = await _context.BillingRecords.FindAsync(id);
                if (billingRecord == null)
                {
                    _logger.LogWarning("Billing record with ID {Id} not found for deletion", id);
                    return NotFound();
                }

                _context.BillingRecords.Remove(billingRecord);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted billing record with ID {Id}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting billing record with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Billing/5/mark-as-paid
        [HttpPost("{id}/mark-as-paid")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> MarkAsPaid(int id, [FromBody] object paymentDetails)
        {
            try
            {
                var billingRecord = await _context.BillingRecords.FindAsync(id);
                if (billingRecord == null)
                {
                    return NotFound();
                }

                if (billingRecord.Status == "Paid")
                {
                    return BadRequest("Billing record is already marked as paid");
                }

                billingRecord.Status = "Paid";
                billingRecord.PaidDate = DateTime.UtcNow;
                billingRecord.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Marked billing record with ID {Id} as paid", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking billing record with ID {Id} as paid", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Billing/summary
        [HttpGet("summary")]
        public async Task<ActionResult<object>> GetBillingSummary(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var query = _context.BillingRecords.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(b => b.BillingDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(b => b.BillingDate <= endDate.Value);

                var summary = await query
                    .GroupBy(b => b.Status)
                    .Select(g => new
                    {
                        Status = g.Key,
                        Count = g.Count(),
                        TotalAmount = g.Sum(b => b.TotalAmount),
                        AverageAmount = g.Average(b => b.TotalAmount)
                    })
                    .ToListAsync();

                var totalRecords = await query.CountAsync();
                var totalAmount = await query.SumAsync(b => b.TotalAmount);
                var totalPaid = await query.Where(b => b.Status == "Paid").SumAsync(b => b.TotalAmount);
                var totalPending = await query.Where(b => b.Status == "Pending").SumAsync(b => b.TotalAmount);

                var result = new
                {
                    TotalRecords = totalRecords,
                    TotalAmount = totalAmount,
                    TotalPaid = totalPaid,
                    TotalPending = totalPending,
                    Summary = summary
                };

                _logger.LogInformation("Retrieved billing summary");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving billing summary");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/Billing/revenue
        [HttpGet("revenue")]
        public async Task<ActionResult<object>> GetRevenueAnalytics(
            [FromQuery] string groupBy = "month",
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var query = _context.BillingRecords
                    .Where(b => b.Status == "Paid")
                    .AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(b => b.PaidDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(b => b.PaidDate <= endDate.Value);

                object revenue;

                switch (groupBy.ToLower())
                {
                    case "day":
                        revenue = await GetDailyRevenue(query);
                        break;
                    case "week":
                        revenue = await GetWeeklyRevenue(query);
                        break;
                    case "month":
                    default:
                        revenue = await GetMonthlyRevenue(query);
                        break;
                }

                _logger.LogInformation("Retrieved revenue analytics grouped by {GroupBy}", groupBy);
                return Ok(revenue);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving revenue analytics");
                return StatusCode(500, "Internal server error");
            }
        }

        private async Task<object> GetDailyRevenue(IQueryable<BillingRecord> query)
        {
            return await query
                .GroupBy(b => b.PaidDate.Value.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalAmount),
                    AverageRevenue = g.Average(b => b.TotalAmount)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();
        }

        private async Task<object> GetWeeklyRevenue(IQueryable<BillingRecord> query)
        {
            return await query
                .GroupBy(b => new { Year = b.PaidDate.Value.Year, Week = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(b.PaidDate.Value, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday) })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Week = g.Key.Week,
                    Count = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalAmount),
                    AverageRevenue = g.Average(b => b.TotalAmount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Week)
                .ToListAsync();
        }

        private async Task<object> GetMonthlyRevenue(IQueryable<BillingRecord> query)
        {
            return await query
                .GroupBy(b => new { b.PaidDate.Value.Year, b.PaidDate.Value.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalAmount),
                    AverageRevenue = g.Average(b => b.TotalAmount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();
        }

        private string GenerateInvoiceNumber()
        {
            var prefix = "INV";
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd");
            var random = new Random().Next(1000, 9999);
            return $"{prefix}-{timestamp}-{random}";
        }

        private bool BillingRecordExists(int id)
        {
            return _context.BillingRecords.Any(e => e.Id == id);
        }
    }
} 