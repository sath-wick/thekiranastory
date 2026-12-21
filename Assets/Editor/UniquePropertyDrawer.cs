using System;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(UniqueAttribute))]
public sealed class UniquePropertyDrawer : PropertyDrawer
{
    private const float WarningHeight = 22f;
    private static readonly Regex ArrayElementPattern =
        new Regex(@"^(?<arrayPath>.+)\.Array\.data\[(?<index>\d+)\]$", RegexOptions.Compiled);

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float baseHeight = EditorGUI.GetPropertyHeight(property, label, true);
        return IsDuplicate(property)
            ? baseHeight + WarningHeight + EditorGUIUtility.standardVerticalSpacing
            : baseHeight;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        float baseHeight = EditorGUI.GetPropertyHeight(property, label, true);
        Rect fieldRect = new Rect(position.x, position.y, position.width, baseHeight);

        EditorGUI.PropertyField(fieldRect, property, label, true);

        if (IsDuplicate(property))
        {
            Rect boxRect = new Rect(
                position.x,
                fieldRect.yMax + EditorGUIUtility.standardVerticalSpacing,
                position.width,
                WarningHeight
            );
            EditorGUI.HelpBox(boxRect, "Duplicate entry in list.", MessageType.Warning);
        }
    }

    private bool IsDuplicate(SerializedProperty property)
    {
        Match match = ArrayElementPattern.Match(property.propertyPath);
        if (!match.Success) return false;

        UniqueAttribute settings = (UniqueAttribute)attribute;
        if (settings.IgnoreEmpty && IsEmptyOrNull(property)) return false;

        string arrayPath = match.Groups["arrayPath"].Value;
        int currentIndex = int.Parse(match.Groups["index"].Value);

        SerializedProperty arrayProp = property.serializedObject.FindProperty(arrayPath);
        if (arrayProp == null || !arrayProp.isArray) return false;

        for (int i = 0; i < arrayProp.arraySize; i++)
        {
            if (i == currentIndex) continue;

            SerializedProperty other = arrayProp.GetArrayElementAtIndex(i);
            if (AreEqual(property, other, settings.IgnoreCase))
                return true;
        }

        return false;
    }

    private static bool IsEmptyOrNull(SerializedProperty prop)
    {
        return prop.propertyType switch
        {
            SerializedPropertyType.String => string.IsNullOrWhiteSpace(prop.stringValue),
            SerializedPropertyType.ObjectReference => prop.objectReferenceValue == null,
            _ => false
        };
    }

    private static bool AreEqual(SerializedProperty a, SerializedProperty b, bool ignoreCase)
    {
        if (ignoreCase &&
            a.propertyType == SerializedPropertyType.String &&
            b.propertyType == SerializedPropertyType.String)
        {
            return string.Equals(a.stringValue, b.stringValue, StringComparison.OrdinalIgnoreCase);
        }

        return SerializedProperty.DataEquals(a, b);
    }
}
