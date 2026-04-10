using Microsoft.EntityFrameworkCore;
using session14_pro3.Data;
using session14_pro3.Entities;
using System;
using System.Numerics;

namespace session14_pro3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<HealthDbContext>()
             .UseSqlServer("Server=DESKTOP-H6MEIS4\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;")
             .Options;

            //create DbContext
            using var Context = new HealthDbContext(options);

            Context.Database.EnsureDeleted();  // Delte the database 
            // create the database if it does not exist
            Context.Database.EnsureCreated();

            var patient1 = new Patient
            {
                Name = "Ahmed Ali",
                DateOfBirth = new DateTime(2001, 5, 10)
            };

            var patient2 = new Patient
            {
                Name = "Sara Mohamed",
                DateOfBirth = new DateTime(1999, 8, 15)
            };

            Context.Patients.AddRange(patient1, patient2);
            Context.SaveChanges();

            var doctor1 = new Doctor
            {
                Name = "Dr John",
                Specialization = "Cardiology"
            };

            var doctor2 = new Doctor
            {
                Name = "Dr Mona",
                Specialization = "Dermatology"
            };

            Context.Doctors.AddRange(doctor1, doctor2);
            Context.SaveChanges();

            var appointment1 = new Appiontment
            {
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Now
            };

            var appointment2 = new Appiontment
            {
                PatientId = 2,
                DoctorId = 2,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            Context.Appiontments.AddRange(appointment1, appointment2);
            Context.SaveChanges();

            //print patient

            var patients =  Context.Patients.ToList();

            Console.WriteLine("===== Patients =====");

            foreach (var p in patients)
            {
                Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, DOB: {p.DateOfBirth}");
            }

            var doctors = Context.Doctors.ToList();

            Console.WriteLine("===== Doctors =====");

            foreach (var d in doctors)
            {
                Console.WriteLine($"Id: {d.Id}, Name: {d.Name}, Specialization: {d.Specialization}");
            }


            //print appointments
            var appointments = Context.Appiontments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .ToList();

            Console.WriteLine("===== Appointments =====");

            foreach (var a in appointments)
            {
                Console.WriteLine(
                    $" Patient: {a.Patient.Name}, Doctor: {a.Doctor.Name}, Date: {a.AppointmentDate}"
                );
            }





        }
    }
}
