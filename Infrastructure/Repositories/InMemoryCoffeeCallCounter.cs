using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Repositories
{
    public class InMemoryCoffeeCallCounter : ICallCoffeeCounter
    {
        private int _count;
        public int IncrementAndGet() => Interlocked.Increment(ref _count);
    }
}
