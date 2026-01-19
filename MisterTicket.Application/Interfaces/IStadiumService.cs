using MisterTicket.Application.DTOs.Stadium;

namespace MisterTicket.Application.Interfaces;

public interface IStadiumService
{
    Task<IEnumerable<StadiumDto>> GetAllStadiumsAsync();
    Task<StadiumDto?> GetStadiumByIdAsync(int id);
    Task<StadiumDto> CreateStadiumAsync(CreateStadiumDto createStadiumDto);
    Task<StadiumDto?> UpdateStadiumAsync(int id, CreateStadiumDto updateStadiumDto);
    Task<bool> DeleteStadiumAsync(int id);
}
