using System;
using System.Collections.Generic;

namespace rumi
{
    class Program
    {
        static void Main(string[] args)
        {
            EventManager manager = new EventManager();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n--- UNIVERSITY EVENTS MANAGEMENT ---");
                Console.WriteLine("1. Add new event");
                Console.WriteLine("2. Show all events");
                Console.WriteLine("3. Find event by ID");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        HandleAddEvent(manager);
                        break;
                    case "2":
                        HandleListEvents(manager);
                        break;
                    case "3":
                        HandleFindEvent(manager);
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please enter a number between 1 and 4.");
                        break;
                }
            }
        }

        static void HandleAddEvent(EventManager manager)
        {
            try
            {
                Console.Write("Enter event name: ");
                string name = Console.ReadLine();

                Console.Write("Enter event date (e.g., 2026-12-25 14:30): ");
                DateTime date = DateTime.Parse(Console.ReadLine());

                Console.Write("Enter max participants: ");
                int maxParticipants = int.Parse(Console.ReadLine());

                manager.AddEvent(name, date, maxParticipants);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Success: Event added!");
                Logger.Log("Add Event", "Success");
            }
            catch (InvalidEventException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Validation Error: {ex.Message}");
                Logger.Log("Add Event", "Error", ex.Message);
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Format Error: Date or participant count is not in a valid format!");
                Logger.Log("Add Event", "Error", "Invalid input format");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Logger.Log("Add Event", "Error", ex.Message);
            }
            finally
            {
                Console.ResetColor();
                Console.WriteLine("Operation completed.");
            }
        }

        static void HandleListEvents(EventManager manager)
        {
            try
            {
                List<Event> events = manager.GetAllEvents();
                if (events.Count == 0)
                {
                    Console.WriteLine("There are currently no events.");
                }
                else
                {
                    Console.WriteLine("\n--- Events List ---");
                    foreach (var ev in events)
                    {
                        Console.WriteLine(ev.ToString());
                    }
                }
                Logger.Log("List Events", "Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Logger.Log("List Events", "Error", ex.Message);
            }
            finally
            {
                Console.WriteLine("Listing operation finished.");
            }
        }

        static void HandleFindEvent(EventManager manager)
        {
            try
            {
                Console.Write("Enter event ID to search: ");
                int id = int.Parse(Console.ReadLine());

                Event ev = manager.FindEventById(id);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Event found: " + ev.ToString());
                Logger.Log("Find Event", "Success");
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: ID must be a number!");
                Logger.Log("Find Event", "Error", "ID must be a number");
            }
            catch (KeyNotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}");
                Logger.Log("Find Event", "Error", "Event not found");
            }
            finally
            {
                Console.ResetColor();
                Console.WriteLine("Search operation completed.");
            }
        }
    }
}