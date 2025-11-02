using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class CategoryServices
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Category, CategoryDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<CategoryDTO> GetAll()
        {
            var data = DataAccessFactory.CategoryData().GetAll();
            return GetMapper().Map<List<CategoryDTO>>(data);
        }

        public static CategoryDTO Get(int id)
        {
            var data = DataAccessFactory.CategoryData().Get(id);
            return GetMapper().Map<CategoryDTO>(data);
        }

        public static CategoryDTO Create(CategoryDTO dto)
        {
            var entity = GetMapper().Map<Category>(dto);
            var result = DataAccessFactory.CategoryData().Create(entity);
            return GetMapper().Map<CategoryDTO>(result);
        }

        public static CategoryDTO Update(CategoryDTO dto)
        {
            var entity = GetMapper().Map<Category>(dto);
            var result = DataAccessFactory.CategoryData().Update(entity);
            return GetMapper().Map<CategoryDTO>(result);
        }

        public static CategoryDTO Delete(int id)
        {
            var result = DataAccessFactory.CategoryData().Delete(id);
            return GetMapper().Map<CategoryDTO>(result);
        }
    }
}
