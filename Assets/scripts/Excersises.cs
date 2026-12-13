using System.Collections.Generic;
using UnityEngine;

public class Exercises : MonoBehaviour
{
    public int Myage = 2;
    public string Myname = "john";
    public List<string> Inventory = new List<string>() {
            "Sword",
            "Shield",
            "Potion",
            "Map"
        };
    public int PlayerGold = 100;
    Dictionary<string, int> Prices = new Dictionary<string, int>()
        {
            { "Potion", 25},
            { "Sword", 120},
            { "Shield", 80},
            { "Map", 15 }

        };

    void Start()
    {
        Debug.LogFormat("Hello {0}. You are {1} Years old", Myname, Myage);
        Debug.LogFormat("Hello {0}", Myname);

        int char1level = GenerateCharacter("The Dude", 10);
        int char2level = GenerateCharacter("walter sobchak", 25);

        Debug.LogFormat("Char 1 new level is {0}. Char 2 new level is {1}.", char1level, char2level);
        TestMethod(GenerateCharacter("Donnie", -8));

        Exercise11();
        Exercise12();
    }

    // GenerateCharacter
    public int GenerateCharacter(string name, int level)
    {
        Debug.LogFormat("Hello how are you: {0}. Your level is: {1}",
            name, level);
        return level += 5;
    }

    public void TestMethod(int input)
    {
        Debug.LogFormat("TestMethod: {0} ", input);
    }

    public void Exercise11()
    {
        Debug.Log(Inventory.Count);

        Inventory.Add("Map");
        Debug.Log(Inventory.Count);

        Inventory.Insert(0, "Torch");
        Debug.Log(Inventory.Count);

        Inventory.Remove("Potion");
        Debug.Log(Inventory.Count);

        Inventory.RemoveAt(1);
        Debug.Log(Inventory.Count);

        Debug.Log(Inventory[0]);
        Debug.Log(Inventory[1]);
        Debug.Log(Inventory[2]);
    }

    public void Exercise12()
    {
        Debug.Log(Prices["Sword"]);
        BuyItem("Potion");
        BuyItem("Sword");
        BuyItem("Shield");

        ListAffordableItems();
    }
    public void BuyItem(string item)
    {
        if (!Prices.ContainsKey(item))
        {
            Debug.LogFormat("Item Wasnt Sold");
            return;
        }
        int price = Prices[item];

        if (PlayerGold >= price)
        {
            PlayerGold = PlayerGold - price;
            Debug.LogFormat("Bought " + item + ". Gold left: " + PlayerGold);

        }
        else
        {
            Debug.LogFormat("Cannot Afford " + item);
        }
    }

    public void ListAffordableItems()
    {
        foreach (KeyValuePair<string, int> pair in Prices)
        {
            if (pair.Value <= PlayerGold)
            {
                Debug.LogFormat("You can Afford {0} ({1} Gold", pair.Key, pair.Value);
            }
        }
    }
}



