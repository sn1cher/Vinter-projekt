Console.WriteLine("Welcome to the Brainrot Fight Arena!");
Console.WriteLine();
Console.WriteLine("Now you have 0 level up points!");
Console.WriteLine();
Console.WriteLine("To earn more, and upgrade your skills, fight your opponents");
Console.WriteLine();
Console.WriteLine("And maybe, when you will be strong enough, you will have chance to fight with final boss, and become strongest fighter in the world!!!");
Console.WriteLine();
Console.WriteLine("Goodluck Fighter");
Console.WriteLine("- - - - - - - - -");
Console.WriteLine("- - - - - - - - >");

string fighter;

int fighterMaxHp = 100;
int fighterHp = fighterMaxHp;
int fighterDmg = 20;
int levelUpPoints = 0;
int level = 1;

string Subzeero = "Subzeero";
int SubzeeroHp = 70;
int SubzeeroDmg = 10;
int levelUpPointsSubzeero = 50;

string Scorpion = "Scorpion";
int ScorpionHp = 80;
int ScorpionDmg = 20;
int levelUpPointsScorpion = 100;

string Goro = "Goro";
int GoroHp = 90;
int GoroDmg = 30;
int levelUpPointsGoro = 500;

string ShaoKan = "Shao Kan";
int ShaoKanHp = 500;
int ShaoKanDmg = 50;
int levelUpPointsShaoKan = 10000;

Console.WriteLine();
Console.WriteLine("Enter your fighters name");

fighter = Console.ReadLine();

Console.WriteLine();
Console.WriteLine($"Welcome to the fighting arena {fighter}");
Console.WriteLine($"Your damage: {fighterDmg}");
Console.WriteLine($"Your HP: {fighterHp}");
Console.WriteLine($"Your level: {level}");
Console.WriteLine("- - - >");

Console.WriteLine($"Your first opponent is {Subzeero}");
Console.WriteLine($"Enemy HP: {SubzeeroHp}");
Console.WriteLine($"Enemy Damage: {SubzeeroDmg}");

while (fighterHp > 0 && SubzeeroHp > 0)
{
    Console.WriteLine("Press 1 to attack");

    int attack = int.Parse(Console.ReadLine());

    if (attack == 1)
    {
        SubzeeroHp -= fighterDmg;

        if (SubzeeroHp < 0)
        {
            SubzeeroHp = 0;
        }

        Console.WriteLine();
        Console.WriteLine($"You attacked {Subzeero}!");
        Console.WriteLine($"Subzeero HP: {SubzeeroHp}");

        if (SubzeeroHp > 0)
        {
            fighterHp -= SubzeeroDmg;

            if (fighterHp < 0)
            {
                fighterHp = 0;
            }

            Console.WriteLine();
            Console.WriteLine($"{Subzeero} attacked you!");
            Console.WriteLine($"Your HP: {fighterHp}");
        }
    }
}


if (SubzeeroHp <= 0)
{
    Console.WriteLine();
    Console.WriteLine("You won your first fight!");

    levelUpPoints += levelUpPointsSubzeero;

    Console.WriteLine($"You earned {levelUpPointsSubzeero} level up points!");
    Console.WriteLine($"Your total points: {levelUpPoints}");

    Console.WriteLine();
    Console.WriteLine("Now you can upgrade your skills!");
    Console.WriteLine("Press 1 - +50 HP");
    Console.WriteLine("Press 2 - +20 Damage");

    string UppgradeChoise = Console.ReadLine();

    if (UppgradeChoise == "1" && levelUpPoints >= 50)
    {
        fighterMaxHp += 50;
        levelUpPoints -= 50;

        Console.WriteLine($"Your new Max HP: {fighterMaxHp}");
    }
    else if (UppgradeChoise == "2" && levelUpPoints >= 50)
    {
        fighterDmg += 20;
        levelUpPoints -= 50;

        Console.WriteLine($"Your new Damage: {fighterDmg}");
    }
    else
    {
        Console.WriteLine("Invalid choice or not enough points!");
    }

    Console.WriteLine($"You have: {levelUpPoints} level up points now!");

    fighterHp = fighterMaxHp;
}


while(fighterHp > 0 && ScorpionHp > 0)
{
    Console.WriteLine("Press 1 to attack");

    int attack = int.Parse(Console.ReadLine());

    if (attack == 1)
    {
        ScorpionHp -= fighterDmg;

        if (ScorpionHp < 0)
        {
            ScorpionHp = 0;
        }

        Console.WriteLine();
        Console.WriteLine($"You attacked {Scorpion}!");
        Console.WriteLine($"Scorpion HP: {ScorpionHp}");

        if (ScorpionHp > 0)
        {
            fighterHp -= ScorpionDmg;

            if (fighterHp < 0)
            {
                fighterHp = 0;
                levelUpPoints += levelUpPointsScorpion;
            }

            Console.WriteLine();
            Console.WriteLine($"{Scorpion} attacked you!");
            Console.WriteLine($"Your HP: {fighterHp}");
        }
    }
}


while (levelUpPoints >= 50)
{
    Console.WriteLine();
    Console.WriteLine($"You have {levelUpPoints} points!");
    Console.WriteLine("Choose your upgrade:");
    Console.WriteLine("1 - +75 HP (100 points)");
    Console.WriteLine("2 - +50 HP (50 points)");
    Console.WriteLine("3 - +40 Damage (100 points)");
    Console.WriteLine("4 - +20 Damage (50 points)");
    Console.WriteLine("5 - Finish upgrading");

    string UppgradeChoise = Console.ReadLine();

    if (UppgradeChoise == "1" && levelUpPoints >= 100)
    {
        fighterMaxHp += 75;
        levelUpPoints -= 100;

        Console.WriteLine($"Your new Max HP: {fighterMaxHp}");
    }
    else if (UppgradeChoise == "2" && levelUpPoints >= 50)
    {
        fighterMaxHp += 50;
        levelUpPoints -= 50;

        Console.WriteLine($"Your new Max HP: {fighterMaxHp}");
    }
    else if (UppgradeChoise == "3" && levelUpPoints >= 100)
    {
        fighterDmg += 40;
        levelUpPoints -= 100;

        Console.WriteLine($"Your new Damage: {fighterDmg}");
    }
    else if (UppgradeChoise == "4" && levelUpPoints >= 50)
    {
        fighterDmg += 20;
        levelUpPoints -= 50;

        Console.WriteLine($"Your new Damage: {fighterDmg}");
    }
    else if (UppgradeChoise == "5")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice or not enough points!");
    }
}

Console.WriteLine();
Console.WriteLine($"You have {levelUpPoints} points left!");

fighterHp = fighterMaxHp;

while(fighterHp > 0 && GoroHp > 0)
{
    Console.WriteLine("Press 1 to attack");

    int attack = int.Parse(Console.ReadLine());

    if (attack == 1)
    {
        GoroHp -= fighterDmg;

        if (GoroHp < 0)
        {
            GoroHp = 0;
        }

        Console.WriteLine();
        Console.WriteLine($"You attacked {Goro}!");
        Console.WriteLine($"Scorpion HP: {GoroHp}");

        if (GoroHp > 0)
        {
            fighterHp -= GoroDmg;

            if (fighterHp < 0)
            {
                fighterHp = 0;
                levelUpPoints += levelUpPointsGoro;
            }

            Console.WriteLine();
            Console.WriteLine($"{Goro} attacked you!");
            Console.WriteLine($"Your HP: {fighterHp}");
        }
    }
}
