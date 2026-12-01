using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Domain.Filters;

public class RoomBookingFilters
{
    public IEnumerable<Guid>? Ids { get; set; }
    public IEnumerable<Guid>? ProfessorIds { get; set; }
    public IEnumerable<RoomBookingType>? Types { get; set; }
    public IEnumerable<RoomBookingStatus>? Status { get; set; }
    public bool? AutoStartAttendance { get; set; }
    public DateTime? InitialDate { get; set; }
    public DateTime? FinalDate { get; set; }

    public class Builder
    {
        private readonly RoomBookingFilters _filters = new();

        public Builder WithIds(IEnumerable<Guid>? ids)
        {
            _filters.Ids = ids;
            return this;
        }

        public Builder WithProfessorIds(IEnumerable<Guid>? professorIds)
        {
            _filters.ProfessorIds = professorIds;
            return this;
        }

        public Builder WithTypes(IEnumerable<RoomBookingType>? types)
        {
            _filters.Types = types;
            return this;
        }

        public Builder WithStatus(IEnumerable<RoomBookingStatus>? status)
        {
            _filters.Status = status;
            return this;
        }

        public Builder WithAutoStartAtendance(bool? autoStartAtendance)
        {
            _filters.AutoStartAttendance = autoStartAtendance;
            return this;
        }

        public Builder WithRangeDate(DateTime? initialDate, DateTime? finalDate)
        {
            _filters.InitialDate = initialDate;
            _filters.FinalDate = finalDate;
            return this;
        }

        public RoomBookingFilters Build() => _filters;
    }
}
