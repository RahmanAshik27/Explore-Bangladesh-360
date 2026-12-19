using ExploreBangladesh360.BLL.DTOs;

namespace ExploreBangladesh360.BLL.Interfaces;

public interface IDivisionService
{
    Task<List<DivisionDTO>> GetAllAsync();

    Task<DivisionDTO?> GetByIdAsync(int id);

    Task<DivisionDTO> CreateAsync(DivisionRequestDTO dto);

    Task<DivisionDTO?> UpdateAsync(
        int id, DivisionRequestDTO dto);

    Task<bool> DeleteAsync(int id);
}