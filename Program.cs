/*int attendance = 78;

if (attendance >= 75)
{
    Console.WriteLine("Eligible for exam");
}
else
{
    Console.WriteLine("Attendance shortage");
}

// Ternary shorthand
string status = (attendance >= 75) ? "Pass" : "Detained";

Console.WriteLine("You are " + status);
*/


// for and while loop 


/*for (int i = 1; i<=3; i++)
{
    Console.WriteLine($"Attempt[i]");
}

var battery = 10;
while (battery >0)
{
    Console.WriteLine("your battery percentage is (battery)");
    battery --;
}
*/



// foreach

/*
string[] squads = [ "Quantun Compilers", "stark stack", "binary marvels", "vibranium core"];
foreach(var squad in squads)
{
    Console.WriteLine(squad);
}

*/


// console i/o

Console.WriteLine("Enter your name ");
string ? name = Console.ReadLine();

Console.Write(" enter your birth yaer ");
int.TryParse(Console.ReadLine(), out int birthyear);

// string operation 
Console.WriteLine($"hi {name}you are roughly {2026 - birthyear} years old");