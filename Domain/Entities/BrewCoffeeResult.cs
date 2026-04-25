using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public enum BrewCoffeeStatus
    {
        Ready,
        OutOfCoffee,
        TeaPot
    }
    public record BrewCoffeeResult
    {
        public BrewCoffeeStatus Status { get; set; }
        public DateTimeOffset? PreparedAt { get; set; }
        public static BrewCoffeeResult Ready(DateTimeOffset preparedAt) =>
            new() { Status = BrewCoffeeStatus.Ready, PreparedAt = preparedAt };
        public static BrewCoffeeResult OutOfCoffee() =>
            new() { Status = BrewCoffeeStatus.OutOfCoffee };
        public static BrewCoffeeResult TeaPot() =>
            new() { Status = BrewCoffeeStatus.TeaPot };


    }
}
