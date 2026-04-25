using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    public class CoffeeMachineService : ICoffeeMachineService
    {
        private readonly ICallCoffeeCounter _counter;
        private readonly TimeProvider timeProvider;

        public CoffeeMachineService(ICallCoffeeCounter counter, TimeProvider timeProvider)
        {
            _counter = counter;
            this.timeProvider = timeProvider;
        }

        public BrewCoffeeResult BrewCoffee()
        {
            var now = timeProvider.GetLocalNow();
            if (now.Month == 4 && now.Day == 1)
                return BrewCoffeeResult.TeaPot();

            var count = _counter.IncrementAndGet();

            if(count % 5 == 0)
                return BrewCoffeeResult.OutOfCoffee();

            return BrewCoffeeResult.Ready(now);
        }
    }
}
