namespace Labbb6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int? num = null;
            //if (num.HasValue)
            //{
            //    Console.WriteLine($"Deyer Movcuddur{num.Value}");
            //}
            //else
            //{
            //    Console.WriteLine("Deyer movcud deyiil");
            //}

            Sum(3,7);
            //Console.WriteLine(Score(null));
            //Console.WriteLine(Score(45));   
            //Console.WriteLine(Score(65));




        }

        static int Sum(int? a, int? b)
        {
            int x =  a ?? 0;
            int y = b ?? 0;
            return x + y;
        }

        //static string Score(double? score)
        //    {
        //    if (score == null)
        //             return "Imtahan Vermeyib";


        //    if(score <51)
        //    {
        //        return "Kesildi";
        //    }
        //    else if(score <71)
        //    {
        //        return "Kafi";
        //    }
        //    else if(score < 91)
        //    {
        //        return "Yaxsi";
        //    }
        //    else
        //    {
        //        return "Ela";
        //    }

        //    return "Yanlis Bal";



        //}   



    }
}
