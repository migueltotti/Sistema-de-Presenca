using LiteBus.Queries.Abstractions;
using SistemaPresenca.Application.Mappers;
using SistemaPresenca.Application.Responses.RoomBookings;
using SistemaPresenca.Domain.Filters;
using SistemaPresenca.Domain.Interfaces.Repositories;

namespace SistemaPresenca.Application.UseCases.Queries.RoomBookings;

public class GetRoomBookingsQueryHandler(
    IRoomBookingRepository repository) : IQueryHandler<GetRoomBookingsQuery, IEnumerable<GetRoomBookingResponse>>
{
    public async Task<IEnumerable<GetRoomBookingResponse>> HandleAsync(GetRoomBookingsQuery query, CancellationToken cancellationToken = default)
    {
        var filters = new RoomBookingFilters.Builder()
            .WithIds(query.Request.Ids)
            .WithProfessorIds(query.Request.ProfessorIds)
            .WithTypes(query.Request.Types)
            .WithStatus(query.Request.Status)
            .WithAutoStartAtendance(query.Request.AutoStartAtendance)
            .WithRangeDate(query.Request.InitialDate, query.Request.FinalDate)
            .Build();

        var roomBookings = await repository.GetRoomBookingsAsync(filters, cancellationToken);

        return roomBookings.Select(x => x.ToResponse());
    }
}
