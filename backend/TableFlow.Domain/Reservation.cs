using TableFlow.Domain.Validation;

namespace TableFlow.Domain
{
    public class Reservation
    {
        public int Id { get; }

        public int VenueId { get; }

        public int PartySize { get;}

        private readonly HashSet<int> _tableIds;

        public DateTimeOffset StartTime { get;}
        public DateTimeOffset EndTime { get;}

        public Reservation(int id, int venueId, int partySize, HashSet<int> tableIds, DateTimeOffset startTime, DateTimeOffset endTime)
        {
            ValidatePartySize(partySize);
            ValidateTimestamps(startTime, endTime);
            ValidateTableIds(tableIds);
            DomainGuards.RequirePositiveId(id, nameof(id));
            DomainGuards.RequirePositiveId(venueId, nameof(venueId));

            Id = id;
            VenueId = venueId;
            PartySize = partySize;
            _tableIds = new HashSet<int>(tableIds);
            StartTime = startTime;
            EndTime = endTime;
        }

        private static void ValidatePartySize(int partySize)
        {
            if(partySize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(partySize), "Party size must be greater than zero.");
            }
        }

        private static void ValidateTimestamps(DateTimeOffset startTime, DateTimeOffset endTime)
        {

            if (startTime == default)
            {
                throw new ArgumentException(
                    "Start time cannot be the default value.",
                    nameof(startTime));
            }

            if (endTime == default)
            {
                throw new ArgumentException(
                    "End time cannot be the default value.",
                    nameof(endTime));
            }

            if(startTime.Offset != TimeSpan.Zero)
            {
                throw new ArgumentException(
                    "Times must be in UTC.", nameof(startTime));
            }

            if(endTime.Offset != TimeSpan.Zero)
            {
                throw new ArgumentException(
                    "Times must be in UTC.", nameof(endTime));
            }

            if (endTime <= startTime)
            {
                throw new ArgumentException("End time must be later than start time.", nameof(endTime));
            }
        }

        public IReadOnlyCollection<int> GetTableIds() => _tableIds.AsReadOnly();

        private static void ValidateTableIds(HashSet<int> tableIds)
        {
            ArgumentNullException.ThrowIfNull(tableIds);

            if (tableIds.Count == 0)
            {
                throw new ArgumentException(
                    "Reservation must have at least one table assigned.",
                    nameof(tableIds));
            }

            foreach (var tableId in tableIds)
            {
                DomainGuards.RequirePositiveId(tableId, nameof(tableIds));
            }
        }
    }
}
