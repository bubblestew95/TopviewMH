using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(AnimationEvent))]
public class AnimationEventDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty eventNameProp = property.FindPropertyRelative("eventName");
        SerializedProperty onAnimationEventProp = property.FindPropertyRelative("OnAnimationEvent");

        Rect stateNameRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        Rect onEventRect = new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + 2, position.width, EditorGUIUtility.singleLineHeight);

        EditorGUI.PropertyField(stateNameRect, eventNameProp);
        EditorGUI.PropertyField(onEventRect, onAnimationEventProp, true);

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        SerializedProperty stateEventProp = property.FindPropertyRelative("OnAnimationEvent");
        return EditorGUIUtility.singleLineHeight + EditorGUI.GetPropertyHeight(stateEventProp) + 4;
    }
}
