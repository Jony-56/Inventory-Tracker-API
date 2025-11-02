using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class ProductServices
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Product, ProductDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        // ---------- CRUD ----------
        public static List<ProductDTO> GetAll()
        {
            var data = DataAccessFactory.ProductData().GetAll();
            return GetMapper().Map<List<ProductDTO>>(data);
        }

        public static ProductDTO Get(int id)
        {
            var data = DataAccessFactory.ProductData().Get(id);
            return GetMapper().Map<ProductDTO>(data);
        }

        public static ProductDTO Create(ProductDTO dto)
        {
            var entity = GetMapper().Map<Product>(dto);
            var result = DataAccessFactory.ProductData().Create(entity);
            return GetMapper().Map<ProductDTO>(result);
        }

        public static ProductDTO Update(ProductDTO dto)
        {
            var entity = GetMapper().Map<Product>(dto);
            var result = DataAccessFactory.ProductData().Update(entity);
            return GetMapper().Map<ProductDTO>(result);
        }

        public static ProductDTO Delete(int id)
        {
            var result = DataAccessFactory.ProductData().Delete(id);
            return GetMapper().Map<ProductDTO>(result);
        }

        // ---------- Business Features ----------

        public static List<ProductDTO> GetLowStock(int threshold)
        {
            var data = DataAccessFactory.ProductData().GetAll();
            var low = new List<Product>();
            foreach (var p in data)
            {
                if (p.Quantity <= threshold)
                {
                    low.Add(p);
                }
            }
            return GetMapper().Map<List<ProductDTO>>(low);
        }

        public static decimal GetTotalInventoryValue()
        {
            var data = DataAccessFactory.ProductData().GetAll();
            decimal total = 0;
            foreach (var p in data)
            {
                total += p.Price * p.Quantity;
            }
            return total;
        }

        public static List<ProductDTO> SearchByName(string keyword)
        {
            var data = DataAccessFactory.ProductReadOnly().GetByNameContains(keyword);
            return GetMapper().Map<List<ProductDTO>>(data);
        }
    }
}
