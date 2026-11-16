namespace TableFlow.Domain
{
    public class Table
    {
        public int Id { get; }

        public int VenueId { get; }

        public string Label { get; private set; }

        public int Capacity { get; private set; }
        
        public bool IsActive { get; private set; } = true;

        public Table(int id, int venueId, string label, int capacity)
        {
            ValidateId(id, nameof(id));
            Id = id;
            ValidateId(venueId, nameof(venueId));
            VenueId = venueId;
            ValidateLabel(label);
            Label = label.Trim();
            ValidateCapacity(capacity);
            Capacity = capacity;
        }

        private static void ValidateLabel(string? label)
        {
            if(string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("Label cannot be empty or whitespace.", nameof(label));
            }

            label = label.Trim();

            if(label.Length < 1 || label.Length > 30)
            {
                throw new ArgumentException("Label must be between 1 and 30 characters.", nameof(label));
            }
        }

        private static void ValidateCapacity(int capacity)
        {
            if (capacity < 1 || capacity > 30)
            {
                throw new ArgumentException("Capacity must be between 1 and 30.", nameof(capacity));
            }
        }

        private static void ValidateId(int id, string paramName)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(paramName, "Id must be a positive integer.");
            }
        }

        public void ChangeCapacity(int newCapacity)
        {
            ValidateCapacity(newCapacity);
            Capacity = newCapacity;
        }
        public void ActivateTable()
        {
            IsActive = true;
        }
        public void DeactivateTable()
        {
            IsActive = false;
        }

        public void ChangeLabel(string newLabel)
        {
            ValidateLabel(newLabel);
            Label = newLabel.Trim();
        }
    }
}
