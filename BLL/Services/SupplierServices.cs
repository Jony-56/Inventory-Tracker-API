using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class SupplierServices
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Supplier, SupplierDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<SupplierDTO> GetAll()
        {
            var data = DataAccessFactory.SupplierData().GetAll();
            return GetMapper().Map<List<SupplierDTO>>(data);
        }

        public static SupplierDTO Get(int id)
        {
            var data = DataAccessFactory.SupplierData().Get(id);
            return GetMapper().Map<SupplierDTO>(data);
        }

        public static SupplierDTO Create(SupplierDTO dto)
        {
            var entity = GetMapper().Map<Supplier>(dto);
            var result = DataAccessFactory.SupplierData().Create(entity);
            return GetMapper().Map<SupplierDTO>(result);
        }

        public static SupplierDTO Update(SupplierDTO dto)
        {
            var entity = GetMapper().Map<Supplier>(dto);
            var result = DataAccessFactory.SupplierData().Update(entity);
            return GetMapper().Map<SupplierDTO>(result);
        }

        public static SupplierDTO Delete(int id)
        {
            var result = DataAccessFactory.SupplierData().Delete(id);
            return GetMapper().Map<SupplierDTO>(result);
        }
    }
}
