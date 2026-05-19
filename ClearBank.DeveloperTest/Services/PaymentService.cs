using System;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Validation;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IAccountStoreProvider _storeProvider;
        private readonly IPaymentValidatorFactory _validatorFactory;

        public PaymentService(IAccountStoreProvider storeProvider, IPaymentValidatorFactory validatorFactory)
        {
            _storeProvider = storeProvider ?? throw new ArgumentNullException(nameof(storeProvider));
            _validatorFactory = validatorFactory ?? throw new ArgumentNullException(nameof(validatorFactory));
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));

            var store = _storeProvider.GetStore();
            var account = store.GetAccount(request.DebtorAccountNumber);

            if (account is null)
            {
                // Account not found - Log
                return MakePaymentResult.Fail(PaymentFailureReason.ACCOUNT_NOT_FOUND);
            }

            if (!_validatorFactory.TryGetValidator(request.PaymentScheme, out var validator))
            {
                // No validator found - Log
                return MakePaymentResult.Fail(PaymentFailureReason.UNKNOWN_SCHEME);
            }

            var validation = validator.Validate(account, request);
            if (!validation.IsValid)
            {
                // Validation failed - Log
                return MakePaymentResult.Fail(validation.FailureReason!.Value);
            }

            account.Balance -= request.Amount;
            store.UpdateAccount(account);

            // Payment successful - Log
            return MakePaymentResult.Success();
        }

    }
}
