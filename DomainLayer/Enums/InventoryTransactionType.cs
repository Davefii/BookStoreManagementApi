using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Enums
{
    public static class InventoryTransactionType
    {
        //([TransactionType]='Adjustment'
        //OR [TransactionType]='Lost'
        //OR [TransactionType]='Damaged'
        //OR [TransactionType]='Return'
        //OR [TransactionType]='Sale'
        //OR [TransactionType]='StockReceived' OR [TransactionType]='InitialStock')
        public enum TransactionType
        {
            Adjustment = 0,
            Lost = 1,
            Damaged = 2,
            Return = 3,
            StockReceived = 4,
            InitialStock = 5,
            Sale = 6
        }
    }
}
