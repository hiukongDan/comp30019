using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(InputMapping.ActionAxisMappingElement))]
public class ActionAxisMappingElementDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Using BeginProperty / EndProperty on the parent property means that
        // prefab override logic works on the entire property.
        EditorGUI.BeginProperty(position, label, property);

        // Draw label
        position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

        // Don't make child fields be indented
        int indent = EditorGUI.indentLevel;
        EditorGUI.indentLevel = 0;


        // Calculate rects
        int rectWidth = 150;
        string[] propertyNames = { "action", "axis", "threshold", "isGreater", "name" };
        for (int i = 0; i < propertyNames.Length; i++)
        {
            Rect rect = new Rect(position.x + i * rectWidth, position.y, rectWidth, position.height);
            EditorGUI.PropertyField(rect, property.FindPropertyRelative(propertyNames[i]), GUIContent.none);
        }

        // Set indent back to what it was
        EditorGUI.indentLevel = indent;

        EditorGUI.EndProperty();
    }
}
