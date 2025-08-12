using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReactCrudDemo.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReactCrudDemo.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {

        private readonly IProductDataAccessLayer _objproduct;

        //ProductController(ProductDataAccessLayer objproduct)
        //{
        //    _objproduct = objproduct;
        //}

public ProductController(IProductDataAccessLayer product)
        {
            _objproduct = product; 
}

        [HttpGet]
        [Route("api/Product/Index")]
   
        public async Task<IEnumerable<TblProduct>> Index()
        {
            return await _objproduct.GetAllProducts();
        }

       
        [HttpPost]
        [Route("api/Product/Create")]
        //[Authorize]
        public async Task<IActionResult> Create(TblProductReq product)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
           .Where(ms => ms.Value.Errors.Count > 0)
           .ToDictionary(
               kvp => kvp.Key,
               kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
           );

                return BadRequest(errors); // returns as JSON
            }

            var Count = await _objproduct.GetProductDatabyName(product.Name);
            if (Count == null)
            {
                var productId = await _objproduct.AddProduct(product);
                return Ok(productId);
            }
            else {
                var errors = ModelState
       .ToDictionary(
           kvp => kvp.Key,
           kvp => "Product Already Exist"
       );

                return BadRequest(errors); // returns as JSON
            }
        }

        [HttpGet]
        [Route("api/Product/Details/{id}")]
        public async Task<TblProduct> Details(int id)
        {
            return await _objproduct.GetProductData(id);
        }

        [HttpPut]
        [Route("api/Product/Edit")]
        public async Task<IActionResult> Edit(TblProduct product)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
           .Where(ms => ms.Value.Errors.Count > 0)
           .ToDictionary(
               kvp => kvp.Key,
               kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
           );

                return BadRequest(errors); // returns as JSON
            }


            var productId = await _objproduct.UpdateProduct(product);
            return Ok(productId);
        }

        [HttpDelete]
        [Route("api/Product/Delete/{id}")]
        public async Task<int> Delete(int id)
        {
            return await _objproduct.DeleteProduct(id);
        }
    }
}
