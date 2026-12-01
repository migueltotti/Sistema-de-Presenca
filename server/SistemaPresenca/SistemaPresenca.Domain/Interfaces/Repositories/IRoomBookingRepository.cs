using SistemaPresenca.Domain.Entities;
using SistemaPresenca.Domain.Filters;

namespace SistemaPresenca.Domain.Interfaces.Repositories;

public interface IRoomBookingRepository : IBaseRepository<RoomBooking>
{
    Task<IEnumerable<RoomBooking>> GetRoomBookingsAsync(RoomBookingFilters filters, CancellationToken cancellationToken = default);

    Task<IEnumerable<RoomBooking>> GetUpcomingByRoomIdAsync(
        Guid roomId,
        DateTime referenceTime,
        CancellationToken cancellationToken = default);
}