using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomEditor(typeof(ActionPerformBehaviour))]
public class ActionPerformBehaviourEditor : UnityEditor.Editor
{
    private ActionPerformBehaviour behaviour;
    private UnityEditor.Editor dataEditor;

    private void OnEnable()
    {
        behaviour = target as ActionPerformBehaviour;
    }
    
    private void OnDisable()
    {
        if(dataEditor != null)
        {
            DestroyImmediate(dataEditor);
        }
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (behaviour.actionData != null)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Action Data", EditorStyles.boldLabel);

            if (dataEditor == null || dataEditor.target != behaviour.actionData)
            {
                dataEditor = CreateEditor(behaviour.actionData);
            }
        }

        dataEditor?.OnInspectorGUI();
    }

}
