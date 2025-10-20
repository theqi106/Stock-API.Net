using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Stock;
using api.Helpers;
using api.Interfaces;
using api.Mappers;
using api.Models;
using api.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IStockRepository _stockRepository;
        public StockController(ApplicationDBContext context, IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
            _context = context;
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllStocks([FromQuery] QueryObject query)
        {
             if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stocks = await _stockRepository.GetAllStocksAsync(query);
            var stockDto = stocks.Select(s => s.ToDto()).ToList();
            return Ok(stockDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetStockById([FromRoute] int id)
        {
             if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stock = await _stockRepository.GetByIdStocksAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock.ToDto());
        }
        [HttpPost]
        public async Task<IActionResult> CreateStock([FromBody] CreateStockRequest stock)
        {
             if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stockModel = stock.FromCreateDtoToStock();
            await _stockRepository.CreateStocksAsync(stockModel);  
            return CreatedAtAction(nameof(GetStockById), new { id = stockModel.Id }, stockModel.ToDto());
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStock([FromRoute] int id, [FromBody] UpdateStockRequestDto stockDto)
        {
             if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingStock = await _stockRepository.UpdateStocksAsync(id, stockDto);
            if (existingStock == null)
            {
                return NotFound();
            }
            
            return Ok(existingStock.ToDto());
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStock([FromRoute] int id)
        {
             if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
              var existingStock = await _stockRepository.DeleteStocksAsync(id);
           if (existingStock == null)
            {
                return NotFound();
            }
           return NoContent();
        }
    }
}