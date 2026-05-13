using System.Reflection.Emit;
using Cwiczenia10.DAL;
using Cwiczenia10.DTOs;
using Cwiczenia10.Entities;
using Cwiczenia10.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace Cwiczenia10.Services;

public class DbService : IDbService {
    private readonly AppDbContext _context;
    public DbService(AppDbContext context)
{
    _context = context;
}

    public async Task<GetPCDto> CreatePcAsync(CreatePcDto dto)
    {
        var pc = new PC
        {
            Name = dto.name, 
            Weight = dto.weight,
            Warranty = dto.warranty,
            CreatedAt = dto.createdAt,
            Stock = dto.stock
        };
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        return new GetPCDto
            {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
            };
    }

    public async Task DeletePcAsync(int Id)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(p => p.Id == Id);
        if(pc == null)
        {
            throw new NotFoundException("nie znaleziono komputera");
        }
        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
    }

    public async Task<List<GetPCDto>> GetAllPCsAsync()
    {
        var result = await _context.PCs.AsNoTracking().Select(pc => new GetPCDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        }).ToListAsync();
        return result;
    }

    public async Task<GetPcComponentsDto> GetPcByIdAsync(int Id)
    {
    var result = await _context.PCs
        .AsNoTracking()
        .Where(pc => pc.Id == Id)
        .Select(pc => new GetPcComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,

            Components = pc.PCComponents
                .Select(x => new GetAmountComponentDto
                {
                    Amount = x.Amount,

                    Component = new GetComponentDto
                    {
                        Code = x.ComponentCode,
                        Name = x.Component.Name,
                        Description = x.Component.Description,

                        Manufacturer = new GetManufacturerDto
                        {
                            Id = x.Component.Manufacturer.Id,
                            Abbreviation = x.Component.Manufacturer.Abbreviation,
                            FullName = x.Component.Manufacturer.FullName,
                            FoundationDate = x.Component.Manufacturer.FoundationDate
                        },

                        Type = new GetTypeDto
                        {
                            Id = x.Component.ComponentType.Id,
                            Abbreviation = x.Component.ComponentType.Abbreviation,
                            Name = x.Component.ComponentType.Name
                        }
                    }
                })
                .ToList()
        })
        .FirstOrDefaultAsync();
        if(result == null)
        {
            throw new NotFoundException($"Pc o id {Id} nie istnieje");
        }
    return result;
}

    public async Task UpdatePcAsync(int Id, UpdatePcDto dto)
    {
        var pc = await _context.PCs.Where(p => p.Id == Id).FirstOrDefaultAsync();
        if(pc == null)
        {
            throw new NotFoundException("komputer nie istnieje");
        }
        pc.Name = dto.name;
        pc.CreatedAt = dto.createdAt;
        pc.Stock = dto.stock;
        pc.Warranty = dto.warranty;
        pc.Weight = dto.weight;
        await _context.SaveChangesAsync();
    }
}