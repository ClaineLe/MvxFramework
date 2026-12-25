#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UI;

namespace MvxFramework.Runtime.Views.Components.Editor
{
    [CustomEditor(typeof(MvxButton), true)]
    [CanEditMultipleObjects]
    public sealed class MvxButtonEditor : ButtonEditor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();      // Selectable + Button.onClick

            EditorGUILayout.Space();
            serializedObject.Update();
            DrawPropertiesExcluding(
                serializedObject,
                // 这些都是基类已经画过的，排除掉
                "m_Script",
                "m_Interactable",
                "m_TargetGraphic",
                "m_Transition",
                "m_Colors",
                "m_SpriteState",
                "m_AnimationTriggers",
                "m_Navigation",
                "m_OnClick");
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif