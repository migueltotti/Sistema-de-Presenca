using SistemaPresenca.Domain.Entities;
using SistemaPresenca.Domain.Filters;

namespace SistemaPresenca.Infrastructure.Stages;

public static class RoomBookingsFilterStage
{
    public static IQueryable<RoomBooking> FilterRoomBookings(this IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        var filters = new List<Func<IQueryable<RoomBooking>, RoomBookingFilters, IQueryable<RoomBooking>>>()
        {
            MatchByIds,
            MatchByProfessorIds,
            MatchByTypes,
            MatchByStatus,
            MatchByAutoStartAttendance,
            MatchByDataRange
        };

        filters.ForEach(method =>
            pipeline = method(pipeline, filter));

        return pipeline;
    }

    private static IQueryable<RoomBooking> MatchByIds(IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        if (filter.Ids != null && filter.Ids.Any())
        {
            pipeline = pipeline.Where(x => filter.Ids.Contains(x.Id));
        }

        return pipeline;
    }

    private static IQueryable<RoomBooking> MatchByProfessorIds(IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        if (filter.ProfessorIds != null && filter.ProfessorIds.Any())
        {
            pipeline = pipeline.Where(x => filter.ProfessorIds.Contains(x.ProfessorId));
        }

        return pipeline;
    }

    private static IQueryable<RoomBooking> MatchByTypes(IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        if (filter.Types != null && filter.Types.Any())
        {
            pipeline = pipeline.Where(x => filter.Types.Contains(x.Type));
        }

        return pipeline;
    }

    private static IQueryable<RoomBooking> MatchByStatus(IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        if (filter.Status != null && filter.Status.Any())
        {
            pipeline = pipeline.Where(x => filter.Status.Contains(x.Status));
        }

        return pipeline;
    }

    private static IQueryable<RoomBooking> MatchByAutoStartAttendance(IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        if (filter.AutoStartAttendance != null)
        {
            pipeline = pipeline.Where(x => x.AutoStartAttendance == filter.AutoStartAttendance);
        }

        return pipeline;
    }

    private static IQueryable<RoomBooking> MatchByDataRange(IQueryable<RoomBooking> pipeline, RoomBookingFilters filter)
    {
        if (filter.InitialDate != null)
        {
            var startDateLocal = new DateTime(filter.InitialDate.Value.Year, filter.InitialDate.Value.Month, filter.InitialDate.Value.Day, 0, 0, 0, DateTimeKind.Local);
            DateTime utcDateIni = TimeZoneInfo.ConvertTimeToUtc(startDateLocal);

            pipeline = pipeline.Where(x => x.StartsAt >= utcDateIni);
        }

        if (filter.FinalDate != null)
        {
            var endDateLocal = new DateTime(filter.FinalDate.Value.Year, filter.FinalDate.Value.Month, filter.FinalDate.Value.Day, 23, 59, 59, DateTimeKind.Local);
            DateTime utcDateEnd = TimeZoneInfo.ConvertTimeToUtc(endDateLocal);

            pipeline = pipeline.Where(x => x.StartsAt <= utcDateEnd);
        }

        return pipeline;
    }
}
