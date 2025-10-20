using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Stock;
using api.Helpers;
using api.Models;

namespace api.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllStocksAsync(QueryObject query);
        Task<Stock?> GetByIdStocksAsync(int id);
        Task<Stock?> GetBySymbolStocksAsync(string symbol);
        Task<Stock?> CreateStocksAsync(Stock stock);
        Task<Stock?> UpdateStocksAsync(int id, UpdateStockRequestDto stock);
        Task<Stock?> DeleteStocksAsync(int id);
        Task<bool> StockExist(int id);
    }
}