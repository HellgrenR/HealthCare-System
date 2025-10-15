
using System.Reflection.Metadata;
using App;


BookingSystem booking = new BookingSystem();


DateTime now = DateTime.Now;


Doctor doctor1 = new Doctor("d1", "p", true);
Doctor doctor2 = new Doctor("d2", "p", true);

booking.Doctors.Add(doctor1);
booking.Doctors.Add(doctor2);


Patient patient1 = new Patient("p1", "p", true);
Patient patient2 = new Patient("p2", "p", true);

booking.Patients.Add(patient1);
booking.Patients.Add(patient2);

Console.WriteLine("Welcome to booking system");
Console.WriteLine("what doctor would you like to book?");
for (int i = 0; i < booking.Doctors.Count; i++)
{
    Console.WriteLine($"Doctor Index:{i} Dr.{booking.Doctors[i].Username}.");
}

int BookedDrIndex = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter index of Doctor to book.");

booking.ShowAvailableTimes(booking.Doctors[BookedDrIndex]);




//booking.ShowAvailableTimes();



/*

Patient
location ska också väljas när en bokning sk

Ska kunna begära en tid (bokning).
Ska kunna se sitt schema (bokade tider).

doktor
Ska kunna registrera och ändra tider.
Ska kunna godkänna eller avslå tidsförfrågningar.





booking.ShowAvailableTimes(doctor1);


booking.CreateBooking(doctor1, patient1, now);

booking.ShowBookingForDoctor(doctor1, 0);

booking.BookedApointments(doctor1);
*/