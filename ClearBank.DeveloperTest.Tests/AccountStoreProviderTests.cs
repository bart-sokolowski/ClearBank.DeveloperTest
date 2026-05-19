using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ClearBank.DeveloperTest.Tests
{
    public class AccountStoreProviderTests
    {
        [Fact]
        public void GetStore_ShouldReturnPrimary_WhenConfiguredAsPrimary()
        {
            var primary = new AccountDataStore();
            var backup = new BackupAccountDataStore();
            var options = Mock.Of<IOptionsMonitor<PaymentOptions>>(m =>
                m.CurrentValue == new PaymentOptions { DataStoreType = DataStoreType.Primary });

            var provider = new AccountStoreProvider(options, primary, backup);

            provider.GetStore().Should().BeSameAs(primary);
        }

        [Fact]
        public void GetStore_ShouldReturnBackup_WhenConfiguredAsBackup()
        {
            var primary = new AccountDataStore();
            var backup = new BackupAccountDataStore();
            var options = Mock.Of<IOptionsMonitor<PaymentOptions>>(m =>
                m.CurrentValue == new PaymentOptions { DataStoreType = DataStoreType.Backup });

            var provider = new AccountStoreProvider(options, primary, backup);

            provider.GetStore().Should().BeSameAs(backup);
        }
    }
}
