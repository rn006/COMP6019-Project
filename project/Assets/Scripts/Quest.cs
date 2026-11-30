using UnityEngine;

public class Quest
{
    public string title;
    public string desc;
    public bool completed;
    public int reward;

    public Quest(string title, string desc, int reward)
    {
        this.title = title;
        this.desc = desc;
        this.completed = false;
        this.reward = reward;
    }
    
}
