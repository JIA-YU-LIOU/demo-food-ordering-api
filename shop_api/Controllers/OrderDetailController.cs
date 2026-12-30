using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shop_api.Data;
using shop_api.Models;
using shop_api.Models.Dto;
using shop_api.Utility;
using System.Net;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace shop_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderDetailController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ApiResponse _response;
        public OrderDetailController(
            ApplicationDbContext db
            )
        {
            _db = db;
            _response = new ApiResponse();
        }

        // PUT api/<OrderController>/5
        [HttpPut("{orderDetailsId:int}")]
        public ActionResult<ApiResponse> UpdateOrder(int orderDetailsId, [FromBody] OrderDetailsUpdateDTO orderDetailsDTO)
        {
            try
            {
                if (orderDetailsId != orderDetailsDTO.OrderDetailId)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = ["無效的訂單編號"];
                    return NotFound(_response);
                }
                OrderDetail? orderDetailsFromDb = _db.OrderDetails.FirstOrDefault(x => x.OrderDetailId == orderDetailsId);
                if (orderDetailsFromDb == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = ["查無該筆訂單"];
                    return NotFound(_response);
                }
                orderDetailsFromDb.Rating = orderDetailsDTO.Rating;

                _db.SaveChanges();
                _response.Result = orderDetailsFromDb;
                _response.StatusCode = HttpStatusCode.NoContent;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages.Add(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);
            }
        }
    }
}
