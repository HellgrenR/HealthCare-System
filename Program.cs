using System.Reflection.Metadata.Ecma335;
using App;


List<User> users = new List<User>();
User activeUser = null;

List<Booking> bookings = new List<Booking>();

Doctor doctor1 = new Doctor("d1", "pass", false);
Doctor doctor2 = new Doctor("d2", "pass", false);

users.Add(doctor1);
users.Add(doctor2);


int BookingIdCounter = 0;

bool Running = true;

while (Running)
{
    if (activeUser == null)  // ------------------------LOGIN MENU----------------------
    {
        Console.WriteLine("-=Welcome to the Healcare system=-");
        Console.WriteLine("1. Login");
        Console.WriteLine("2. Create account");
        Console.WriteLine("3. Exit system");
        string Login_input = Console.ReadLine();
        switch (Login_input)
        {
            case "1":               //------------------------LOGIN----------------------
                Console.Write("Enter username: ");
                string L_username = Console.ReadLine();
                Console.Write("Enter password: ");
                string L_password = Console.ReadLine();
                foreach (User user in users)
                {

                    if (user.TryLogin(L_username, L_password))
                    {
                        activeUser = user;
                        Console.WriteLine("Login Succesfull!");
                        break;
                    }
                }
                break;

            case "2":               //---------------------CREATE ACCOUNT------------------
                Console.Write("Enter username: ");
                string C_username = Console.ReadLine();
                Console.Write("Enter password: ");
                string C_password = Console.ReadLine();
                bool isloggedin = false;

                User newUser = new Patient(C_username, C_password, isloggedin);
                users.Add(newUser);
                Console.WriteLine($"Account: {C_username} has been created.");
                break;

            case "3":               //------------------------EXIT-----------------------
                Console.WriteLine("Exiting System!");
                Running = false;
                break;
        }

    }
    //-------------------------------------LOGGED IN MENU----------------------------------------
    else
    {

        if (activeUser is Patient p)//--------------------------Patient Menu-------------------------------
        {
            Console.WriteLine($"Welcome {p.Username}");
            Console.WriteLine($"[1] - Request an apoitment");


            string inputP = Console.ReadLine();
            switch (inputP)
            {
                case "1":
                    Console.Write("Enter date (YYYY-MM-DD): ");
                    DateTime date = DateTime.Parse(Console.ReadLine());
                    Console.WriteLine("Doctors available: ");
                    for (int i = 0; 1 < users.Count; i++)
                    {
                        if (users[i] is Doctor)
                        {
                            Console.WriteLine($"index:{i} Doctor: {users[i].Username}");
                        }
                    }
                    Console.Write("Enter index of doctor you want: ");
                    string doctorName = Console.ReadLine();

                    Booking newBooking = new Booking(BookingIdCounter++, p.Username, doctorName, date);
                    bookings.Add(newBooking);
                    Console.WriteLine($"Apoitment has been Requested!");
                    Console.WriteLine("");



                    break;

            }




        }

        if (activeUser is Admin a)//--------------------------Admin Menu-------------------------------
        {
            Console.WriteLine($"Welcome {a.Username}");
        }

        if (activeUser is Doctor d)//--------------------------Doctor Menu-------------------------------
        {
            Console.WriteLine($"Welcome {d.Username}");
            Console.WriteLine($"[1] - Requested apoitments");


            string inputD = Console.ReadLine();
            switch (inputD)
            {
                case "1":
                    if (bookings.Count == 0)
                    {
                        Console.WriteLine("No booking requests");
                    }
                    else
                        Console.WriteLine("Booking requests: ");
                    for (int i = 1; i < bookings.Count; i++)
                    {
                        Console.WriteLine(bookings);
                    }
                    break;
            }


            Console.WriteLine($"Welcome {activeUser} to a terminal based HealthCare.");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            string input = Console.ReadLine();
            switch (input)
            {




            }






        }

    }
}
/*


TODO:

1. Patient

Ska kunna registrera sig och logga in. !!
Ska kunna se sin egen journal.
Ska kunna begära en tid (bokning).
Ska kunna se sitt schema (bokade tider).

2. Personal (vårdpersonal)

Ska kunna se patientjournaler.
Ska kunna markera journaler med olika läsbehörigheter.
Ska kunna registrera och ändra tider.
Ska kunna godkänna eller avslå tidsförfrågningar.
Ska kunna se schema för en plats (t.ex. vårdcentral).

3. Administratör (admin)

Ska kunna hantera rättigheter för andra användare.
Ska kunna tilldela roller (t.ex. personal, lokal admin).
Ska kunna skapa konton för personal.
Ska kunna lägga till platser (sjukhus, vårdcentraler).
Ska kunna godkänna eller avslå patientregistreringar.
Ska kunna se vem som har vilka behörigheter.
Systemet ska vara uppbyggt så att varje användare bara har tillgång till det som deras roll behöver.


*/