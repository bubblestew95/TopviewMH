using TopviewMH.Skill;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace TopviewMH.Editor
{
    [CustomPropertyDrawer(typeof(ActionData))]
    public class ActionDataDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var container = new VisualElement();
            container.Add(new PropertyField(property));

            if(property.objectReferenceValue == null)
                return container;

            var so = new SerializedObject(property.objectReferenceValue);
            
            var foldout = new Foldout
            {
                text = "Edit " + property.objectReferenceValue.name,
                value = false
            };

            var editor = UnityEditor.Editor.CreateEditor(property.objectReferenceValue);

            var inspectorElement = new InspectorElement(editor);
            foldout.Add(inspectorElement);

            inspectorElement.RegisterCallback<SerializedPropertyChangeEvent>(evt =>
            {
                EditorUtility.SetDirty(editor.target);
            });

            container.RegisterCallback<DetachFromPanelEvent>(e =>
            {
                if(editor != null)
                {
                    Object.DestroyImmediate(editor);
                }
            });

            container.Add(foldout);

            return container;
        }
    }

}
