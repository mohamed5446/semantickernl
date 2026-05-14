using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace semantickernl.Plugins
{
    public class SmartHomePlugin
    {

        [KernelFunction("get_repair_materials")]
        [Description("Gets a list of suitable repair tools and materials based on the issue type.")]
        public List<string> GetRepairMaterials(string issuetype)
        {
            List<string> tools = new List<string>();

            string type = issuetype.ToLower();
            if (type == "plumbing")
            {
                tools.Add("Wrench");
                tools.Add("Teflon Tape");
                tools.Add("Plumber's Putty");
            }
            else if (type == "electricity")
            {
                tools.Add("Insulated Gloves");
                tools.Add("Wire Strippers");
                tools.Add("Voltage Tester");
            }
            else if (type == "carpentry")
            {
                tools.Add("Hammer");
                tools.Add("Nails");
                tools.Add("Wood Glue");
            }
            else if (type == "hvac")
            {
                tools.Add("Multimeter");
                tools.Add("Screwdriver Set");
            }
            else if (type == "automotive")
            {
                tools.Add("Socket Set");
                tools.Add("Jack");
            }
            else
            {
                tools.Add("Basic Toolkit");
                tools.Add("Safety Goggles");
            }

            return tools;
        }
        public List<string> GetRepairSteps(string issuetype)
        {
            List<string> steps = new List<string>();
            string type = issuetype.ToLower();

            if (type == "electricity" || type == "hvac")
            {
                steps.Add("SAFETY WARNING: This is a dangerous issue.");
                steps.Add("DO NOT provide DIY repair steps. Call make_appointment.");
            }
            else if (type == "plumbing")
            {
                steps.Add("1. Turn off the main water supply.");
                steps.Add("2. Place a bucket under the leak.");
                steps.Add("3. Apply Teflon tape to the threads.");
            }
            else if (type == "carpentry")
            {
                steps.Add("1. Measure the area carefully.");
                steps.Add("2. Apply wood glue.");
                steps.Add("3. Secure with nails or clamps.");
            }
            else
            {
                steps.Add("1. Assess the damage carefully.");
                steps.Add("2. Clean the area before applying any fix.");
            }

            return steps;
        }

        [KernelFunction("make_appointment")]
        [Description("Schedules a professional appointment for dangerous or complex issues and returns the appointment details.")]
        public Appointment MakeAppointment(string issuetype, DateTime preferred_date)
        {
            DateTime finalDate = preferred_date;



            return new Appointment()
            {
                Id = "APP-" + new Random().Next(1000, 9999).ToString(),
                Date = finalDate,
                Name = "John Doe"
            };
        }
    }
}
