using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;



[UnityEditor.CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
public class ReadOnlyPropertyDrawer : UnityEditor.PropertyDrawer
{
    // Start is called before the first frame update

    public override void OnGUI(Rect position, UnityEditor.SerializedProperty property, GUIContent label)
    {
        
        GUI.enabled = false;
        UnityEditor.EditorGUI.PropertyField(position, property, label);
        GUI.enabled = true;
    }

    public override VisualElement CreatePropertyGUI(UnityEditor.SerializedProperty property)
    {
        var element = base.CreatePropertyGUI(property)
        ?? new UnityEditor.UIElements.PropertyField(property);

        element.SetEnabled(false);
           return element;

    }
    
}
