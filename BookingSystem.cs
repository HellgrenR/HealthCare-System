namespace App;

public class BookingSystem
{

    public List<Doctor> Doctors = new List<Doctor>();
    public List<Patient> Patients = new List<Patient>();
    public bool isOpenWeekends = false;
    public TimeSpan openingHour = new TimeSpan(8, 0, 0);

    public void ShowAvailableTimes(Doctor doctor)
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
                Console.WriteLine($"{hour}:00 - {hour + 1}:00 (busy)");
            }
            else
            {
                Console.WriteLine($"{hour}:00 - {hour + 1}:00 (available)");
            }
        }
    }
    /*
        public void TEST(DateTime time)
        {
            Console.WriteLine($"{time: hh mm ss}");
        }
    */
    public void CreateBooking(Doctor doctor, Patient patient, DateTime time)
    {
        bool timeTaken = false;

        foreach (Booking b in doctor.bookings)
        {
            if (b.Start == time)
            {
                timeTaken = true;
                break;
            }
        }

        if (timeTaken == true)
        {
            Console.WriteLine($"Time: {time:HH:mm} is already book for Dr.{doctor.Username}.");
        }
        else
        {
            int newId = doctor.bookings.Count + 1;
            Booking booking = new Booking(newId, patient, doctor, time);
            doctor.bookings.Add(booking);


            Console.WriteLine($"new booking for doctor: {doctor.Username}");
            Console.WriteLine($"Patient is: {patient.Username}");
            Console.WriteLine($"Time: {time}");
        }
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


