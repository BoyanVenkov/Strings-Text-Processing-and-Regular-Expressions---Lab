string input = Console.ReadLine();

while (input != "end")
{
    string reversed = new string (input.Reverse().ToArray());

    Console.WriteLine($"{input} = {reversed}");
    input = Console.ReadLine();
}