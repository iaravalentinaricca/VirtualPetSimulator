using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualPetSimulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
           World myWorld = new World();
            myWorld.Run();
        }
    }
}
