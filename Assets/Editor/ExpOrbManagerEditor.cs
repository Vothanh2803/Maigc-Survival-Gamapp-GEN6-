using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ExpOrbManager))]
public class ExpOrbManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ExpOrbManager manager = (ExpOrbManager)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField(
            "Big Orb Rate",
            manager.BigOrbRate.ToString("0.00")
        );
    }
}
