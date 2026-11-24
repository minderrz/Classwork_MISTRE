using UnityEngine;


public class Classwork_Arrays_Foreach : MonoBehaviour
{
    void Start()
    {
        // L9 - Arrays & foreach (In-Class Classwork)
// Work through the TODOs in order. Attach this to an empty GameObject and press Play to test.
// Directions:
//   Section A - read the code and write your predicted answer, then test it.
//   Section B - write the code for each task.
//   Section C - solve each mini-interview problem (the approach is up to you).
        // For Section A, use this array:
        //int[] loot = { 5, 10, 15, 20 };

        // ============================================================
        // SECTION A: Trace & Predict (predict, then test)
        // ============================================================
        // A1. loot[0]
        // Answer: <5>
        //
        // A2. loot[3]
        // Answer: <20>
        //
        // A3. loot.Length
        // Answer: <4>
        //
        // A4. loot[loot.Length - 1]
        // Answer: <{3}>
        //
        // A5. loot[4]        (valid, or ERROR?)
        // Answer: <Error>
        //
        // A6. loot[-1]       (valid, or ERROR?)
        // Answer: <ERROR>
        //
        // A7. What does this print?
        //     foreach (int g in loot)
        //     {
        //         Debug.Log(g);
        //     }
        // Answer: <5, 10, 15, 20>
        //
        // A8. What does this print?
        //     for (int i = 0; i < 2; i++)
        //     {
        //         Debug.Log(loot[i]);
        //     }
        // Answer: <5, 10>

        // ============================================================
        // SECTION B: Application (write the code)
        // ============================================================
        // B1. Declare three arrays (write the full lines):
        //     a) three room names as strings: "Hall", "Vault", "Cell"
        string[] roomName =
        {
            "Hall",
            "Vault",
            "Cell"
        };
        //     b) four potion counts as ints: 2, 4, 6, 8
        int[] pointCount = { 2, 4, 6, 8};
        //     c) an empty array that holds 5 ints (all start at 0)
        int[] array = new int[5];
        //
        // B2. TOTAL LOOT: add up every value in the loot array above and print
        //     the total.
        int totalLoot = 0;
        int[] loot = { 5, 10, 15, 20 };
       
        foreach (int item in loot)
        {
            totalLoot += item;
        }

        Debug.Log(totalLoot);
        //
        // B3. INVENTORY LIST: given a string[] of items, print each item together
        //     with its index, like "0: torch".
        string[] items =
        {
            "torch",
            "sword",
            "boots"
        };
        for (int i = 0; i <items.Length; i++)
        {
            Debug.Log(i + ": " + items[i]);
        }
        //
        // B4. UPGRADE A SLOT: change the third item of an int[] to a new value,
        //     then print the whole array.
        int[] slot = { 6, 4 , 11, 12};
        slot[2] = 10;

        foreach (int item in slot)
        {
            Debug.Log(item);
        }
        // ============================================================
        // SECTION C: Mini-Interview (write the code)
        // ============================================================
        // C1. STRONGEST ENEMY: given int[] enemyHealth, find and print the
        //     largest value (don't use a built-in Max).
        int [] enemyHealth = {10, 20, 40, 60, 25 };

        int largest = enemyHealth[0];

        for (int i = 0; i < enemyHealth.Length; i++)
        {
            if (enemyHealth[i] > largest)
            {
                largest = enemyHealth[i];
            }
        }
        // C2. COUNT THE POTIONS: given a string[] of items and a target word
        //     (say "potion"), print how many times the target appears.
        string[] item ={"potion","torch", "potion", "stick", "potion"};

        int count = 0;

        foreach (string item in items)
        {
            if (item == "potion")
            {
                count++;
            }
        }
        Debug.Log(count);
        // C3. REVERSE ROLL CALL: given a string[] of party members, print the
        //     names from last to first.
        string [] party = {"Lara", "Link", "Cloud", "Mario"};
        for (int i = party.Length -1; i>= 0; i--)
        {
            Debug.Log(party[i]);
        }
        // C4. SURVIVORS: given int[] enemyHealth, print how many enemies are
        //     still alive (health above 0).
        int[] enemyHealth = { 30, 4, 25, 0, 0};

        int survivors = 0;

        foreach (int health in enemyHealth)
        {
            if (health > 0)
            {
                survivors++;
            }
           
        }

         Debug.Log(survivors);
        // C5. SORT THE LOOT: given an int[] of values in any order, rearrange
        //     them so they run from smallest to largest, then print them in order.
        
        // C6. FIND IN THE SORTED LOOT: using the now-sorted values from C5, look
        //     for a particular value and print whether it is in the list and, if
        //     so, at what index.
        //
        // C7. PALINDROME WORD: given a word (say "level"), print whether it reads
        //     the same forwards and backwards.
        string word ="level";

        bool isPalindrome = true;

        for (int i = 0; i < word.Length / 2; i++)
        {
            if (word[i] != word[word.Length - 1 -i])
            {
                isPalindrome = false;
                break;
            }
        }
        Debug.Log(isPalindrome);
    }
}
