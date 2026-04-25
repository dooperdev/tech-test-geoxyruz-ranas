using Application.Services;
using Domain.Entities;
using UT.Helpers;
using Xunit;

namespace UT.Unit
{
    public class CoffeeMachineServiceTest
    {
        private static readonly DateTimeOffset NormalDay = new(2024, 6, 15, 10, 30, 0, TimeSpan.Zero);
        private static readonly DateTimeOffset AprilFirst = new(2024, 4, 1, 10, 30, 0, TimeSpan.Zero);

        [Fact]
        public void BrewCoffee_FirstCall_ReturnsReady()
        {
            var service = BuildService(NormalDay, startCount: 0);

            var result = service.BrewCoffee();

            Assert.Equal(BrewCoffeeStatus.Ready, result.Status);
            Assert.NotNull(result.PreparedAt);
        }

        [Fact]
        public void BrewCoffee_Ready_PreparedAtMatchesCurrentTime()
        {
            var service = BuildService(NormalDay, startCount: 0);

            var result = service.BrewCoffee();

            Assert.Equal(NormalDay, result.PreparedAt);
        }

        [Theory]
        [InlineData(0)]   // 1st call → count becomes 1
        [InlineData(1)]   // 2nd call → count becomes 2
        [InlineData(2)]   // 3rd call → count becomes 3
        [InlineData(3)]   // 4th call → count becomes 4
        [InlineData(5)]   // 6th call → count becomes 6
        [InlineData(10)]  // 11th call → count becomes 11
        public void BrewCoffee_NonFifthCall_ReturnsReady(int startCount)
        {
            var service = BuildService(NormalDay, startCount);

            var result = service.BrewCoffee();

            Assert.Equal(BrewCoffeeStatus.Ready, result.Status);
        }

        [Theory]
        [InlineData(4)]   // 5th call → count becomes 5
        [InlineData(9)]   // 10th call → count becomes 10
        [InlineData(14)]  // 15th call → count becomes 15
        public void BrewCoffee_FifthCall_ReturnsOutOfCoffee(int startCount)
        {
            var service = BuildService(NormalDay, startCount);

            var result = service.BrewCoffee();

            Assert.Equal(BrewCoffeeStatus.OutOfCoffee, result.Status);
        }

        [Fact]
        public void BrewCoffee_FifthCall_HasNoPreparedAt()
        {
            var service = BuildService(NormalDay, startCount: 4);

            var result = service.BrewCoffee();

            Assert.Null(result.PreparedAt);
        }

        [Fact]
        public void BrewCoffee_SixthCallAfterFifth_ReturnsReady()
        {
            var counter = new FakeCoffeeCallCounter(startAt: 4);
            var timeProvider = new FakeTimeProvider(NormalDay);
            var service = new CoffeeMachineService(counter, timeProvider);

            var fifth = service.BrewCoffee();   // count = 5 → OutOfCoffee
            var sixth = service.BrewCoffee();   // count = 6 → Ready

            Assert.Equal(BrewCoffeeStatus.OutOfCoffee, fifth.Status);
            Assert.Equal(BrewCoffeeStatus.Ready, sixth.Status);
        }

        [Fact]
        public void BrewCoffee_OnAprilFirst_ReturnsTeaPot()
        {
            var service = BuildService(AprilFirst, startCount: 0);

            var result = service.BrewCoffee();

            Assert.Equal(BrewCoffeeStatus.TeaPot, result.Status);
        }

        [Fact]
        public void BrewCoffee_OnAprilFirst_HasNoPreparedAt()
        {
            var service = BuildService(AprilFirst, startCount: 0);

            var result = service.BrewCoffee();

            Assert.Null(result.PreparedAt);
        }

        [Fact]
        public void BrewCoffee_OnAprilFirst_DoesNotIncrementCounter()
        {
            var counter = new FakeCoffeeCallCounter(startAt: 4);
            var timeProvider = new FakeTimeProvider(AprilFirst);
            var service = new CoffeeMachineService(counter, timeProvider);

            service.BrewCoffee();

            timeProvider.SetNow(NormalDay);
            var result = service.BrewCoffee(); 

            Assert.Equal(BrewCoffeeStatus.OutOfCoffee, result.Status);
        }

        [Fact]
        public void BrewCoffee_OnAprilFirst_EvenOnFifthCallCountPosition_ReturnsTeaPot()
        {
            var service = BuildService(AprilFirst, startCount: 4);

            var result = service.BrewCoffee();

            Assert.Equal(BrewCoffeeStatus.TeaPot, result.Status);
        }

        [Theory]
        [InlineData(2024, 3, 31)] 
        [InlineData(2024, 4, 2)]  
        [InlineData(2024, 1, 1)]  
        public void BrewCoffee_NotAprilFirst_ReturnsReady(int year, int month, int day)
        {
            var date = new DateTimeOffset(year, month, day, 9, 0, 0, TimeSpan.Zero);
            var service = BuildService(date, startCount: 0);

            var result = service.BrewCoffee();

            Assert.Equal(BrewCoffeeStatus.Ready, result.Status);
        }

        private static CoffeeMachineService BuildService(DateTimeOffset now, int startCount) =>
            new(new FakeCoffeeCallCounter(startAt: startCount), new FakeTimeProvider(now));
    }
}