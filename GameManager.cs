using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Animal Chicken;
    public Animal Cow;
    public Animal Pig;

    [SerializeField] private List<Animal> farmAnimals = new List<Animal>();

    void Start()
    {
        Debug.Log("*** Welcome to Happy Farm Sim ***");

        if (Chicken != null)
        {
            Chicken.Name = "Chicky";
            Chicken.Hunger = 10;
            Chicken.Happiness = 10;
            farmAnimals.Add(Chicken);
        }

        if (Cow != null)
        {
            Cow.Name = "Milky";
            Cow.Hunger = 20;
            Cow.Happiness = 20;
            farmAnimals.Add(Cow);
        }

        if (Pig != null)
        {
            Pig.Name = "Piggy";
            Pig.Hunger = 15;
            Pig.Happiness = 5;
            farmAnimals.Add(Pig);
        }

        Debug.Log($"There are {farmAnimals.Count} animals living in the Happy Farm");

        foreach (var animal in farmAnimals)
        {
            animal.GetStatus();
            animal.MakeSound();
            animal.Feed(5);
            if (animal is Chicken)
            {
                animal.Feed("Seed", 3); 
            }
            else if (animal is Cow)
            {
                animal.Feed("Hay", 5);
            }
            else if (animal is Pig)
            {
                animal.Feed("Vegetable", 3);
            }
        }
    }
}
   
