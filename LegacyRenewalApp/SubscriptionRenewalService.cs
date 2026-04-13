using System;
using System.Collections.Generic;
using System.Linq;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IBillingGateway _billingGateway;
        private readonly ISubscriptionRenewalValidator _validator;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly ISupportFeeCalculator _supportFeeCalculator;
        private readonly IPaymentFeeCalculator _paymentFeeCalculator;
        private readonly ITaxCalculator _taxCalculator;

        // Конструктор за замовчуванням - для сумісності
        public SubscriptionRenewalService()
        {
            _customerRepository = new CustomerRepository();
            _planRepository = new SubscriptionPlanRepository();
            _billingGateway = new LegacyBillingGatewayAdapter();
            _validator = new SubscriptionRenewalValidator();
            _discountCalculator = new DiscountCalculator();
            _supportFeeCalculator = new SupportFeeCalculator();
            _paymentFeeCalculator = new PaymentFeeCalculator();
            _taxCalculator = new TaxCalculator();
        }

        // Конструктор для тестів / DI
        public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IBillingGateway billingGateway,
            ISubscriptionRenewalValidator validator,
            IDiscountCalculator discountCalculator,
            ISupportFeeCalculator supportFeeCalculator,
            IPaymentFeeCalculator paymentFeeCalculator,
            ITaxCalculator taxCalculator)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
            _planRepository = planRepository ?? throw new ArgumentNullException(nameof(planRepository));
            _billingGateway = billingGateway ?? throw new ArgumentNullException(nameof(billingGateway));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _discountCalculator = discountCalculator ?? throw new ArgumentNullException(nameof(discountCalculator));
            _supportFeeCalculator = supportFeeCalculator ?? throw new ArgumentNullException(nameof(supportFeeCalculator));
            _paymentFeeCalculator = paymentFeeCalculator ?? throw new ArgumentNullException(nameof(paymentFeeCalculator));
            _taxCalculator = taxCalculator ?? throw new ArgumentNullException(nameof(taxCalculator));
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            var normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            var normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            _validator.Validate(customerId, normalizedPlanCode, seatCount, 
                               normalizedPaymentMethod, customer);

            // Base amount
            var baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            // Discount
            var (discountAmount, discountNotes) = _discountCalculator.Calculate(
                customer, plan, seatCount, baseAmount, useLoyaltyPoints);

            var subtotalAfterDiscount = baseAmount - discountAmount;
            var notes = new List<string>();
            
            if (!string.IsNullOrWhiteSpace(discountNotes))
                notes.AddRange(discountNotes.Split(';').Select(n => n.Trim()).Where(n => !string.IsNullOrEmpty(n)));
            
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes.Add("minimum discounted subtotal applied");
            }

            // Support fee
            var (supportFee, supportNote) = _supportFeeCalculator.Calculate(normalizedPlanCode, includePremiumSupport);
            if (!string.IsNullOrWhiteSpace(supportNote))
                notes.Add(supportNote);

            // Payment fee
            var paymentSubtotal = subtotalAfterDiscount + supportFee;
            var (paymentFee, paymentNote) = _paymentFeeCalculator.Calculate(normalizedPaymentMethod, paymentSubtotal);
            if (!string.IsNullOrWhiteSpace(paymentNote))
                notes.Add(paymentNote);

            // Tax
            var taxRate = _taxCalculator.GetRate(customer.Country);
            var taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            var taxAmount = Math.Round(taxBase * taxRate, 2, MidpointRounding.AwayFromZero);
            
            // Final amount
            var finalAmount = Math.Round(taxBase + taxAmount, 2, MidpointRounding.AwayFromZero);
            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes.Add("minimum invoice amount applied");
            }

            // Build invoice
            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = discountAmount,
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = paymentFee,
                TaxAmount = taxAmount,
                FinalAmount = finalAmount,
                Notes = string.Join("; ", notes),
                GeneratedAt = DateTime.UtcNow
            };

            // Save and send
            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                var subject = "Subscription renewal invoice";
                var body = $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                          $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";
                _billingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
    }
}