using System;
using System.Collections.Generic;
using System.Linq;

namespace Hospital_System
{
    internal class ExternalDepartments
    {
        public bool     HasGarden         { get; set; } = true;
        public int      BloodBankCapacity { get; set; }
        public Pharmacy HospitalPharmacy  { get; set; }

        // Ahmed Essam: replaced simple AmbulanceCount int with a real Ambulance fleet
        public List<Ambulance> AmbulanceFleet { get; set; } = new List<Ambulance>();

        /// <summary>Backward-compatible property — returns total fleet size.</summary>
        public int AmbulanceCount => AmbulanceFleet.Count;

        public ExternalDepartments(int bloodBankCapacity)
        {
            BloodBankCapacity = bloodBankCapacity;
            HospitalPharmacy = new Pharmacy();

            InitializeInitialFleet(); 
        }

        // Legacy constructor kept for compatibility
        public ExternalDepartments(int ambulanceCount, int bloodBankCapacity)
            : this(bloodBankCapacity) { }

        private void InitializeInitialFleet()
        {
            AmbulanceFleet.Add(new Ambulance("AMB-001", "Mercedes-Benz Sprinter"));
            AmbulanceFleet.Add(new Ambulance("AMB-002", "Ford Transit"));
            AmbulanceFleet.Add(new Ambulance("AMB-003", "Toyota HiAce"));
            AmbulanceFleet.Add(new Ambulance("AMB-004", "Renault Master"));
            AmbulanceFleet.Add(new Ambulance("AMB-005", "Van"));

           
            ambulanceCounter = AmbulanceFleet
                .Select(a => int.Parse(a.VehicleNumber.Split('-')[1]))
                .DefaultIfEmpty(0)
                .Max() + 1;
        }

        private int ambulanceCounter;

        public void AddAmbulance(string model)
        {
            string id = $"AMB-{ambulanceCounter:000}";
            ambulanceCounter++;

            AmbulanceFleet.Add(new Ambulance(id, model));
            Console.WriteLine($"[+] Ambulance {id} added to fleet.");
        }

        /// <summary>Dispatches first available ambulance; returns null if all busy.</summary>
        public Ambulance DispatchAvailableAmbulance(string destination)
        {
            var available = AmbulanceFleet.FirstOrDefault(a => a.IsAvailable);
            if (available != null)
            {
                available.Dispatch(destination);
                return available;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[!] ALERT: All ambulances are currently on missions!");
            Console.ResetColor();
            return null;
        }

        public void ShowExternalFacilities()
        {
            Console.WriteLine("\n--- External Facilities ---");
            Console.WriteLine($"Garden Available: {(HasGarden ? "Yes" : "No")}");
            Console.WriteLine($"Blood Bank Capacity: {BloodBankCapacity} units");
            Console.WriteLine($"Pharmacy Categories Loaded: {HospitalPharmacy.categories.Count}");
            int ready = AmbulanceFleet.Count(a => a.IsAvailable);
            Console.WriteLine($"Ambulances: {AmbulanceFleet.Count} total | {ready} available | {AmbulanceFleet.Count - ready} busy");
        }
    }
}
