using UnityEngine;

public class Cow : Animal
{
    public override void MakeSound()
    {
        Debug.Log($"{Name} says Moo!");
    }
    public override void Feed(string foodType, int amount)
    {
        base.Feed(foodType, amount);

        if (foodType == "Hay")
        {
            Happiness += 20;
            Debug.Log($"{Name} gives a loud MooMooMoo! Current Happiness: {Happiness}");
        }
        GetStatus(); 
    }
}
