using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public class ChapsPaymentValidator : IPaymentValidator
    {
        public PaymentScheme Scheme => PaymentScheme.Chaps;

        public PaymentValidationResult Validate(Account account, MakePaymentRequest request)
        {
            if (!account.AllowedPaymentSchemes.HasFlag(AllowedPaymentSchemes.Chaps))
            {
                return PaymentValidationResult.Fail(PaymentFailureReason.SCHEME_NOT_ALLOWED);
            }

            if (account.Status != AccountStatus.Live)
            {
                return PaymentValidationResult.Fail(PaymentFailureReason.ACCOUNT_NOT_LIVE);
            }

            return PaymentValidationResult.Success();
        }
    }
}
