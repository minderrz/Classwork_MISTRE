using UnityEngine;

public class Classwork_Methods_II : MonoBehaviour
{
   
 
    void Start()
    {
        // A1. Local variable or FIELD? (depends on WHERE it is declared)
        //     1. int health = 100;  declared at the top of the class
        //     Answer: <FIELD>
        //     2. int blow = 5;      declared inside a method
        //     Answer: <LOCAL>
        //     3. a method's parameter
        //     Answer: <LOCAL>
        //     4. a variable declared inside a for loop
        //     Answer: <LOCAL>

        // A2. Can this code SEE the variable? (yes / no)
        //     5. void A() { int x = 1; }   ... can B() read x?
        //     Answer: <No>
        //     6. a FIELD named gold        ... can every method read gold?
        //     Answer: <Yes>
        //     7. int y declared inside an if block ... can you use y after the if?
        //     Answer: <no>

        // A3. Overload or NOT? (can these two methods coexist? yes / no)
        //     8.  void Go()           and  void Go(int n)
        //     Answer: <overload>
        //     9.  int Add(int a)      and  int Add(int b)      (same parameter list)
        //     Answer: <NOT>
        //     10. void Log(string s)  and  void Log(int n)
        //     Answer: <overload>

        // A4. What does each call do?  (given:  void Heal(int amount = 10) )
        //     11. Heal();
        //     Answer: <(Uses default value of 10)>
        //     12. Heal(25);
        //     Answer: <Passes 25 as the value, overrides 10>

        // A5. PASS-BY-VALUE - predict what prints:
        //     13. void Bump(int n)
        //         {
        //             n = n + 1;
        //         }
        //         int score = 5;
        //         Bump(score);
        //         Debug.Log(score);
        //     Answer: <5>

        // A6. Fix the bug, then write the corrected version:
        //     14. void Mix(int a = 1, int b)        // optional before required
        //         void Mix(int b, int a = 1)        // required must come first
        //     15. void Dash() and void Dash()       // these two can't coexist - why?
        //          void Dash ()                     // Two methods that are exatcly the same cannot coexist because it wouldn't call anything
        //     16. Jump(2);                          // but only  void Jump()  exists
        //          void Jump(int n)                 // It needs an integer parameter

        // A7. Write these methods (add them below Start):
        //     17. Two overloads of Greet: Greet() prints "Hello, traveler!", and
        //         Greet(string name) prints "Hello, <name>!".
        //     18. void AddCoins(int amount = 5) so callers can add 5 by default or
        //         pass their own amount. Keep a running total in a FIELD.
        //     19. int Power(int baseNum, int times = 2) that multiplies baseNum by
        //         itself 'times' times (so by default it squares the number).
        //     20. Two overloads of Area: Area(int side) for a square and
        //         Area(int width, int height) for a rectangle.

        // A8. SCOPE TRACE - answer in a comment:
        //     21. A FIELD at the top of the class:  int total = 0;
        //         and inside a method:              void Reset() { int total = 100; }
        //         After calling Reset(), what is the class's total? Why?
        //     Answer: <YOUR ANSWER HERE>

    }

    // Write your methods for tasks 17-20 here.
        int totalCoins = 0;

    void Greet()
    {
        Debug.Log("Hello, traveler!");
    }

    void Greet(string name)
    {
        Debug.Log("Hello, " + name + "!");
    }

    void AddCoins(int amount = 5)
    {
        totalCoins += amount;
        Debug.Log(totalCoins);
    }

    int Power(int baseNum, int times = 2)
    {
        int result = 1;

        for (int i =0; i < times; i++)
        {
            result *= baseNum;
        }
        return result;
    }

    int Area(int side)
    {
        return side * side;
    }

    int Area(int width, int height)
    {
        return width * height;
    }
}


    // Update is called once per frame

