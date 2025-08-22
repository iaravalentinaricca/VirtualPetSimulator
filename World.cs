using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static System.Console;

namespace VirtualPetSimulator
{
    internal class World
    {
        public void Run()
        {
            Title = "=== Virtual Pet Simulator ===";
            WriteLine(@"
____   ____.__         __               .__    __________        __   
\   \ /   /|__|_______/  |_ __ _______  |  |   \______   \ _____/  |_ 
 \   Y   / |  \_  __ \   __\  |  \__  \ |  |    |     ___// __ \   __\
  \     /  |  ||  | \/|  | |  |  // __ \|  |__  |    |   \  ___/|  |  
   \___/   |__||__|   |__| |____/(____  /____/  |____|    \___  >__|  
                                      \/                      \/      ");

            WriteLine("Welcome to the pet simulator!");
            WriteLine("");

            VirtualPet leoTheCat = new VirtualPet("Leo", 12, "Cat", true);

            WriteLine("> Pet 1");
            leoTheCat.Greet();
            leoTheCat.Eat("some dry food");
            WriteLine("");

            VirtualPet juniorTheParrot = new VirtualPet("Junior", 50, "Parrot", false);

            WriteLine("> Pet 2");
            juniorTheParrot.Greet();
            juniorTheParrot.Eat("a worm");
            juniorTheParrot.Sleep();
            WriteLine("");

            VirtualPet callieTheUnicorn = new VirtualPet("Callie", 250, "Unicorn", true);
            WriteLine("> Pet 3");
            callieTheUnicorn.Greet();
            callieTheUnicorn.Eat("rainbows");
            WriteLine("");

            WriteLine("Press any key to exit...");
            ReadKey();

            WriteLine("OMG");
        }
    }
}
