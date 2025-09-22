using UnityEngine;

public class Pig : Animal
{
    public override void MakeSound()
    {
        Debug.Log($"{Name} says Oink!");
    }
    public override void Feed(string foodType, int amount)
    {
        base.Feed(foodType, amount);

        if (foodType == "Vegetable")
        {
            Happiness += 20;
            Debug.Log($"{Name} very happy!");
        }
        GetStatus();
    }
}