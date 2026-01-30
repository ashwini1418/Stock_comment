using System;
using System.Collections.Generic;
using System.Linq;
using EPcore.Data;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api.Mappers;
using api.Dtos.Stock;


namespace api.Controllers
{
	[ApiController]
	[Route("api/stock")]
	public class StockController : ControllerBase
	{
		private readonly DBconfiguration _context;
		public StockController(DBconfiguration context)
		{
			_context = context;
			// Placeholder for stock data
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var stocks =await _context.Stocks.ToListAsync();
			var stockDto = stocks.Select(s => s.ToStockDto());
                
			
			return Ok(stockDto);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById([FromRoute] int id)
		{
			var stock =await _context.Stocks.FindAsync(id);
			if (stock == null)
			{
				return NotFound();
			}
			return Ok(stock.ToStockDto()); 
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateStockRequestDto stockDto)
		{
			var stockModel = stockDto.ToStockFromCreateDTO();
			await _context.Stocks.AddAsync(stockModel);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetById), new { id = stockModel.Id }, stockModel.ToStockDto());
        }

		[HttpPut]
		[Route("{id}")]  // this is used to check wether the record exist or not
		public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStockRequestDto updateDto)
		{
			var stockModel = await _context.Stocks.FirstOrDefaultAsync(x=>x.Id==id);
			if (stockModel == null)
			{
				return NotFound();
            }

			stockModel.symbol = updateDto.symbol;
			stockModel.CompanyName = updateDto.CompanyName;
			stockModel.Purchase = updateDto.Purchase;
			stockModel.LastDiv = updateDto.LastDiv;
			stockModel.Indrustry = updateDto.Indrustry;
			stockModel.MarketCap = updateDto.MarketCap;

			_context.SaveChanges();

			return Ok(stockModel.ToStockDto());
        }

		//[HttpDelete("{id}")]
		[HttpDelete]
		[Route("{id}")]
		public async Task<IActionResult> Delete([FromRoute] int id)
		{
			var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);
			if (stockModel == null)
			{
				return NotFound();
            }
			_context.Stocks.Remove(stockModel);    // this is syncronous method- just marks for deletion. dontknow why but remove is syncronous function.
			await _context.SaveChangesAsync();
			return NoContent();
        }
    }
}