using System;
using System.Numerics;
using System.Reflection;
using System.Xml.Serialization;

class Program
{
    static void Main()
    {
        int count = 0;
        string input;
        string name;    
        string age;
        string number;
        string[] names = new string[count];
        int[] ages = new int[count];
        long[] numbers = new long[count];
        int[] id = new int[0];
        int edit = 0;
        string enter;
        do
        {
            Console.WriteLine("\n1.Input Information");
            Console.WriteLine("2.Show Information");
            Console.WriteLine("3.Search Information");
            Console.WriteLine("4.Delete Information");
            Console.WriteLine("5.Edit Information");
            Console.WriteLine("0.Exit");
            Console.WriteLine("-------------------------------------------------------------");
            Console.Write("Tap Any Number to Execute: ");

            input = Console.ReadLine(); Console.WriteLine();

            switch (input)
            {

                case "1" :
                    
                    //Input Name
                    
                    do
                    {
                        Console.Write("Input Your Name: ");
                        name = Console.ReadLine().ToUpper();
                        
                        if (!string.IsNullOrWhiteSpace(name) && name.All(char.IsLetter))
                        {
                            int name2 = Array.IndexOf(names,name);//return -1 if name not match with names
                            if (name2 < 0)
                            {
                                if (name.Length < 26)
                                {
                                    Array.Resize(ref names, count + 1);
                                    names[count] = name;
                                }
                                else
                                {
                                    Console.WriteLine($"\nInvalid ! Your Name : {name} must around 25 characters\n");
                                    continue;
                                }
                            }
                            else
                            {
                                Console.WriteLine($"The Name {name} is taken");
                                continue;
                            }
                            
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid Character\n");
                            continue;
                        }
                        break;
                    }while(true); //while (string.IsNullOrWhiteSpace(name) || !name.All(char.IsLetter));
                    
                    //Input Age

                    do {
                        Console.Write("\nInput Your Age: ");
                        age = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(age))
                        {
                            if (age.Length < 3) {
                                Array.Resize(ref ages, count + 1);
                                ages[count] = Convert.ToInt32(age);
                            }
                            else
                            {
                                Console.WriteLine($"\nInvalid ! Your age : {age} must be only 2 Number ");
                                continue;
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid Character");
                            continue;
                        }
                        break ;
                    }while(true); //while (string.IsNullOrWhiteSpace(age) || !age.All(char.IsDigit));

                    //Input Number

                    do
                    {
                        Console.Write("\nInput Your Number: ");
                        number = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(number) && number.All(char.IsDigit))
                        {
                            int number2 = Array.IndexOf(numbers, number);
                            if (number2 < 0)
                            {
                                if (number.Length >= 8 && number.Length < 11)// 8 9 10
                                {
                                    Array.Resize(ref numbers, count + 1);
                                    numbers[count] = Convert.ToInt64(number);
                                }
                                else
                                {
                                    Console.WriteLine("\nPlease Input At least 8 - 10 Numbers");
                                    continue;
                                }
                            }
                            else
                            {
                                Console.WriteLine($"The Number {number} is taken");
                                continue;
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid Character\n");
                            continue;
                        }                        
                        break;
                    } while (true); //while ((string.IsNullOrWhiteSpace(number) || !number.All(char.IsDigit)) && (number.Length<=8 && number.Length>=10));
                    
                    Console.WriteLine("\nComplete!!"); 

                    Array.Resize(ref id, count + 1);
                    id[count] = count + 1;
                    count++;
                    break;

                case "2":

                    Console.WriteLine($"\nShow {count} Information\n");
                    Console.WriteLine($"{"NO.",-4} {"Name",-15} {"Age",-5} {"Number",-8}");
                    Console.WriteLine("-------------------------------------------------------------");
                    for (int x = 0 ;  x < count; x++)
                    {
                        Console.WriteLine($"{ $"{x+1}.",-4} {names[x],-15} {ages[x],-5} 0{numbers[x],-8}");                        
                    }
                    Console.WriteLine("-------------------------------------------------------------");
                    break;

                case "3":

                    if (count > 0)
                    {

                        Console.Write("Input your name or ID to Search : ");
                        string search = Console.ReadLine().ToUpper();
                        
                        //Search with name

                        if (!string.IsNullOrEmpty(search) && search.All(char.IsLetter))
                        {
                            int indexname = Array.IndexOf(names, search);// if names match with search = 1; if not = 0
                            if (indexname >= 0)
                            {
                                Console.WriteLine($"\nName {search} has found");
                                Console.WriteLine($"\n{"NO.",-4} {"Name",-15} {"Age",-5} {"Number",-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                                Console.WriteLine($"{$"{indexname+1}.",-4} {names[indexname],-15} {ages[indexname],-5} 0{numbers[indexname],-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                            }
                            else
                            {
                                Console.WriteLine($"Name {search} has not found");
                            }
                        }

                        //Search with ID

                        if(!string.IsNullOrEmpty(search) && search.All(char.IsDigit))
                        {
                            int searchid = Convert.ToInt32(search);
                            int indexid = Array.IndexOf(id, searchid);// if names match with search = 1; if not = 0
                            if (indexid >= 0)
                            {
                                Console.WriteLine($"\nID {searchid} has found");
                                Console.WriteLine($"\n{"NO.",-4} {"Name",-15} {"Age",-5} {"Number",-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                                Console.WriteLine($"{$"{indexid + 1}.",-4} {names[indexid],-15} {ages[indexid],-5} 0{numbers[indexid],-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                            }
                            else
                            {
                                Console.WriteLine($"ID {search} has not found");
                            }
                        }   
                    }
                    else
                    {
                        Console.WriteLine("No Information to Search");
                        continue;
                    }
                    break;

                case "4":

                    if (count > 0) {
                        Console.WriteLine($"\n{"NO.",-4} {"Name",-15} {"Age",-5} {"Number",-8}");
                        Console.WriteLine("-------------------------------------------------------------");
                        for (int x = 0; x < count; x++)
                        {
                            Console.WriteLine($"{$"{x + 1}.",-4} {names[x],-15} {ages[x],-5} 0{numbers[x],-8}");
                        }
                        Console.WriteLine("-------------------------------------------------------------\n");
                       
                        Console.Write("Input your name or ID to Delete : ");
                        string delete = Console.ReadLine().ToUpper();
                        int deleteIndex = -1;
                        
                        //Delete by Name

                        if (!string.IsNullOrEmpty(delete) && delete.All(char.IsLetter)) 
                        { 
                            deleteIndex = Array.IndexOf(names, delete); //return 1 or 0 if id match delete if not return -1
                            if (deleteIndex > -1)
                            {
                                string deletedName = names[deleteIndex];
                                int deletedAge = ages[deleteIndex];
                                long deletedNumber = numbers[deleteIndex];
                                for (int i = deleteIndex; i < count - 1; i++)
                                {
                                    names[i] = names[i + 1];
                                    ages[i] = ages[i + 1];
                                    numbers[i] = numbers[i + 1];
                                    id[i] = id[i + 1];
                                }
                                
                                count--;
                                Array.Resize(ref names, count );
                                Array.Resize(ref ages, count );
                                Array.Resize(ref numbers, count  );
                                Array.Resize(ref id, count );
                                //count--;
                                Console.WriteLine($"\n\nName {delete} has found");
                                Console.WriteLine($"\n{"NO.",-4} {"Name",-15} {"Age",-5} {"Number",-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                                //Console.WriteLine($"{$"{deleteIndex + 1}.",-4} {names[deleteIndex],-15} {ages[deleteIndex],-5} 0{numbers[deleteIndex],-8}");
                                Console.WriteLine($"{$"{deleteIndex + 1}.",-4} {deletedName,-15} {deletedAge,-5} 0{deletedNumber,-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                                Console.WriteLine("\nDeleted successfully!");
                            }
                            else
                            {
                                Console.WriteLine($"Name {delete} has not found");
                            }   
                        }

                        //Delete by ID

                        if (!string.IsNullOrEmpty(delete) && delete.All(char.IsDigit))
                        {
                            int deleteid = Convert.ToInt32(delete);
                            deleteIndex = Array.IndexOf(id, deleteid);
                            if(deleteIndex >= 0)
                            {
                                string deletedName = names[deleteIndex];
                                int deletedAge = ages[deleteIndex];
                                long deletedNumber = numbers[deleteIndex];
                                for (int i = deleteIndex; i < count - 1; i++)
                                {
                                    names[i] = names[i + 1];
                                    ages[i] = ages[i + 1];
                                    numbers[i] = numbers[i + 1];
                                    id[i] = id[i + 1];
                                }
                                count--;
                                Array.Resize(ref names, count);
                                Array.Resize(ref ages, count);
                                Array.Resize(ref numbers, count);
                                Array.Resize(ref id, count);
                                
                                Console.WriteLine($"\nID {deleteid} has found");
                                Console.WriteLine($"\n{"NO.",-4}. {"Name",-15} {"Age",-5} {"Number",-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                                //Console.WriteLine($"{$"{deleteIndex + 1}.",-4} {names[deleteIndex],-15} {ages[deleteIndex],-5} 0{numbers[deleteIndex],-8}");
                                Console.WriteLine($"{$"{deleteIndex + 1}.",-4} {deletedName,-15} {deletedAge,-5} 0{deletedNumber,-8}");
                                Console.WriteLine("-------------------------------------------------------------");
                                Console.WriteLine("\nDeleted successfully!");
                            }
                            else
                            {
                                Console.WriteLine($"ID {deleteid} has not found");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("No Information to Delete");
                    }
                    break;

                case "5":
                    if (count > 0)
                    {
                        Console.WriteLine("Edit Information");
                        do
                        {                            
                            Console.WriteLine($"\n{"NO.",-4} {"Name",-15} {"Age",-5} {"Number",-8}");
                            Console.WriteLine("-------------------------------------------------------------");
                            for (int x = 0; x < count; x++)
                            {
                                Console.WriteLine($"{$"{x + 1}.",-4} {names[x],-15} {ages[x],-5} 0{numbers[x],-8}");
                            }
                            Console.WriteLine("-------------------------------------------------------------\n");
                            Console.Write("Enter ID to Edit Information or 0 to Exit: ");
                            enter = Console.ReadLine();

                            if (int.TryParse(enter, out edit))
                            {
                                if (edit > 0 && edit <= count)
                                {
                                    char choice;
                                    do 
                                    {
                                        Console.WriteLine("\nWhat do you want to Edit");
                                        Console.WriteLine("1.Name");
                                        Console.WriteLine("2.Age");
                                        Console.WriteLine("3.Number");
                                        Console.WriteLine("0.Return");
                                        Console.Write("\nEnter Choice: ");

                                        choice = Console.ReadKey().KeyChar;
                                        Console.WriteLine();
                                        if (char.IsDigit(choice))
                                        {
                                            switch (choice)
                                            {
                                                case '1':
                                                    Console.Write("\nEnter new Name: ");
                                                    names[edit - 1] = Console.ReadLine().ToUpper();
                                                    Console.WriteLine("\nName updated!");
                                                    break;
                                                case '2':
                                                    Console.Write("\nEnter new Age: ");
                                                    ages[edit - 1] = Convert.ToInt32(Console.ReadLine());
                                                    Console.WriteLine("\nAge updated!");
                                                    break;
                                                case '3':
                                                    Console.Write("\nEnter new Number: ");
                                                    numbers[edit - 1] = Convert.ToInt64(Console.ReadLine());
                                                    Console.WriteLine("\nNumber updated!");
                                                    break;
                                                default:
                                                    Console.WriteLine("\nInvalid ! Pls Enter from 1 - 3");
                                                    continue;                                                  
                                            }
                                            break;
                                        }
                                        else
                                        {
                                            continue;
                                        }
                                    } while (choice != '0');                                    
                                }
                                else
                                {
                                    Console.WriteLine($"\nYour Choice // {enter} // Is Invalid Pls try again");
                                    continue;
                                }
                            }
                            else
                            {
                                Console.WriteLine("\nInvalid! Pls Enter again");
                                continue;
                            }
                        } while (enter != "0");
                        Console.WriteLine("\nExit!!");
                    }
                    else
                    {
                        Console.WriteLine("No Information to Edit");
                    }
                    break;

                case "0": Console.WriteLine("Good Luck See You"); break;

                default:

                    if (!string.IsNullOrEmpty(input) || input.All(char.IsLetter))
                    {
                        Console.WriteLine("Invalid Input");
                    }
                    break;

            }
        } while (input !="0");
    }
}
