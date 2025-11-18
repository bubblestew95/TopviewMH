using TopviewMH.Skill;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace TopviewMH.Editor
{
    [CustomEditor(typeof(SkillData))]
    public class SkillDataInspector : UnityEditor.Editor
    {
        public VisualTreeAsset inspectorUXML;

        private VisualElement _rootElement = null;
        private AnimationClip _currentClip = null;
        private AnimatorController _animator = null;

        private float _currentAnimationTime;
        private bool _isPreviewing;


        public override VisualElement CreateInspectorGUI()
        {
            if (inspectorUXML == null)
                return null;

            _rootElement = inspectorUXML.CloneTree();

            SettingAnimations();

            return _rootElement;
        }

        private void SettingAnimations()
        {
            _animator = GetValidAnimatorController(out string errMsg);

            _isPreviewing = false;

            CurrentAnimationClipChange();
            BindAnimationTimeChanged();
            var togglePreviewBtn = _rootElement.Q<Button>("Btn_TogglePreview");

            if (togglePreviewBtn != null)
            {
                togglePreviewBtn.clicked += () =>
                {
                    if (_isPreviewing)
                    {
                        _isPreviewing = false;
                        togglePreviewBtn.text = "Start Preview";
                        AnimationMode.StopAnimationMode();
                    }
                    else
                    {
                        _isPreviewing = true;
                        togglePreviewBtn.text = "Stop Preview";
                        AnimationMode.StartAnimationMode();
                    }
                };
            }

        }

        private void OnSliderValueChanged(ChangeEvent<float> evt)
        {
            _currentAnimationTime = evt.newValue;
                                
            if(_animator != null && _isPreviewing)
            {
                float previewTime = _currentAnimationTime * _currentClip.length;
                AnimationMode.SampleAnimationClip(Selection.activeGameObject, _currentClip, previewTime);
            }
        }

        /// <summary>
        /// 애니메이션 클립 프로퍼티의 값이 변경될 때 행동을 지정한다.
        /// </summary>
        private void CurrentAnimationClipChange()
        {
            var clipProperty = serializedObject.FindProperty("animationClip");

            _currentClip = clipProperty.objectReferenceValue as AnimationClip;

            if(_currentClip != null)
            {
                Debug.Log($"Skill Data Inspector : [초기값 확인] 현재 클립: {_currentClip.name}, 길이: {_currentClip.length}s");
            }
            else
            {
                Debug.Log("Skill Data Inspector : [초기값 확인] 할당된 애니메이션 클립이 없습니다.");
            }

            PropertyField animationClipField = _rootElement?.Q<PropertyField>("PF_AnimationClip");

            animationClipField?.RegisterValueChangeCallback(evt =>
            {
                SerializedProperty property = evt.changedProperty;

                _currentClip = property.objectReferenceValue as AnimationClip;

                if(_currentClip != null)
                {
                    Debug.Log($"Skill Data Inspector : [값 변경됨] 새 클립: {_currentClip.name}, 길이: {_currentClip.length}s");
                }
                else
                {
                    Debug.Log("Skill Data Inspector : [값 변경됨] 클립 할당이 해제되었습니다.");
                }
            }
            );
        }

        private void BindAnimationTimeChanged()
        {
            var slider = _rootElement.Q<Slider>("Slider_ClipTime");
            slider.RegisterValueChangedCallback(OnSliderValueChanged);
        }

        AnimatorController GetValidAnimatorController(out string errorMessage)
        {
            errorMessage = string.Empty;

            GameObject targetGameObject = Selection.activeGameObject;
            if (targetGameObject == null) {
                errorMessage = "Please select a GameObject with an Animator to preview.";
                return null;
            }

            Animator animator = targetGameObject.GetComponent<Animator>();
            if (animator == null) {
                errorMessage = "The selected GameObject does not have an Animator component.";
                return null;
            }

            AnimatorController animatorController = animator.runtimeAnimatorController as AnimatorController;
            if (animatorController == null) {
                errorMessage = "The selected Animator does not have a valid AnimatorController.";
                return null;
            }

            return animatorController;
        }

    }
}

