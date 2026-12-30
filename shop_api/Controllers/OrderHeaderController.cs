using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public class OrderHeaderController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ApiResponse _response;
        public OrderHeaderController(
            ApplicationDbContext db
            )
        {
            _db = db;
            _response = new ApiResponse();
        }
        // GET: api/<OrderController>
        [HttpGet]
        public ActionResult<ApiResponse> GetOrders(string userId = "")
        {
            IEnumerable<OrderHeader> orderHeaderList = _db.OrderHeaders
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.MenuItem)
                .OrderByDescending(x => x.OrderHeaderId);
            if (!string.IsNullOrEmpty(userId))
            {
                orderHeaderList = orderHeaderList.Where(x => x.ApplicationUserId == userId);
                _response.Result = orderHeaderList;
            }
            else
            {
                if (User.IsInRole(SD.Role_Admin))
                {
                    _response.Result = orderHeaderList;
                }
                else
                {
                    _response.Result = new List<OrderHeader>();
                }
            };
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        // GET api/<OrderController>/5
        [HttpGet("{orderId:int}")]
        public ActionResult<ApiResponse> GetOrder(int orderId)
        {
            if (orderId == 0)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = ["請輸入訂單編號"];
                return BadRequest(_response);
            }
            OrderHeader? orderHeader = _db.OrderHeaders
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.MenuItem)
                .FirstOrDefault(x => x.OrderHeaderId == orderId);
            if (orderHeader == null)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.ErrorMessages = ["查無該筆訂單"];
                return BadRequest(_response);
            }
            _response.StatusCode = HttpStatusCode.OK;
            _response.Result = orderHeader;
            return Ok(_response);
        }

        // POST api/<OrderController>
        [HttpPost]
        public ActionResult<ApiResponse> CreateOrder([FromBody] OrderHeaderCreateDTO orderHeaderDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    OrderHeader orderHeader = new()
                    {
                        PickUpName = orderHeaderDTO.PickUpName,
                        PickUpPhoneNumber = orderHeaderDTO.PickUpPhoneNumber,
                        PickUpEmail = orderHeaderDTO.PickUpEmail,
                        OrderDate = DateTime.Now,
                        OrderTotal = orderHeaderDTO.OrderTotal,
                        Status = SD.status_Comfirmed,
                        ApplicationUserId = orderHeaderDTO.ApplicationUserId,
                        TotalItem = orderHeaderDTO.TotalItem,
                    };
                    _db.OrderHeaders.Add(orderHeader);
                    _db.SaveChanges();
                    foreach (var orderDetailDTO in orderHeaderDTO.OrderDetailsDTO)
                    {
                        OrderDetail orderDetail = new()
                        {
                            OrderHeaderId = orderHeader.OrderHeaderId,
                            MenuItemId = orderDetailDTO.MenuItemId,
                            Quantity = orderDetailDTO.Quantity,
                            ItemName = orderDetailDTO.ItemName,
                            Price = orderDetailDTO.Price
                        };
                        _db.OrderDetails.Add(orderDetail);
                    }
                    _db.SaveChanges();
                    _response.Result = orderHeader;
                    orderHeader.OrderDetails = [];
                    _response.StatusCode = HttpStatusCode.Created;
                    return CreatedAtAction(nameof(GetOrder), new { orderId = orderHeader.OrderHeaderId }, _response);
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.ErrorMessages = ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.ErrorMessage)
                        .ToList();
                    return BadRequest(_response);
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.StatusCode = HttpStatusCode.InternalServerError;
                _response.ErrorMessages.Add(ex.Message);
                return StatusCode((int)HttpStatusCode.InternalServerError, _response);
            }
        }

        // PUT api/<OrderController>/5
        [HttpPut("{orderId:int}")]
        public ActionResult<ApiResponse> UpdateOrder(int orderId, [FromBody] OrderHeaderUpdateDTO orderHeaderDTO)
        {
            try
            {
                if (orderId != orderHeaderDTO.OrderHeaderId)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = ["無效的訂單編號"];
                    return NotFound(_response);
                }
                OrderHeader? orderHeaderFromDb = _db.OrderHeaders.FirstOrDefault(x => x.OrderHeaderId == orderId);
                if (orderHeaderFromDb == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    _response.ErrorMessages = ["查無該筆訂單"];
                    return NotFound(_response);
                }
                if (!string.IsNullOrEmpty(orderHeaderDTO.PickUpName))
                {
                    orderHeaderFromDb.PickUpName = orderHeaderDTO.PickUpName;
                }
                if (!string.IsNullOrEmpty(orderHeaderDTO.PickUpPhoneNumber))
                {
                    orderHeaderFromDb.PickUpPhoneNumber = orderHeaderDTO.PickUpPhoneNumber;
                }
                if (!string.IsNullOrEmpty(orderHeaderDTO.PickUpEmail))
                {
                    orderHeaderFromDb.PickUpEmail = orderHeaderDTO.PickUpEmail;
                }
                if (!string.IsNullOrEmpty(orderHeaderDTO.Status))
                {
                    if (orderHeaderFromDb.Status.Equals(SD.status_Comfirmed) && orderHeaderDTO.Status.Equals(SD.status_ReadyForPickUp))
                    {
                        orderHeaderFromDb.Status = orderHeaderDTO.Status;
                    }
                    if (orderHeaderFromDb.Status.Equals(SD.status_ReadyForPickUp) && orderHeaderDTO.Status.Equals(SD.status_Completed))
                    {
                        orderHeaderFromDb.Status = orderHeaderDTO.Status;
                    }
                    if (orderHeaderDTO.Status.Equals(SD.status_Cancelled))
                    {
                        orderHeaderFromDb.Status = orderHeaderDTO.Status;
                    }
                }
                _db.SaveChanges();
                _response.Result = orderHeaderFromDb;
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

        // DELETE api/<OrderController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
