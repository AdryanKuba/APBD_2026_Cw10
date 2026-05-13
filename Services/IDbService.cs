using Cwiczenia10.DTOs;

namespace Cwiczenia10.Services;
public interface IDbService
{
    Task<List<GetPCDto>> GetAllPCsAsync();
    Task<GetPcComponentsDto> GetPcByIdAsync(int Id);
    Task<GetPCDto> CreatePcAsync(CreatePcDto dto);
    Task UpdatePcAsync(int Id, UpdatePcDto dto);
    Task DeletePcAsync(int Id);
}