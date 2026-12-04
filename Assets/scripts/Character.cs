using UnityEngine;

public class Character
{
    public string name;
    public int exp = 0;

    public Character()
    {
        name = "Jiro";
        exp = 1500;
    }

    public Character(string name)
    {
        this.name = name;
    }

    public Character(string name, int exp)
    {
        this.name = name;
        this.exp = exp;
    }

    public virtual void PrintStatsInfo()
    {
        Debug.LogFormat("Character: {0} - {1} EXP", name, exp);
    }
}