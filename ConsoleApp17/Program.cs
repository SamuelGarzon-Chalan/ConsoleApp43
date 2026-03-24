using System;

class Program
{
    static void Main(string[] args)
    {
        Random rand = new Random();
        int treasureRoom = rand.Next(1, 11);

        int roomsSearched = 0;

        for (int room = 1; room <= 10; room++)
        {
            Console.WriteLine($"Searching room {room}");
            roomsSearched++;

            if (room == treasureRoom)
            {
                Console.WriteLine("Treasure found!");
                break;
            }
        }

        Console.WriteLine($"Rooms searched: {roomsSearched}");
    }
}