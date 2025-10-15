namespace App;

public class BookingSystem
{

    public List<Doctor> Doctors = new List<Doctor>();
    public List<Patient> Patients = new List<Patient>();

    public bool isOpenWeekends = false;
    public TimeSpan openingHour = new TimeSpan(8, 0, 0);

    public void ShowAvalableTimes(Doctor doctor)
    {
        Console.WriteLine($"available times for doctor: {doctor.Username}");
        DateTime date = DateTime.Today;
        for (int hour = 8; hour < 16; hour++)
        {
            DateTime time = new DateTime(date.Year, date.Month, date.Day, hour, 0, 0);

            bool isBooked = false;

            foreach (Booking b in doctor.bookings)
            {
                if (b.Start.Hour == hour && b.Start.Date == date.Date)
                {
                    isBooked = true;
                    break;
                }
            }

            if (isBooked)
            {
                Console.WriteLine($"{hour}:00 - {hour}:00 (busy)");
            }
            else
            {
                Console.WriteLine($"{hour}:00 - {hour}:00 (available)");
            }
        }
    }
    public void CreateBooking(Doctor doctor, Patient patient, DateTime time)
    {
        Console.WriteLine($"new booking for doctor: {doctor.Username}");
        Console.WriteLine($"Patient is: {patient.Username}");
        Console.WriteLine($"Time: {time}");

        // Skapa en bokning och lägg till den i läkarens bokningar
        Booking booking = new Booking(1, patient, doctor, time);
        doctor.bookings.Add(booking);

    }


    public void BookedApointments(Doctor doctor)
    {
        Console.WriteLine($"Booked apointments {doctor.Username}");

    }

    public void ShowBookingForDoctor(Doctor doctor, int bookingIndex)
    {
        Console.WriteLine($"Doctor {doctor.Username} has booking {doctor.bookings[bookingIndex].Id}");
    }


}


