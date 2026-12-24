using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public static class LootCasePrefabSetup
{
    private const string PrefabPath = "Assets/Prefabs/Mission/OptionalLootCase.prefab";

    [MenuItem("Tools/Stealth Heist/Create Loot Case Prefab")]
    public static void Create()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode before creating the loot-case prefab.");
            return;
        }
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing != null)
        {
            Selection.activeObject = existing;
            EditorGUIUtility.PingObject(existing);
            return;
        }

        int layer = LayerMask.NameToLayer("Interactable");
        if (layer < 0)
            throw new InvalidOperationException("The Interactable layer is missing from Project Settings.");
        Material metal = Material("Assets/Materials/M_Metal_Panel.mat");
        Material gold = Material("Assets/Materials/M_CoinGold.mat");
        Material lining = Material("Assets/Materials/M_Wall_Dark.mat");
        var root = new GameObject("Optional Loot Case");
        try
        {
            root.layer = layer;
            root.tag = "Interactable";
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.65f, 0f);
            collider.size = new Vector3(1.2f, 1.3f, 0.8f);
            collider.isTrigger = false;
            var loot = root.AddComponent<LootCase>();
            Part(root.transform, "Case Body", new Vector3(0f, 0.4f, 0f), new Vector3(1.2f, 0.8f, 0.8f), metal, layer);

            var filled = new GameObject("Filled Visual");
            filled.transform.SetParent(root.transform, false);
            filled.layer = layer;
            Part(filled.transform, "Closed Lid", new Vector3(0f, 0.88f, 0f), new Vector3(1.2f, 0.16f, 0.8f), metal, layer);
            Part(filled.transform, "Gold Collection", new Vector3(0f, 1.05f, 0f), new Vector3(0.38f, 0.18f, 0.3f), gold, layer);

            var empty = new GameObject("Empty Visual");
            empty.transform.SetParent(root.transform, false);
            empty.layer = layer;
            Part(empty.transform, "Empty Tray", new Vector3(0f, 0.82f, 0f), new Vector3(1.08f, 0.04f, 0.68f), lining, layer);
            var lid = Part(empty.transform, "Open Lid", new Vector3(0f, 1.1f, 0.34f), new Vector3(1.2f, 0.16f, 0.8f), metal, layer);
            lid.transform.localRotation = Quaternion.Euler(-65f, 0f, 0f);
            empty.SetActive(false);

            var settings = new SerializedObject(loot);
            settings.FindProperty("filledVisual").objectReferenceValue = filled;
            settings.FindProperty("emptyVisual").objectReferenceValue = empty;
            settings.ApplyModifiedPropertiesWithoutUndo();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            if (prefab == null)
                throw new InvalidOperationException("Could not save the loot-case prefab.");
            Selection.activeObject = prefab;
            Debug.Log("Loot-case prefab ready. Set a unique Case Id, Loot Value, and Premium flag on each placed instance.");
        }
        finally
        {
            Object.DestroyImmediate(root);
        }
    }

    private static Material Material(string path)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
            throw new InvalidOperationException("Required case material is missing: " + path);
        return material;
    }

    private static GameObject Part(Transform parent, string name, Vector3 position, Vector3 size, Material material, int layer)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.layer = layer;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        part.GetComponent<Renderer>().sharedMaterial = material;
        return part;
    }
}
