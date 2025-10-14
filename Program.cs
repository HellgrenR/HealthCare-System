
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

booking.ShowAvalableTimes(doctor1);

booking.BookedApointments(doctor1);

booking.CreateBooking(doctor1, patient1, now);

booking.ShowBookingForDoctor(doctor1, 0);


Console.WriteLine("");



/*

Patient
Ska kunna begära en tid (bokning).
Ska kunna se sitt schema (bokade tider).

doktor
Ska kunna registrera och ändra tider.
Ska kunna godkänna eller avslå tidsförfrågningar.



*/