using System;
					
public class Program
{
public static string userInput = "default";
static Dictionary<string, int> myInventory = new Dictionary<string, int>();

static bool dictionaryRunBool;
	public static void Main()
	{
        

        while (dictionaryRunBool = true){
		Console.WriteLine("Do you want to add an item?");
        userInput = Console.ReadLine();
        userInput = userInput.Trim().ToLower();
        if (userInput == "yes")
            {
                Console.WriteLine("Enter item");
                userInput = Console.ReadLine();
                
                // Process the item name and quantity
                string[] parts = userInput.Split(',');
                if (parts.Length >= 2)
                { //we use the 0 index, the string part of this which is first, and parse
                    string itemName = parts[0].Trim();
                    if (int.TryParse(parts[1].Trim(), out int quantity))
                    {
                        // Only add the item name if there isn't one already, then
                        //add the quantity given either way
                        if (myInventory.ContainsKey(itemName))
                        {
                            myInventory[itemName] += quantity;
                        }
                        else
                        {
                            myInventory[itemName] = quantity;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid quantity. Please use format: item name, quantity");
                    }
                }

                else
                {
                    Console.WriteLine("Invalid format. Please use: item name, quantity");
                }
            }

        else if(userInput == "no") 
        {
            Console.WriteLine("Here's a quick look at all your items. ");
            menuExit();
            break;
            }

        else
            {
            Console.WriteLine("Well you should still take a quick look at all your items before you go. ");
            menuExit();
            break;
            }
            
             }//end while loop


	} // end Main method

    public static void menuExit()
    {
        foreach(var item in myInventory)
        Console.WriteLine($"[{item.Key}, {item.Value}]");
        dictionaryRunBool = false;
    }
}