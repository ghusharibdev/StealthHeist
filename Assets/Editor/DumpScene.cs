using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class DumpScene
{
    [MenuItem("Tools/Dump Current Scene to Console")]
    static void Dump()
    {
        Debug.Log("=== SCENE: " + SceneManager.GetActiveScene().name + " ===");
        foreach (GameObject go in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            DumpGO(go, 0);
        }
        Debug.Log("=== END ===");
    }

    static void DumpGO(GameObject go, int depth)
    {
        string indent = new string(' ', depth * 2);
        string comps = "";
        foreach (Component c in go.GetComponents<Component>())
        {
            if (c != null) comps += c.GetType().Name + ", ";
        }
        Debug.Log(indent + go.name + " [" + comps + "]");
        foreach (Transform child in go.transform)
        {
            DumpGO(child.gameObject, depth + 1);
        }
    }
}