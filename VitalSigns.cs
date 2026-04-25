using System;

namespace Hospital_System
{
    // Made by Ahmed Essam
    public class VitalSigns
    {
        public int HeartRate { get; set; }
        public int OxygenLevel { get; set; }
        public double Temperature { get; set; }
        public int SystolicBP { get; set; }

        // Status properties (used in UI)
        public string HeartRateStatus
        {
            get
            {
                if (HeartRate >= 60 && HeartRate <= 100)
                    return "Normal";
                else if (HeartRate < 60 && HeartRate > 0)
                    return "Low";
                else if (HeartRate > 100)
                    return "High";
                else
                    return "Invalid";
            }
        }

        public string OxygenStatus
        {
            get
            {
                if (OxygenLevel >= 95 && OxygenLevel <= 100)
                    return "Normal";
                else if (OxygenLevel >= 90 && OxygenLevel < 95)
                    return "Low (Caution)";
                else if (OxygenLevel > 0)
                    return "Critical!";
                else
                    return "Invalid";
            }
        }

        public string TemperatureStatus
        {
            get
            {
                if (Temperature >= 36.5 && Temperature <= 37.5)
                    return "Normal";
                else if (Temperature > 37.5 && Temperature <= 38.5)
                    return "Mild Fever";
                else if (Temperature > 38.5)
                    return "High Fever!";
                else
                    return "Invalid";
            }
        }

        public string BPStatus
        {
            get
            {
                if (SystolicBP >= 90 && SystolicBP <= 120)
                    return "Normal";
                else if (SystolicBP > 120)
                    return "High";
                else if (SystolicBP >= 0)
                    return "Low";
                else
                    return "Invalid";
            }
        }

        public void CheckHeartRateStatus()
        {
            if (HeartRate >= 60 && HeartRate <= 100)
                Console.WriteLine("Heart rate is Normal.");
            else if (HeartRate < 60 && HeartRate > 0)
                Console.WriteLine("Heart rate is Low.");
            else if (HeartRate > 100)
                Console.WriteLine("Heart rate is High.");
            else
                Console.WriteLine("Error: Invalid heart rate.");
        }

        public void CheckOxygenStatus()
        {
            if (OxygenLevel >= 95 && OxygenLevel <= 100)
                Console.WriteLine("Oxygen level is Normal.");
            else if (OxygenLevel >= 90 && OxygenLevel < 95)
                Console.WriteLine("Oxygen level is Low (Caution).");
            else if (OxygenLevel < 90 && OxygenLevel > 0)
                Console.WriteLine("Critical: Patient needs Oxygen!");
            else
                Console.WriteLine("Error: Invalid Oxygen reading.");
        }

        public void CheckTemperatureStatus()
        {
            if (Temperature >= 36.5 && Temperature <= 37.5)
                Console.WriteLine("Temperature is Normal.");
            else if (Temperature > 37.5 && Temperature <= 38.5)
                Console.WriteLine("Patient has a mild Fever.");
            else if (Temperature > 38.5)
                Console.WriteLine("High Fever! Needs intervention.");
            else
                Console.WriteLine("Error: Invalid Temperature reading.");
        }

        public void CheckBloodPressureStatus()
        {
            if (SystolicBP >= 90 && SystolicBP <= 120)
                Console.WriteLine("Blood Pressure is Normal.");
            else if (SystolicBP > 120)
                Console.WriteLine("High Blood Pressure.");
            else if (SystolicBP >= 0)
                Console.WriteLine("Blood Pressure is Low.");
            else
                Console.WriteLine("Error: Invalid Blood Pressure reading.");
        }

        public void CheckAllVitals()
        {
            Console.WriteLine("\n=== Vital Signs Report ===");
            CheckHeartRateStatus();
            CheckOxygenStatus();
            CheckTemperatureStatus();
            CheckBloodPressureStatus();
            Console.WriteLine("----------------------------------");
        }
    }
}