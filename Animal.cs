using UnityEngine;

public abstract class Animal : MonoBehaviour
{
    public string Name;
    public int Hunger;
    public int Happiness;

    public abstract void MakeSound();

    public virtual void Feed(int amount)
    {
        AdjustHunger(amount);
        Debug.Log($"{Name} was fed {amount} units of food.");
    }

    public virtual void Feed(string foodType, int amount)
    {
        AdjustHunger(amount);
        Debug.Log($"{Name} was fed {amount} units of {foodType}.");
    }

    protected void AdjustHunger(int amount)
    {
        Hunger -= amount;
        if (Hunger < 0) Hunger = 0;
    }

    public void GetStatus()
    {
        Debug.Log($"{Name} -> Hunger: {Hunger} | Happiness: {Happiness}");
    }
}
