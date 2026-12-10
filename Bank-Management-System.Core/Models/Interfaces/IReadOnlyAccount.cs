using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Management_System.Core.Models.Interfaces
{
    internal interface IReadOnlyAccount
    {
        public string Id { get; }
        public string Pin { get; }
        public string OwnerId { get; }
        public decimal Balance { get; }
        public bool IsFrozen { get; }
    }
}
