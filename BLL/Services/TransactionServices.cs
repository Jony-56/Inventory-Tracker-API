using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;

namespace BLL.Services
{
    public class TransactionServices
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<StockTransaction, StockTransactionDTO>()
                    .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                    .ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<StockTransactionDTO> GetAll()
        {
            var data = DataAccessFactory.TransactionData().GetAll();
            return GetMapper().Map<List<StockTransactionDTO>>(data);
        }

        public static List<StockTransactionDTO> GetByProduct(int productId)
        {
            var data = DataAccessFactory.TransactionReadOnly().GetByProductId(productId);
            return GetMapper().Map<List<StockTransactionDTO>>(data);
        }

        public static List<StockTransactionDTO> GetByDateRange(DateTime from, DateTime to)
        {
            var data = DataAccessFactory.TransactionReadOnly().GetBetweenDates(from, to);
            return GetMapper().Map<List<StockTransactionDTO>>(data);
        }

        public static StockTransactionDTO Create(StockTransactionDTO dto)
        {
            var entity = GetMapper().Map<StockTransaction>(dto);
            var product = DataAccessFactory.ProductData().Get(entity.ProductId);

            if (product == null) return null;

            // Auto update stock
            if (entity.Type == "Purchase")
            {
                product.Quantity += entity.Quantity;
            }
            else if (entity.Type == "Sale")
            {
                if (product.Quantity < entity.Quantity) return null;
                product.Quantity -= entity.Quantity;
            }

            DataAccessFactory.ProductData().Update(product);
            var result = DataAccessFactory.TransactionData().Create(entity);
            return GetMapper().Map<StockTransactionDTO>(result);
        }
    }
}
