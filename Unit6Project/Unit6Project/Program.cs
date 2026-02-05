using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
/*
Emma Sciaraffia
01/09/2025
Project Description: Allows the user to add a number of shoes of 3 models of Adidas to their closet and returns the total value. 
Demonstrates polymorphism and abstract classes. 
 */
namespace Unit6Project
{
    public abstract class Shoe { 
        public abstract double Value { get; }//price of a shoe for a particular model
        protected int Count { get; set; } //represents the number of shoes of each model the user has
        public abstract string ModelName { get;} //shoe model name
        public Shoe(int count) {
            Count = count;
        }
        public abstract double GetValue(); //returns the price for all the shoes of one model 
    }
    internal class Gazelle:Shoe { //derived class from Shoe, represents the model "Gazelle"
        public override double Value { get { return 120; } } //price of a pair of gazelles
        public override string ModelName { get { return "Gazelle"; } } //name for class
        public Gazelle(int count):base(count) { //will store how many gazelles the user owns
            Count = count;
        }
        public override double GetValue() //overrides abstract method of GetValue to return the price of the gazelles
        {
            return Value;
        }

    }

    internal class Samba : Shoe //derived class from Shoe, represents the model "Samba"
    {
        public override double Value { get { return 110; } }//price of a pair of sambas
        public override string ModelName { get { return "Samba"; } } //name for class
        public Samba(int count) : base(count) //stores how many sambas the user owns
        {
            Count = count;
        }
        public override double GetValue()//overrides abstract method of GetValue to return the price of the sambas
        {
            return Value;
        }
    }
    internal class Superstar : Shoe //derived class of shoe called "superstar"
    {
        public override double Value { get { return 100; } } //stores the price of a pair of superstars
        public override string ModelName { get { return "Superstar"; } } //name of shoe
        public Superstar(int count) : base(count) //stores how many superstars the user owns
        {
            Count = count;
          
        }
        public override double GetValue() //returns the price of a pair of superstars
        {
            return Value;
        }
    }
    public class Closet { //equivalent of 'coin jar,' stores quantity of shoes
        public static List<Shoe> allshoes=new List<Shoe>(); //list with all the shoes
        public static void AddShoe(Shoe shoe, int count) { //adds shoes to the list of all the shoes
            for(int i=0; i<count; i++)
                allshoes.Add(shoe);
        }
        public static double TotalValue() { //calculates the total price of all the shoes that the user owns
            double val = 0;
            foreach (Shoe shoe in allshoes) {
                val += shoe.GetValue();
            }
            return val;
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //greeting
            Console.WriteLine("Hello!! Welcome to the Adidas Shop.");

            //begin collecting data on the user
            Console.Write("How many 'Gazelles would you like to purchase? (enter a number): "); //user enters amount of gazelles
            int number;
            bool num = int.TryParse(Console.ReadLine(), out number);
            while (num==false || number<0) {
                Console.Write("How many 'Gazelles' would you like to purchase? (enter a number): ");
                num = int.TryParse(Console.ReadLine(), out number);
               
                
            }
            Gazelle s1 = new Gazelle(number);
            Closet.AddShoe(s1, number); //adds the quantity of gazelles to the list of total shoes
            Console.Write("How many 'Sambas' would you like to purchase? (enter a number): ");//user enters amount of sambas
            num = int.TryParse(Console.ReadLine(), out number);
            while (num == false || number < 0)
            {
                Console.Write("How many 'Sambas' would you like to purchase? (enter a number): ");
                num = int.TryParse(Console.ReadLine(), out number);
                
                
            }
            Samba s2 = new Samba(number);
            Closet.AddShoe(s2, number); //adds the quantity of sambas to the list of total shoes

            Console.Write("How many 'Superstars' would you like to purchase? (enter a number): ");//user enters amount of superstars
            num = int.TryParse(Console.ReadLine(), out number);
            while (num == false || number < 0)
            {
                Console.Write("How many 'Superstars' would you like to purchase? (enter a number): ");
                num = int.TryParse(Console.ReadLine(), out number);
               
            }
            Superstar s3 = new Superstar(number);
            Closet.AddShoe(s3, number); //adds the quantity of superstars to the list of total shoes
            

            //end of the simulation
            //allows the user to see the total value of their closet
            Console.Write("Click '!' to see your closet value: ");
            if (Console.ReadLine()==("!")) { Console.WriteLine("Your closet has a total value of $"+Closet.TotalValue()); }
            Console.WriteLine("Thank you for visiting!"); //bids user goodbye
        }
    }
}
