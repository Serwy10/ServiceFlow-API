using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ManagerDTOs;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface IManagerRepository
    {
        Task<Result> createManager(MManager manager);

        Task<Result> isManagerUnique(MManager manager);

        Task<Result<ManagersListDTO>> getManagers(
            int pageNumber,
            int pageSize,
            bool? isActive);
    }
}