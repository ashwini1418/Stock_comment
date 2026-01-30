using api.Dtos.Stock;
using api.Models;
using System.Threading.Tasks;

namespace api.Mappers
{
    public static class StockMappers
    {
        public static StockDto ToStockDto(this Stock stockModel)
        {
            return new StockDto
            {
                Id = stockModel.Id,
                symbol = stockModel.symbol,
                CompanyName = stockModel.CompanyName,
                Purchase = stockModel.Purchase,
                LastDiv = stockModel.LastDiv,
                Indrustry = stockModel.Indrustry,
                MarketCap = stockModel.MarketCap
            };
        }
        public static Stock ToStockFromCreateDTO(this CreateStockRequestDto stockDto)
        {
            return new Stock
            {
                symbol = stockDto.Symbol,
                CompanyName = stockDto.CompanyName,
                Purchase = stockDto.Purchase,
                LastDiv = stockDto.LastDiv,
                Indrustry = stockDto.Industry,
                MarketCap = stockDto.MarketCap
            };
        }
    }
}