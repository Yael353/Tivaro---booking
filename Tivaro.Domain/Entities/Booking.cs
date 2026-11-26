using System;
using System.Collections.Generic;
using System.Text;

namespace Tivaro.Domain.Entities
{
    public class Booking
    {
        public Guid BookingId { get; private set; }
        public DateTime StartTime { get;  private set; }
        public DateTime EndTime { get; private set; }

        public Booking( Guid bookingId, DateTime startTime, DateTime endTime)
        {
            ValidateTime(startTime, endTime);

            BookingId = bookingId;
            StartTime = startTime;
            EndTime = endTime;
        }

        public void Rescheduel(DateTime newStartTime, DateTime newEndTime)
        {
            ValidateTime(newStartTime, newEndTime);
            StartTime = newStartTime;
                EndTime = newEndTime;
        }

        private static void ValidateTime(DateTime newStartTime, DateTime newEndTime)
        {
            if (newStartTime >= newEndTime)
            {
                throw new ArgumentException("Starttiden måste vara tidigare än Sluttiden", nameof(newEndTime));
            }            
        }

    }

    

    
}
