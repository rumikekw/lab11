using System;

namespace rumi
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime EventDate { get; set; }
        public int MaxParticipants { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Date: {EventDate:yyyy-MM-dd HH:mm} | Max Participants: {MaxParticipants}";
        }
    }
}