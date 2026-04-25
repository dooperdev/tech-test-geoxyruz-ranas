using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;

namespace UT.Helpers
{
    public class FakeCoffeeCallCounter : ICallCoffeeCounter
    {
        private int _count;

        public FakeCoffeeCallCounter(int startAt= 0)
        {
            _count = startAt;
        }

        public int IncrementAndGet() => ++_count;
    }
}
