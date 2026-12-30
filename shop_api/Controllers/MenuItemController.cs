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
    [Authorize(Roles = SD.Role_Admin)]
    public class MenuItemController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ApiResponse _response;
        private readonly IWebHostEnvironment _env;

        public MenuItemController(
            ApplicationDbContext applicationDbContext,
            IWebHostEnvironment env
            )
        {
            _db = applicationDbContext;
            _response = new ApiResponse();
            _env = env;
        }
        // GET: api/<MenuItemController>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetMenuItems()
        {
            List<MenuItem> menuItems = _db.MenuItems.ToList();
            List<OrderDetail> orderDetailsWithRatings = _db.OrderDetails
                .Include(x => x.MenuItem)
                .Where(x => x.Rating != null).ToList();
            foreach (var menuItem in menuItems)
            {
                var ratings = orderDetailsWithRatings
                    .Where(x => x.MenuItemId == menuItem.Id)
                    .Select(x => x.Rating!.Value);
                double avgRating = ratings.Any() ? ratings.Average() : 0;
                menuItem.Rating = avgRating;
            }
            _response.Result = menuItems;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        // GET api/<MenuItemController>/5
        [HttpGet("{id:int}", Name = "GetMenuItem")]
        [AllowAnonymous]
        public IActionResult GetMenuItems(int id)
        {
            if (id == 0)
            {
                _response.StatusCode = HttpStatusCode.BadRequest;
                _response.IsSuccess = false;
                return BadRequest(_response);
            }
            MenuItem? menuItem = _db.MenuItems.FirstOrDefault(x => x.Id == id);
            if (menuItem == null)
            {
                _response.StatusCode = HttpStatusCode.NotFound;
                _response.IsSuccess = false;
                _response.ErrorMessages = ["查無此商品"];

                return NotFound(_response);
            }
            List<OrderDetail> orderDetailsWithRatings = _db.OrderDetails
                .Include(x => x.MenuItem)
                .Where(x => x.Rating != null && x.MenuItemId == id).ToList();
            var ratings = orderDetailsWithRatings
                .Select(x => x.Rating!.Value);
            double avgRating = ratings.Any() ? ratings.Average() : 0;
            menuItem.Rating = avgRating;
            _response.Result = menuItem;
            _response.StatusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        // POST api/<MenuItemController>
        [HttpPost]
        public async Task<ActionResult<ApiResponse>> CreateMenuItem([FromForm] MenuItemCreateDTO menuItemCreateDTO)
        {
            try
            {
                if (menuItemCreateDTO.File == null || menuItemCreateDTO.File.Length == 0)
                {
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    _response.IsSuccess = false;
                    _response.ErrorMessages = ["請上傳檔案"];
                    return BadRequest(_response);
                }
                var imagesPath = Path.Combine(_env.WebRootPath, "Images");
                if (!Directory.Exists(imagesPath))
                {
                    Directory.CreateDirectory(imagesPath);
                }
                var filePath = Path.Combine(imagesPath, menuItemCreateDTO.File.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await menuItemCreateDTO.File.CopyToAsync(stream);
                }
                MenuItem menuItem = new MenuItem
                {
                    Name = menuItemCreateDTO.Name,
                    Description = menuItemCreateDTO.Description,
                    Category = menuItemCreateDTO.Category,
                    SpecialTag = menuItemCreateDTO.SpecialTag,
                    Price = menuItemCreateDTO.Price,
                    Image = $"Images/{menuItemCreateDTO.File.FileName}"
                };
                _db.MenuItems.Add(menuItem);
                await _db.SaveChangesAsync();
                _response.Result = menuItemCreateDTO;
                _response.StatusCode = HttpStatusCode.OK;
                return CreatedAtRoute("GetMenuItem", new { id = menuItem.Id }, _response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = [ex.ToString()];
            }
            return BadRequest(_response);
        }

        // PUT api/<MenuItemController>/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse>> UpdateMenuItem(int id, [FromForm] MenuItemUpdateDTO menuItemUpdateDTO)
        {
            try
            {
                if (menuItemUpdateDTO == null || menuItemUpdateDTO.Id != id)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                MenuItem? menuItemFromDb = await _db.MenuItems.FirstOrDefaultAsync(x => x.Id == id);
                if (menuItemFromDb == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                menuItemFromDb.Name = menuItemUpdateDTO.Name;
                menuItemFromDb.Description = menuItemUpdateDTO.Description;
                menuItemFromDb.Category = menuItemUpdateDTO.Category;
                menuItemFromDb.SpecialTag = menuItemUpdateDTO.SpecialTag;
                menuItemFromDb.Price = menuItemUpdateDTO.Price;
                if (menuItemUpdateDTO.File != null && menuItemUpdateDTO.File.Length > 0)
                {
                    var imagesPath = Path.Combine(_env.WebRootPath, "Images");
                    if (!Directory.Exists(imagesPath))
                    {
                        Directory.CreateDirectory(imagesPath);
                    }
                    var filePath = Path.Combine(imagesPath, menuItemUpdateDTO.File.FileName);
                    var filePath_OldFile = Path.Combine(_env.WebRootPath, menuItemFromDb.Image);
                    if (System.IO.File.Exists(filePath_OldFile))
                    {
                        System.IO.File.Delete(filePath_OldFile);
                    }
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await menuItemUpdateDTO.File.CopyToAsync(stream);
                    }
                    menuItemFromDb.Image = $"Images/{menuItemUpdateDTO.File.FileName}";
                }
                _db.MenuItems.Update(menuItemFromDb);
                await _db.SaveChangesAsync();
                _response.StatusCode = HttpStatusCode.NoContent;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = [ex.ToString()];
            }
            return BadRequest(_response);
        }

        // DELETE api/<MenuItemController>/5
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse>> DeleteMenuItem(int id)
        {
            try
            {
                if (id == 0)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
                MenuItem? menuItemFromDb = await _db.MenuItems.FirstOrDefaultAsync(x => x.Id == id);
                if (menuItemFromDb == null)
                {
                    _response.IsSuccess = false;
                    _response.StatusCode = HttpStatusCode.NotFound;
                    return NotFound(_response);
                }
                var filePath_OldFile = Path.Combine(_env.WebRootPath, menuItemFromDb.Image);
                if (System.IO.File.Exists(filePath_OldFile))
                {
                    System.IO.File.Delete(filePath_OldFile);
                }
                _db.MenuItems.Remove(menuItemFromDb);
                await _db.SaveChangesAsync();
                _response.StatusCode = HttpStatusCode.NoContent;
                return Ok(_response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = [ex.ToString()];
                return BadRequest(_response);
            }
        }
    }
}
