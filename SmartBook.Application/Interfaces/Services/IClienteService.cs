using SmartBook.Application.DTOs.Clientes;

namespace SmartBook.Application.Interfaces.Services
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteResponseDTO>> GetAllAsync();
        Task<ClienteResponseDTO> CreateAsync(ClienteCreateDTO dto);
        Task<ClienteResponseDTO> UpdateAsync(string identificacion, ClienteUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<ClienteResponseDTO> GetByIdentificacionAsync(string identificacion);
    }
}
