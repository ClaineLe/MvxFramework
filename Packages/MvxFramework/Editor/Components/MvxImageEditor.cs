using MvxFramework.Runtime.Views.Components;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace MvxFramework.Editor.Views.Components
{
    /// <summary>
    /// ImageEditor 是 [CustomEditor(typeof(Image), true)]，会接管 Image 子类的 Inspector，
    /// 但它只画 Image 自身字段。这里派生并补画 MvxImage 的序列化字段。
    /// </summary>
    [CustomEditor(typeof(MvxImage), true)]
    [CanEditMultipleObjects]
    public sealed class MvxImageEditor : ImageEditor
    {
        private SerializedProperty _spriteName = null!;
        private SerializedProperty _isLocalization = null!;
        private SerializedProperty _whenLoadedWithNativeSize = null!;
        private SerializedProperty _enableGray = null!;
        private SerializedProperty _gray = null!;
        //private SerializedProperty _grayShader = null!;

        protected override void OnEnable()
        {
            base.OnEnable();
            _spriteName     = serializedObject.FindProperty("spriteName");
            _isLocalization = serializedObject.FindProperty("isLocalization");
            _whenLoadedWithNativeSize = serializedObject.FindProperty("whenLoadedWithNativeSize");
            _enableGray = serializedObject.FindProperty("enableGray");
            _gray       = serializedObject.FindProperty("gray");
            //_grayShader = serializedObject.FindProperty("grayShader");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();                 // 先画 Image 自身字段

            serializedObject.Update();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Mvx Image", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(_spriteName,
                new GUIContent("Sprite Key", "格式: {atlasName}#{spriteName}，例如 IconSrpiteAtlas#btn_zjm_jp"));

            EditorGUILayout.PropertyField(_isLocalization,
                new GUIContent("Is Localization", "勾选后加载键会拼上当前语言前缀"));
            
            EditorGUILayout.PropertyField(_whenLoadedWithNativeSize,
                new GUIContent("Is Native Size", "勾选后从原图大小加载"));
            
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Gray", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_enableGray, new GUIContent("Enable Gray"));
            
            using (new EditorGUI.DisabledScope(!_enableGray.boolValue))
            {
                EditorGUILayout.PropertyField(_gray,       new GUIContent("Gray", "0=原色, 1=纯灰"));
                //EditorGUILayout.PropertyField(_grayShader, new GUIContent("Gray Shader"));
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}