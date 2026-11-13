using UnityEngine;
public class ObjectiveManager : MonoBehaviour
{
    public int totalObjectives = 1;
    public int completedObjectives = 0;
    public void CompleteObjective()
    {
        completedObjectives++;
        Debug.Log("Objective complete: " + completedObjectives + "/" + totalObjectives);
        if (completedObjectives >= totalObjectives)
        {
            Debug.Log("All objectives done");
        }
    }
}