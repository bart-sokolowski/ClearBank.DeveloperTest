using ClearBank.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearBank.DeveloperTest.Validation
{
    public class PaymentValidatorFactory : IPaymentValidatorFactory
    {
        private readonly IReadOnlyDictionary<PaymentScheme, IPaymentValidator> _validators;

        public PaymentValidatorFactory(IEnumerable<IPaymentValidator> validators)
        {
            if (validators is null) throw new ArgumentNullException(nameof(validators));

            _validators = validators
                .GroupBy(v => v.Scheme)
                .ToDictionary(g => g.Key, g => g.Last());
        }

        // resolved the validator based on a given payment scheme
        public bool TryGetValidator(PaymentScheme scheme, out IPaymentValidator validator)
        {
            return _validators.TryGetValue(scheme, out validator);
        }
    }
}
