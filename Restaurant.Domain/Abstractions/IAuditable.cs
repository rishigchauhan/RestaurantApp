using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Domain.Abstractions
{
    public interface IAuditable
    {
        DateTime CreatedAtUtc { get; set; }
    }
}
