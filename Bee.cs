using System;
using System.Threading;

namespace BeeSimulator;

class Program
{
    static void ColoredText(string text, ConsoleColor color)
    {
        Thread.Sleep(500);
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = ConsoleColor.White;
    }
    
    static void Text(string text)
    {
        Thread.Sleep(500);
        Console.WriteLine(text);
    }
    
    static void Main(string[] args)
    {
        ColoredText("Rules:", ConsoleColor.Red);
        ColoredText("\nPollinate - costs 0.5 energy, gains pollen based on favorite flower type.\nMake honey - costs 3 energy and 3 pollen to make one honey.\nRest - restores +1 energy, but costs 1 honey.\n\nStarting energy depends on bee role. If you want to end the game, type: Exit\n\n\n", ConsoleColor.DarkRed);
        
        string role;
        string flower;
        string color;

        Text("What is your role?");
        ColoredText("Queen (8 energy)\nWorker (5 energy)\nDrone (0 energy)\nCustom (3 energy)", ConsoleColor.Gray);
        role = Console.ReadLine();
        
        Text("\nWhat is your favorite flower?");
        ColoredText("Drop rates: \nDandelion (70% chance for 0 pollen, 30% chance for 3-6 pollen)\nSnowdrop (50% chance for 0-1 pollen, 50% chance for 2-3 pollen)\nCrocus (90% chance for 3 pollen, 10% chance for 0-2 pollen)\nCustom (1 pollen)", ConsoleColor.Gray);
        flower = Console.ReadLine();
        
        Text("\nWhat is your color?");
        Bee bee;
        color = Console.ReadLine();
        
        // Easter egg for red bee!
        if (color.ToLower() == "red")
        {
            ColoredText($"Red easter egg! \nYour red {role} bee makes exclusively red mega-honey. :)", ConsoleColor.Red);
            bee = new MegaBee(role, flower, color);
        }
        else
        {
            bee = new Bee(role, flower, color);
        }

        const int maxActions = 10;
        int actionsRemaining = maxActions;
        
        // Show initial stats
        Text("\n=== Starting Stats ===");
        ColoredText($"Energy: {bee.GetEnergy()}\nPollen: {bee.GetPollen()}\nHoney: {bee.GetHoney()}", ConsoleColor.Cyan);
        
        while (actionsRemaining > 0)
        {
            Text("\n\nEnter action (Pollinate/Rest/Make honey/Status/Exit):");
            string action = Console.ReadLine();
            
            switch (action.ToLower())
            {
                case "pollinate":
                case "opel":
                    actionsRemaining--;
                    bee.Pollinate();
                    break;
                case "rest":
                case "oddych":
                    actionsRemaining--;
                    bee.Rest();
                    break;
                case "make honey":
                case "vyrob med":
                    actionsRemaining--;
                    bee.MakeHoney();
                    break;
                case "status":
                    // Don't decrease actions for checking status
                    ColoredText($"\n=== Current Stats ===\nEnergy: {bee.GetEnergy()}\nPollen: {bee.GetPollen()}\nHoney: {bee.GetHoney()}", ConsoleColor.Cyan);
                    continue; // Skip the action counter at the bottom
                case "exit":
                case "koniec":
                    actionsRemaining = 0;
                    ColoredText("The bee has stopped working", ConsoleColor.DarkRed);
                    break;
                default:
                    Text("The bee cannot perform this action.");
                    continue; // Don't count invalid actions
            }
            
            ColoredText($"Actions remaining: {actionsRemaining}", ConsoleColor.DarkGray);
        }
        
        bee.EndOfDay();
    }

    class Bee
    {
        protected string role;
        protected string flower;
        protected string color;
        protected double energy;
        protected int pollen;
        protected int honey;
        protected Random random;

        public Bee(string role, string flower, string color)
        {
            this.role = role;
            this.flower = flower;
            this.color = color;
            this.pollen = 1;
            this.honey = 0;
            this.random = new Random();
            
            switch (role)
            {
                case "Queen":
                    energy = 8;
                    break;
                case "Worker":
                    energy = 5;
                    break;
                case "Drone":
                    energy = 0;
                    break;
                default:
                    energy = 3;
                    break;
            }
        }
        
        public void EndOfDay()
        {
            Text($"Your {color} {role} bee has at the end of the day:\n{pollen} pollen\n{honey} honey\n{energy} energy");
        }
        
        // Getter methods to display stats
        public double GetEnergy() { return energy; }
        public int GetPollen() { return pollen; }
        public int GetHoney() { return honey; }

        public void Pollinate()
        {
            if (energy >= 0.5)
            {
                Text($"\nThis {color} {role} bee is flying to its favorite flower: {flower}.");
                ColoredText($"The {role} bee pollinated the {flower}.", ConsoleColor.DarkYellow);
                energy -= 0.5;
                
                int chance = random.Next(0, 101);
                int collectedPollen = 0;
                
                if (flower == "Dandelion")
                {
                    if (chance < 71)
                    {
                        collectedPollen = 0;
                    }
                    else if (chance > 70)
                    {
                        collectedPollen = random.Next(3, 7);
                    }
                }
                else if (flower == "Snowdrop")
                {
                    if (chance < 51)
                    {
                        collectedPollen = random.Next(0, 2);
                    }
                    else if (chance > 50)
                    {
                        collectedPollen = random.Next(2, 4);
                    }
                }
                else if (flower == "Crocus")
                {
                    if (chance < 91)
                    {
                        collectedPollen = 3;
                    }
                    else if (chance > 90)
                    {
                        collectedPollen = random.Next(0, 3);
                    }
                }
                else
                {
                    collectedPollen = 1;
                }
                
                pollen += collectedPollen;
                Text($"This {color} {role} bee collected {collectedPollen} pollen and has {energy} energy and {pollen} pollen remaining.");
            }
            else
            {
                Text($"\nThe {role} bee doesn't have enough energy to pollinate {flower} and must rest.");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
        }
        
        public void Rest()
        {
            if (energy < 10 && honey > 0)
            {
                Text($"\nThis {color} {role} bee is flying back home with its favorite flower {flower} to rest.\n");
                energy++;
                honey--;
                ColoredText($"The bee now has:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else if (energy >= 10)
            {
                Text($"\nThe {role} bee is well rested and doesn't want to sleep anymore.");
            }
            else
            {
                Text($"\nThe {role} bee doesn't have enough honey!");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
        }
        
        public virtual void MakeHoney()
        {
            if (energy >= 3 && pollen >= 3)
            {
                Text($"The {role} bee is making honey.");
                energy -= 3;
                pollen -= 3;
                honey++;
                ColoredText($"\nThe {role} bee made honey!", ConsoleColor.DarkYellow);
                ColoredText($"\n\nNow has:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else if (energy < 3 && pollen < 3)
            {
                Text($"\nThe {role} bee doesn't have enough energy (3) and pollen (3)!");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else if (energy >= 3 && pollen < 3)
            {
                Text($"\nThe {role} bee doesn't have enough pollen! (3 needed)");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else
            {
                Text($"\nThe {role} bee doesn't have enough energy! (3 needed)");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
        }
    }

    class MegaBee : Bee
    {
        public MegaBee(string role, string flower, string color) : base(role, flower, color) { }

        public override void MakeHoney()
        {
            if (energy >= 3 && pollen >= 3)
            {
                energy -= 3;
                pollen -= 3;
                honey += 3;
                ColoredText("Your red Mega-Bee made Mega-Honey!", ConsoleColor.Red);
                ColoredText($"\n\nNow has:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else if (energy < 3 && pollen < 3)
            {
                Text($"The {role} bee doesn't have enough energy (3) and pollen (3)!");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else if (energy >= 3 && pollen < 3)
            {
                Text($"The {role} bee doesn't have enough pollen! (3 needed)");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
            else
            {
                Text($"The {role} bee doesn't have enough energy! (3 needed)");
                ColoredText($"\n\nCurrent status:\n{energy} energy\n{pollen} pollen\n{honey} honey", ConsoleColor.Gray);
            }
        }
    }
}