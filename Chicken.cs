using UnityEngine;

public class Chicken : Animal
{
    public override void MakeSound()
    {
        Debug.Log($"{Name} says Ekk!");
    }
    public override void Feed(string foodType, int amount)
    {
        base.Feed(foodType, amount);

        if (foodType == "Seed")
        {
            Happiness += 20;       
            Debug.Log($"{Name} slept and feels a little hungry, but very happy!");
        }
        GetStatus();
    }
}
