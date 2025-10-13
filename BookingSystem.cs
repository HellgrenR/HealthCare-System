namespace App;

public class BookingSystem
{

    public List<Doctor> Doctors = new List<Doctor>();
    public List<Patient> Patients = new List<Patient>();

    public bool isOpenWeekends = false;
    public TimeSpan openingHour = new TimeSpan(8, 0, 0);

    public void ShowAvalableTimes(Doctor doctor)
    {
        Console.WriteLine($"avaliable times for doctor: {doctor.Username}");
    }

    public void BookedApointments(Doctor doctor)
    {
        Console.WriteLine($"Booked apointments {doctor.Username}");

    }

    public void ShowBookingForDoctor(Doctor doctor, int bookingIndex)
    {
        Console.WriteLine($"Doctor {doctor.Username} has booking {doctor.bookings[bookingIndex].Id}");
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

}


