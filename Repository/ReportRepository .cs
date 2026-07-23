using Microsoft.EntityFrameworkCore;
using SmartDairy.Context;
using SmartDairy.DTO;
using SmartDairy.Interface;

namespace SmartDairy.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly SmartContext _context;

        public ReportRepository(SmartContext context)
        {
            _context = context;
        }


        // ================= Daily Report =================

        public async Task<List<DailyReportDTO>> GetDailyReportAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);


            return await _context.MilkCollections
                .Where(x => x.CollectionDate >= startDate &&
                            x.CollectionDate < endDate)
                .Select(x => new DailyReportDTO
                {
                    FarmerCode = x.Farmer.FarmerCode,
                    FarmerName = x.Farmer.FarmerName,

                    CollectionDate = x.CollectionDate,
                    Shift = x.Shift,
                    AnimalType = x.AnimalType,

                    Liters = x.Liters,
                    Fat = x.Fat,
                    SNF = x.SNF,

                    Rate = x.Rate,
                    Amount = x.Amount
                })
                .ToListAsync();
        }



        // ================= Monthly Report =================

        public async Task<List<MonthlyReportDTO>> GetMonthlyReportAsync(
            int month,
            int year)
        {

            return await _context.MilkCollections

                .Where(x => x.CollectionDate.Month == month &&
                            x.CollectionDate.Year == year)

                .GroupBy(x => new
                {
                    x.Farmer.FarmerCode,
                    x.Farmer.FarmerName
                })

                .Select(g => new MonthlyReportDTO
                {
                    FarmerCode = g.Key.FarmerCode,

                    FarmerName = g.Key.FarmerName,

                    TotalLiters = g.Sum(x => x.Liters),

                    TotalAmount = g.Sum(x => x.Amount)

                })

                .ToListAsync();

        }




        // ================= Farmer Ledger =================


        public async Task<FarmerLedgerDTO?> GetFarmerLedgerAsync(int farmerId)
        {

            var farmer = await _context.Farmers

                .Include(x => x.MilkCollections)

                .Include(x => x.Payments)

                .FirstOrDefaultAsync(x => x.FarmerId == farmerId);



            if (farmer == null)
                return null;



            decimal totalMilk =
                farmer.MilkCollections?
                .Sum(x => x.Liters) ?? 0;



            decimal totalMilkAmount =
                farmer.MilkCollections?
                .Sum(x => x.Amount) ?? 0;



            decimal totalPayment =
                farmer.Payments?
                .Sum(x => x.TotalAmount) ?? 0;




            return new FarmerLedgerDTO
            {

                FarmerId = farmer.FarmerId,

                FarmerCode = farmer.FarmerCode,

                FarmerName = farmer.FarmerName,


                TotalMilk = totalMilk,

                TotalMilkAmount = totalMilkAmount,


                TotalPayment = totalPayment,


                Balance = totalMilkAmount - totalPayment,



                MilkCollections =
                farmer.MilkCollections
                .Select(x => new LedgerMilkDTO
                {

                    CollectionDate = x.CollectionDate,

                    Liters = x.Liters,

                    Amount = x.Amount

                }).ToList(),




                Payments =
                farmer.Payments

                .Select(x => new LedgerPaymentDTO
                {

                    PaymentDate = x.PaymentDate,

                    Amount = x.TotalAmount,

                    PaymentMode = x.PaymentMode,

                    Status = x.Status

                }).ToList()

            };

        }

    }
}