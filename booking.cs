namespace App;

public class Booking
{
    public int Id { get; set; }
    public Patient Patient { get; set; }
    public Doctor Doctor { get; set; }
    public DateTime Start { get; set; }
    public TimeSpan Duration = TimeSpan.FromMinutes(60);

    public bool Approved;


    public Booking(int id, Patient patient, Doctor doctor, DateTime start)
    {

        Id = id;
        Patient = patient;
        Doctor = doctor;
        Start = start;
        Approved = false;

    }



}
