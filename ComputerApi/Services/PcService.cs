using ComputerApi.Data;
using ComputerApi.DTOs;
using ComputerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcGetDto>> GetAllAsync()
    {
        return await _context.Pcs
            .Select(p => new PcGetDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
    }

    public async Task<List<PcComponentsDto>?> GetComponentsAsync(int id)
    {
        var pc = await _context.Pcs.FindAsync(id);
        if (pc == null) return null;

        return await _context.PcComponents
            .Where(p => p.PcId == id)
            .Select(p => new PcComponentsDto
            {
                ComponentCode = p.ComponentCode,
                ComponentName = p.Component.Name,
                Amount = p.Amount
            })
            .ToListAsync();
    }

    public async Task<PcGetDto> CreateAsync(PcCreateDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcGetDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> UpdateAsync(int id, PcCreateDto dto)
    {
        var pc = await _context.Pcs.FindAsync(id);
        if (pc == null) return false;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs.FindAsync(id);
        if (pc == null) return false;

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}
