using System;
using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface ITransactionReadOnly
    {
        List<StockTransaction> GetByProductId(int productId);
        List<StockTransaction> GetBetweenDates(DateTime from, DateTime to);
    }
}
