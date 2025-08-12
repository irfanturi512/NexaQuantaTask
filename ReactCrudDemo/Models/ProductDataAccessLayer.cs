using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;

namespace ReactCrudDemo.Models
{

    public interface IProductDataAccessLayer
    {

        Task<IEnumerable<TblProduct>> GetAllProducts();

        //To Add new product record   
         Task<int> AddProduct(TblProductReq product);

        //To Update the records of a particluar product  
        Task<int> UpdateProduct(TblProduct product);

        //Get the details of a particular product  
        Task<TblProduct> GetProductData(int id);

        //To Delete the record of a particular product  
        Task<int> DeleteProduct(int id);
        Task<TblProduct> GetProductDatabyName(string Name);




    }

    public class ProductDataAccessLayer : IProductDataAccessLayer
    {
        private readonly myTestDBContext _context;
        private readonly IConfiguration _config;
        public ProductDataAccessLayer(myTestDBContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        private SqlConnection Connection => new SqlConnection(_config.GetConnectionString("ReacttestConnetionString"));


        public async Task<IEnumerable<TblProduct>> GetAllProducts()
        {
            try
            {
                //return _context.TblProduct.ToList();
                var conn = Connection;
                return await conn.QueryAsync<TblProduct>("sp_GetAllProducts", commandType: CommandType.StoredProcedure);

            }
            catch(Exception ex)
            {
                throw;
            }
        }

        //To Add new product record   
        public async Task<int> AddProduct(TblProductReq product)
        {
            try
            {
                //_context.TblProduct.Add(product);
                //_context.SaveChanges();
                 var conn = Connection;
               return await conn.ExecuteAsync("sp_InsertProduct", product, commandType: CommandType.StoredProcedure);
               
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        //To Update the records of a particluar product  
        public async Task<int>  UpdateProduct(TblProduct product)
        {
            try
            {
                //_context.Entry(product).State = EntityState.Modified;
                //_context.SaveChanges();

                 var conn = Connection;
               return await conn.ExecuteAsync("sp_UpdateProduct", product, commandType: CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        //Get the details of a particular product  
        public async Task<TblProduct> GetProductData(int id)
        {
            try
            {
                //TblProduct product = _context.TblProduct.Find(id);
                //return product;

                 var conn = Connection;
                return await conn.QueryFirstOrDefaultAsync<TblProduct>("sp_GetProductByID", new { ProductId = id }, commandType: CommandType.StoredProcedure);
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        //Get the details of a particular product  
        public async Task<TblProduct> GetProductDatabyName(string Name)
        {
            try
            {
                //TblProduct product = _context.TblProduct.Find(id);
                //return product;

                var conn = Connection;
                return await conn.QueryFirstOrDefaultAsync<TblProduct>("sp_GetProductByName", new { Name = Name }, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //To Delete the record of a particular product  
        public async Task<int> DeleteProduct(int id)
        {
            try
            {
                //TblProduct emp = _context.TblProduct.Find(id);
                //_context.TblProduct.Remove(emp);
                //_context.SaveChanges();
                //return 1;

                 var conn = Connection;
               return await conn.ExecuteAsync("sp_DeleteProduct", new { ProductId = id }, commandType: CommandType.StoredProcedure);
            }
            catch
            {
                throw;
            }
        }

        

    }
}
