namespace App;

public class Booking
{
    public int Id;
    public string PatientName;
    public string DoctorName;
    public DateTime Date;
    public bool Approved;


    public Booking(int id, string patientName, string doctorName, DateTime date)
    {

        Id = id;
        PatientName = patientName;
        DoctorName = doctorName;
        Date = date;
        Approved = false;

    }



}
