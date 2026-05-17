using ComputerApi.DTOs;

namespace ComputerApi.Services;

public interface IPcService
{
    Task<List<PcGetDto>> GetAllAsync();
    Task<List<PcComponentsDto>?> GetComponentsAsync(int id);
    Task<PcGetDto> CreateAsync(PcCreateDto dto);
    Task<bool> UpdateAsync(int id, PcCreateDto dto);
    Task<bool> DeleteAsync(int id);
}
