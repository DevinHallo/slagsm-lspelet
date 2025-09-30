bool playagain = true;
while (playagain == true)
{

    int heroHp = 100;
    int villainHp = 100;

    string heroName = "\x1b[33mBatman\x1b[0m";
    string villainName = "\x1b[32mJoker\x1b[0m";
    playagain = false;

    while (heroHp > 0 && villainHp > 0)
    {

        Console.WriteLine("________--< NY RUNDA >--________");
        Console.WriteLine($"{heroName}: {heroHp} {villainName}: {villainHp}\n");
        int HeroDmg = Random.Shared.Next(20);
        int VillainDmg = Random.Shared.Next(20);
        villainHp -= HeroDmg;
        heroHp -= VillainDmg;
        Console.ReadLine();
    }

    if (heroHp <= 0 && villainHp <= 0)
    {
        Console.WriteLine("________--< OAVGJORT >--________");
    }

    else if (villainHp <= 0)
    {
        Console.WriteLine("________--< VINNARE BATMAN >--________");
    }

    else if (heroHp <= 0)
    {
        Console.WriteLine("________--< VINNARE JOKER >--________");
    }

    Console.ReadLine();
    Console.WriteLine("Vill du spela igen?");
    string rep = Console.ReadLine().ToLower();
    while (rep != "ja" && rep != "nej") {
        Console.WriteLine("Spela igen? Ja eller Nej?");
        rep = Console.ReadLine();
    }

    if (rep == "ja") {
        playagain = true;
    }
}
;