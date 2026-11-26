using UnityEngine;
using UnityEditor;
using System.Text;

public static class DumpAllData
{
    [MenuItem("Tools/Dump All Inspector Data")]
    public static void Dump()
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            string[] names = new string[] { "Guard", "DetectionManager", "UIManager", "Eve By J.Gonzales", "Main Camera", "SecurityCamera_MainHall", "Door_Exit", "Door_Vault", "PatrolWaypoint_1", "PatrolWaypoint_2", "PatrolWaypoint_3", "PatrolWaypoint_4", "HUD_Canvas", "PauseMenuController", "ObjectiveManager" };
            foreach (string n in names)
            {
                GameObject go = GameObject.Find(n);
                if (go == null)
                {
                    sb.AppendLine("MISSING: " + n);
                    continue;
                }
                sb.AppendLine("=== " + n + " ===");
                sb.AppendLine("Active: " + go.activeSelf);
                sb.AppendLine("Tag: " + go.tag + " Layer: " + go.layer);
                sb.AppendLine("Pos: " + go.transform.position + " Rot: " + go.transform.eulerAngles + " Scale: " + go.transform.localScale);
                foreach (Component c in go.GetComponents<Component>())
                {
                    if (c == null) continue;
                    sb.AppendLine("Component: " + c.GetType().Name);
                    try
                    {
                        SerializedObject so = new SerializedObject(c);
                        SerializedProperty p = so.GetIterator();
                        while (p.NextVisible(true))
                        {
                            string val = "";
                            try
                            {
                                switch (p.propertyType)
                                {
                                    case SerializedPropertyType.String: val = p.stringValue; break;
                                    case SerializedPropertyType.Integer: val = p.intValue.ToString(); break;
                                    case SerializedPropertyType.Float: val = p.floatValue.ToString(); break;
                                    case SerializedPropertyType.Boolean: val = p.boolValue.ToString(); break;
                                    case SerializedPropertyType.ObjectReference: val = p.objectReferenceValue != null ? p.objectReferenceValue.name : "null"; break;
                                    case SerializedPropertyType.Enum:
                                        if (p.enumNames != null && p.enumValueIndex >= 0 && p.enumValueIndex < p.enumNames.Length)
                                            val = p.enumNames[p.enumValueIndex];
                                        else
                                            val = "EnumIndex=" + p.enumValueIndex;
                                        break;
                                    case SerializedPropertyType.Vector3: val = p.vector3Value.ToString(); break;
                                    case SerializedPropertyType.Vector2: val = p.vector2Value.ToString(); break;
                                    case SerializedPropertyType.Color: val = p.colorValue.ToString(); break;
                                    case SerializedPropertyType.LayerMask: val = p.intValue.ToString(); break;
                                    case SerializedPropertyType.Quaternion: val = p.quaternionValue.ToString(); break;
                                    default: val = "[" + p.propertyType.ToString() + "]"; break;
                                }
                            }
                            catch (System.Exception ex)
                            {
                                val = "ERROR: " + ex.Message;
                            }
                            sb.AppendLine("  " + p.name + " = " + val);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        sb.AppendLine("  COMPONENT ERROR: " + ex.Message);
                    }
                }
                sb.AppendLine("");
            }
        }
        catch (System.Exception ex)
        {
            sb.AppendLine("DUMP ERROR: " + ex.Message);
        }
        finally
        {
            System.IO.File.WriteAllText("Assets/Dump_All.txt", sb.ToString());
            AssetDatabase.Refresh();
            Debug.Log("Dump done. Open Assets/Dump_All.txt. Length: " + sb.Length);
        }
    }
}