using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static System.Console;

namespace VirtualPetSimulator
{
    internal class VirtualPet
    {
       public string FullName;
       public int Age;
       public string Species;
       public bool IsAwake;
       private int ExperiencePoints;

        public VirtualPet(string petName, int petAge, string petSpecies, bool petIsAwake)
        {
            //WriteLine("Pet being constructed!");
            FullName = petName;
            Age = petAge;
            Species = petSpecies;
            IsAwake = petIsAwake;
        }

        public void Greet()
        {
            WriteLine($"My name is {FullName}, the {Species}!");
            WriteLine($"I am {Age} years old.");
            WriteLine($"Is Awake? {IsAwake}.");
        }

        public void Sleep()
        {
            IsAwake = false;
            WriteLine($"{FullName} is now happily snoring... Zzzzz");
        }

        public void Eat(string foodName)
        {
            WriteLine($"{FullName} is now eating {foodName}.");
        }
    }

}
