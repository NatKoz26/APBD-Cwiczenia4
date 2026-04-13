using System;
using System.Collections.Generic;
using System.Linq;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly RenewalValidator _validator;
        private readonly CustomerRepository _customerRepository;
        private readonly SubscriptionPlanRepository _planRepository;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly ISupportFeeCalculator _supportFeeCalculator;
        private readonly IEnumerable<IPaymentFee> _paymentFees;
        private readonly ITaxCalculator _taxCalculator;
        private readonly IBillingGateway _billingGateway;
        private readonly IInvoiceFactory _invoiceFactory;

        public SubscriptionRenewalService()
            : this(
                new RenewalValidator(),
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                new DiscountCalculator(),
                new SupportFeeCalculator(),
                new IPaymentFee[]
                {
                    new CardPayment(),
                    new BankTransferPayment(),
                    new PaypalPayment(),
                    new InvoicePayment()
                },
                new TaxCalculator(),
                new BillingGatewayAdapter(),
                new InvoiceFactory())
        {
        }
        public SubscriptionRenewalService(
            RenewalValidator validator,
            CustomerRepository customerRepository,
            SubscriptionPlanRepository planRepository,
            IDiscountCalculator discountCalculator,
            ISupportFeeCalculator supportFeeCalculator,
            IEnumerable<IPaymentFee> paymentFees,
            ITaxCalculator taxCalculator,
            IBillingGateway billingGateway,
            IInvoiceFactory invoiceFactory)
        {
            _validator = validator;
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _discountCalculator = discountCalculator;
            _supportFeeCalculator = supportFeeCalculator;
            _paymentFees = paymentFees;
            _taxCalculator = taxCalculator;
            _billingGateway = billingGateway;
            _invoiceFactory = invoiceFactory;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            
            _validator.Validate(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

           
            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");

            
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            string notes = "";

            
            var (discountAmount, discountNotes) =
                _discountCalculator.Calculate(customer, plan, seatCount, useLoyaltyPoints, baseAmount);

            notes += discountNotes;

            decimal subtotalAfterDiscount = baseAmount - discountAmount;

            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes += "minimum discounted subtotal applied; ";
            }

           
            decimal supportFee = _supportFeeCalculator.Calculate(
                normalizedPlanCode,
                includePremiumSupport,
                ref notes);

            
            var paymentStrategy = _paymentFees
                .FirstOrDefault(p => p.Supports(normalizedPaymentMethod));

            if (paymentStrategy == null)
                throw new ArgumentException("Unsupported payment method");

            decimal paymentFee = paymentStrategy.Calculate(
                subtotalAfterDiscount + supportFee,
                ref notes);

            
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = _taxCalculator.Calculate(taxBase, customer.Country);

            
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            
            var invoice = _invoiceFactory.Create(
                customer,
                normalizedPlanCode,
                normalizedPaymentMethod,
                seatCount,
                baseAmount,
                discountAmount,
                supportFee,
                paymentFee,
                taxAmount,
                finalAmount,
                notes);

            
            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                _billingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
    }
}