using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domashna_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            byte izbor = 0;
            do
            {
                Console.WriteLine("vuvedi 4islo ot 1 do 4");
                Console.WriteLine("Sumata  od 1 do n");
                Console.WriteLine("da se vuvedat 4isla po-golemi ot 0.Da se izchislqva sumata na dadenite 4isla");
                Console.WriteLine("Izbterete 4islo od 1 do 4");
                izbor = byte.Parse(Console.ReadLine());
            }
            while (izbor > 4 || izbor < 1);
            switch (izbor)
            {
                case 0:
                    Console.WriteLine("wuvedi 4islo ");
                    int chislo = int.Parse(Console.ReadLine());
                    bool prosto = true;
                    if (chislo <= 1)
                    {
                        prosto = false;
                    }
                    else
                    {
                        for (int i = 2; i <= Math.Sqrt(chislo); i++)
                        {
                            if (chislo % i == 0)
                            {
                                prosto = false;
                                break;
                            }
                        }
                    }
                    if (prosto)
                    {
                        Console.WriteLine("4isloto e prosto");
                    }
                    else
                    {
                        Console.WriteLine("4isloto ne e prosto");
                    }
                    break;
                case 1:
                    Console.WriteLine("vuvedi 4islo ");
                    int n = int.Parse(Console.ReadLine());
                    int sum = 0;
                    for (int i = 1; i <= n; i++)
                    {
                        sum += i;
                    }
                    Console.WriteLine("Sumata ot 1 do " + n + " e: " + sum);
                    break;
                case 2:
                    int suma = 0;
                    int broi = 0;
                    int neshto;
                    do
                    {
                        Console.Write("Vuvedi 4islo");
                        neshto = int.Parse(Console.ReadLine());
                        if (neshto > 0)
                        {
                            suma += neshto;
                            broi++;
                        }
                    }
                    while (neshto > 0);
                    if (broi > 0)
                    {
                        Console.WriteLine("Sumata na polojitelnite chisla e: " + suma);
                    }
                    else
                    {
                        Console.WriteLine("Ne sa vucedeni polojitelni 4isla.");
                    }
                    break;
                case 3:
                    double num;
                    double sbora = 1;
                    do
                    {
                        Console.WriteLine("vuvedi 4islo");
                        num = double.Parse(Console.ReadLine());
                        if (num != 0)
                        {
                            sbora += num;
                        }
                        
                    }
                    while (num != 0);
                    {
                        Console.WriteLine("Sbora e " + sbora);
                    }
                    break;
            }
        }
    }
            
}
