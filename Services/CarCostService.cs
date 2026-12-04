using WebsiteBanXe.Models;

namespace WebsiteBanXe.Services
{
    public class CarCostService
    {
        public CostBreakdown CalculateRollingCost(Car car, string province, bool includeBodyInsurance = true)
        {
            var effectivePrice = car.EffectivePrice;
            bool isEv = car.FuelType.Contains("Điện", StringComparison.OrdinalIgnoreCase) ||
                        car.FuelType.Contains("EV", StringComparison.OrdinalIgnoreCase);

            // Lệ phí trước bạ: Xe điện 0% (ưu đãi), Hà Nội 12%, TP.HCM và tỉnh khác 10%
            decimal taxRate = 10m;
            if (isEv)
            {
                taxRate = 0m;
            }
            else if (province.Contains("Hà Nội", StringComparison.OrdinalIgnoreCase))
            {
                taxRate = 12m;
            }

            decimal taxAmount = Math.Round(effectivePrice * (taxRate / 100m), 0);

            // Phí biển số: Hà Nội & TP.HCM = 20.000.000đ, Tỉnh/Thành khác = 1.000.000đ
            decimal plateFee = (province.Contains("Hà Nội", StringComparison.OrdinalIgnoreCase) ||
                                province.Contains("Hồ Chí Minh", StringComparison.OrdinalIgnoreCase))
                ? 20000000m
                : 1000000m;

            decimal inspectionFee = 340000m;
            decimal roadFee = 1560000m;
            decimal civilInsurance = car.Seats <= 5 ? 480700m : 873400m;
            decimal bodyInsurance = includeBodyInsurance ? Math.Round(effectivePrice * 0.014m, 0) : 0m;

            decimal totalRolling = effectivePrice + taxAmount + plateFee + inspectionFee + roadFee + civilInsurance + bodyInsurance;

            return new CostBreakdown
            {
                ListedPrice = car.Price,
                NegotiatedPrice = effectivePrice,
                Province = province,
                RegistrationTaxRate = taxRate,
                RegistrationTaxAmount = taxAmount,
                LicensePlateFee = plateFee,
                InspectionFee = inspectionFee,
                RoadMaintenanceFee = roadFee,
                CivilInsuranceFee = civilInsurance,
                BodyInsuranceFee = bodyInsurance,
                TotalRollingPrice = totalRolling
            };
        }

        public List<InstallmentScheduleRow> CalculateInstallmentSchedule(decimal carPrice, int loanPercentage, int years, decimal annualInterestRate)
        {
            var schedule = new List<InstallmentScheduleRow>();
            int totalMonths = years * 12;
            if (totalMonths <= 0 || loanPercentage <= 0) return schedule;

            decimal loanAmount = Math.Round(carPrice * (loanPercentage / 100m), 0);
            decimal monthlyPrincipal = Math.Round(loanAmount / totalMonths, 0);
            decimal monthlyRate = (annualInterestRate / 100m) / 12m;

            decimal balance = loanAmount;
            for (int m = 1; m <= totalMonths; m++)
            {
                decimal interest = Math.Round(balance * monthlyRate, 0);
                decimal principal = (m == totalMonths) ? balance : monthlyPrincipal;
                decimal closing = Math.Max(0, balance - principal);

                schedule.Add(new InstallmentScheduleRow
                {
                    Month = m,
                    OpeningBalance = balance,
                    PrincipalPayment = principal,
                    InterestPayment = interest,
                    TotalMonthlyPayment = principal + interest,
                    ClosingBalance = closing
                });

                balance = closing;
            }

            return schedule;
        }
    }
}

