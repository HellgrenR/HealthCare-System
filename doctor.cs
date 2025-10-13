using System;
namespace App;

public class Doctor : User
{
    public List<Booking> bookings = new List<Booking>();

    public Doctor(string username, string password, bool isloggedin) : base(username, password, isloggedin)
    {

    }
}