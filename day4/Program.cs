/*class Character {
    public virtual void Attack () { Console.WriteLine("character attack");
    }
}

interface Iflyable { void Fly();
}

class Warrior : Character, Iflyable {
    public override void Attack () { Console.WriteLine ( "character attack from sword"); }
    public void Fly() { Console.WriteLine ( " warrior cannnot fly");
    }
}
class Mage : Character {
    public override void Attack() { Console.WriteLine ( " mage attack by magic");
    }
}

class Dragon : Iflyable {
    public void Fly() { Console.WriteLine ( " dragon can fly");
    }
}
class Dog : Iflyable {
    public void Fly() { Console.WriteLine ( " dog cannot fly");
    }
}
class Program {
    static void Main ()
    {
        Warrior warrior = new Warrior();
        Mage mage = new Mage();
        warrior.Attack();
        warrior.Fly();
        mage.Attack();

        Dragon dragon = new Dragon();
        Dog dog = new Dog();
        dragon.Fly();
        dog.Fly();
    }
}





int [] marks = new int [4];

marks[0] =60;
marks[1] =70;
marks[2] =80;
marks[3] =90;

Console.WriteLine( $" total students : {marks.Length}");



int[] prices = { 450, 120, 890, 300};

Array.Sort(prices);
foreach (int price in prices) {
    Console.Write($"{price}, ");
}
Console.WriteLine($"the highest price is {prices[3]}");
*/



var studentScores = new Dictionary<string, int> {
    {"Aarav", 88},
    {"Priya", 94},
    {"Aarav3", 90}
};
foreach( var entry in studentScores) {
    Console.WriteLine($"{entry.Key} : {entry.Value}");
}

Console.WriteLine("hello");







