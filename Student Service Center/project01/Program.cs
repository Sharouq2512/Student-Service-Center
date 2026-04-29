namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> students = new Dictionary<int, string>();
            Queue<int> serviceQueue = new Queue<int>();
            Stack<int> servedStack = new Stack<int>();

            int choice;

            do
            {
                Console.WriteLine("\n--- Student Service Center ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Remove Student");
                Console.WriteLine("4. Show All Students");
                Console.WriteLine("5. Join Service Queue");
                Console.WriteLine("6. Serve Next Student");
                Console.WriteLine("7. Undo Last Service");
                Console.WriteLine("8. Show Queue");
                Console.WriteLine("9. Exit");
                Console.WriteLine("=================================");
                Console.Write("Enter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    // Add Student
                    case 1:
                        Console.Write("Enter Student ID: ");
                        int addId = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(addId))
                        {
                            Console.WriteLine("Student ID already exists.");
                        }
                        else
                        {
                            Console.Write("Enter Student Name: ");
                            string name = Console.ReadLine();
                            students.Add(addId, name);
                            Console.WriteLine("Student added successfully.");
                        }
                        break;

                    // Update Student

                    case 2: 
                        Console.Write("Enter Student ID to update: ");
                        int updateId = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(updateId))
                        {
                            Console.Write("Enter new name: ");
                            students[updateId] = Console.ReadLine();
                            Console.WriteLine("Student updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;


                    // Remove Student
                    case 3: 
                        Console.Write("Enter Student ID to remove: ");
                        int removeId = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(removeId))
                        {
                            students.Remove(removeId);
                            Console.WriteLine("Student removed.");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                    // Show All Students

                    case 4:
                        
                            Console.WriteLine("\nStudent List:");
                            foreach (var student in students)
                            {
                                Console.WriteLine($"{student.Key} : {student.Value}");
                            }
                        
                        break;

                    // Join Queue
                    case 5: 
                        Console.Write("Enter Student ID to join queue: ");
                        int queueId = Convert.ToInt32(Console.ReadLine());

                        if (students.ContainsKey(queueId))
                        {
                            serviceQueue.Enqueue(queueId);
                            Console.WriteLine($"{students[queueId]} added to queue.");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                    case 6: // Serve Next Student
                        if (serviceQueue.Count == 0)
                        {
                            Console.WriteLine("No students in queue.");
                        }
                        else
                        {
                            int servedId = serviceQueue.Dequeue();
                            servedStack.Push(servedId);
                            Console.WriteLine($"Serving: {students[servedId]}");
                        }
                        break;

                    case 7: // Undo Last Service
                        if (servedStack.Count == 0)
                        {
                            Console.WriteLine("No service to undo.");
                        }
                        else
                        {
                            int undoId = servedStack.Pop();
                            serviceQueue.Enqueue(undoId);
                            Console.WriteLine($"{students[undoId]} returned to queue.");
                        }
                        break;

                    case 8: // Show Queue
                        if (serviceQueue.Count == 0)
                        {
                            Console.WriteLine("Queue is empty.");
                        }
                        else
                        {
                            Console.WriteLine("\nStudents in Queue:");
                            foreach (int id in serviceQueue)
                            {
                                Console.WriteLine($"{id} : {students[id]}");
                            }

                            Console.WriteLine($"\nNext student: {students[serviceQueue.Peek()]}");
                        }
                        break;

                    case 9:
                        Console.WriteLine("Exit");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 9);


        }
    }
}
