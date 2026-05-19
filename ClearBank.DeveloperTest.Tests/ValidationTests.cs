using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Validation;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ClearBank.DeveloperTest.Tests
{
    public class ValidationTests
    {
        [Fact]
        public void Validate_ShouldSucceed_WhenBacsAllowed()
        {
            var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs };

            var result = new BacsPaymentValidator().Validate(account, new MakePaymentRequest());

            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldFail_WhenBacsNotAllowed()
        {
            var account = new Account { AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments };

            var result = new BacsPaymentValidator().Validate(account, new MakePaymentRequest());

            result.FailureReason.Should().Be(PaymentFailureReason.SCHEME_NOT_ALLOWED);
        }

        [Fact]
        public void Validate_ShouldFail_WhenFasterPaymentsBalanceInsufficient()
        {
            var account = new Account
            {
                AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments,
                Balance = 50m
            };

            var result = new FasterPaymentsPaymentValidator().Validate(account, new MakePaymentRequest { Amount = 100m });

            result.FailureReason.Should().Be(PaymentFailureReason.INSUFFICIENT_FUNDS);
        }

        [Fact]
        public void Validate_ShouldSucceed_WhenFasterPaymentsAllowedAndFundsSufficient()
        {
            var account = new Account
            {
                AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments,
                Balance = 100m
            };

            var result = new FasterPaymentsPaymentValidator().Validate(account, new MakePaymentRequest { Amount = 100m });

            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_ShouldFail_WhenChapsAccountNotLive()
        {
            var account = new Account
            {
                AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps,
                Status = AccountStatus.Disabled
            };

            var result = new ChapsPaymentValidator().Validate(account, new MakePaymentRequest());

            result.FailureReason.Should().Be(PaymentFailureReason.ACCOUNT_NOT_LIVE);
        }

        [Fact]
        public void Validate_ShouldSucceed_WhenChapsAllowedAndAccountLive()
        {
            var account = new Account
            {
                AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps,
                Status = AccountStatus.Live
            };

            var result = new ChapsPaymentValidator().Validate(account, new MakePaymentRequest());

            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public void TryGetValidator_ShouldReturnValidator_WhenSchemeRegistered()
        {
            var bacs = Mock.Of<IPaymentValidator>(v => v.Scheme == PaymentScheme.Bacs);
            var factory = new PaymentValidatorFactory(new[] { bacs });

            var found = factory.TryGetValidator(PaymentScheme.Bacs, out var validator);

            found.Should().BeTrue();
            validator.Should().BeSameAs(bacs);
        }

        [Fact]
        public void TryGetValidator_ShouldReturnFalse_WhenSchemeNotRegistered()
        {
            var factory = new PaymentValidatorFactory(System.Array.Empty<IPaymentValidator>());

            var found = factory.TryGetValidator(PaymentScheme.Chaps, out var validator);

            found.Should().BeFalse();
            validator.Should().BeNull();
        }
    }
}
