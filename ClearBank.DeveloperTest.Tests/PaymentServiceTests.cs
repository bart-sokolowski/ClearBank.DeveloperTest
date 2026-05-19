using System;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Validation;
using FluentAssertions;
using Moq;
using Xunit;

namespace ClearBank.DeveloperTest.Tests
{
    public class PaymentServiceTests
    {
        private readonly Mock<IAccountStore> _store = new();
        private readonly Mock<IAccountStoreProvider> _provider = new();
        private readonly Mock<IPaymentValidatorFactory> _validatorFactory = new();

        public PaymentServiceTests()
        {
            _provider.Setup(p => p.GetStore()).Returns(_store.Object);
        }

        private PaymentService CreateSut() => new(
           _provider.Object,
           _validatorFactory.Object);

        private static MakePaymentRequest Request(decimal amount = 100m) => new()
        {
            DebtorAccountNumber = "ACC-1",
            Amount = amount,
            PaymentScheme = PaymentScheme.FasterPayments,
            PaymentDate = DateTime.UtcNow
        };

        [Fact]
        public void MakePayment_ShouldFail_WhenAccountNotFound()
        {
            _store.Setup(s => s.GetAccount("ACC-1")).Returns((Account)null);

            var result = CreateSut().MakePayment(Request());

            result.IsSuccess.Should().BeFalse();
            result.FailureReason.Should().Be(PaymentFailureReason.ACCOUNT_NOT_FOUND);
            _store.Verify(s => s.UpdateAccount(It.IsAny<Account>()), Times.Never);
        }

        [Fact]
        public void MakePayment_ShouldFail_WhenSchemeNotRegistered()
        {
            _store.Setup(s => s.GetAccount("ACC-1")).Returns(new Account());
            IPaymentValidator missing = null;
            _validatorFactory.Setup(f => f.TryGetValidator(It.IsAny<PaymentScheme>(), out missing)).Returns(false);

            var result = CreateSut().MakePayment(Request());

            result.FailureReason.Should().Be(PaymentFailureReason.UNKNOWN_SCHEME);
            _store.Verify(s => s.UpdateAccount(It.IsAny<Account>()), Times.Never);
        }

        [Fact]
        public void MakePayment_ShouldFail_WhenValidatorRejects()
        {
            var account = new Account { Balance = 1_000m };
            _store.Setup(s => s.GetAccount("ACC-1")).Returns(account);

            var validator = new Mock<IPaymentValidator>();
            validator.Setup(v => v.Validate(It.IsAny<Account>(), It.IsAny<MakePaymentRequest>())).Returns(PaymentValidationResult.Fail(PaymentFailureReason.SCHEME_NOT_ALLOWED));

            var validatorObj = validator.Object;
            _validatorFactory.Setup(f => f.TryGetValidator(It.IsAny<PaymentScheme>(), out validatorObj)).Returns(true);

            var result = CreateSut().MakePayment(Request(amount: 250m));

            result.FailureReason.Should().Be(PaymentFailureReason.SCHEME_NOT_ALLOWED);
            account.Balance.Should().Be(1_000m);
            _store.Verify(s => s.UpdateAccount(It.IsAny<Account>()), Times.Never);
        }

        [Fact]
        public void MakePayment_ShouldDebitAccountAndPersist_WhenValidationPasses()
        {
            var account = new Account { Balance = 1_000m };
            _store.Setup(s => s.GetAccount("ACC-1")).Returns(account);

            var validator = new Mock<IPaymentValidator>();
            validator.Setup(v => v.Validate(It.IsAny<Account>(), It.IsAny<MakePaymentRequest>())).Returns(PaymentValidationResult.Success());

            var validatorObj = validator.Object;
            _validatorFactory.Setup(f => f.TryGetValidator(It.IsAny<PaymentScheme>(), out validatorObj)).Returns(true);

            var result = CreateSut().MakePayment(Request(amount: 250m));

            result.IsSuccess.Should().BeTrue();
            account.Balance.Should().Be(750m);
            _store.Verify(s => s.UpdateAccount(account), Times.Once);
        }
    }
}
