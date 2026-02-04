using UnityEngine;
using UnityEngine.Assertions;
using UnityEditor;
using UnityEditorInternal;
using System;
using System.Reflection;

namespace VeryAnimation
{
    internal class USceneView
    {
        protected PropertyInfo pi_viewIsLockedToObject;

        public USceneView()
        {
            var asmUnityEditor = Assembly.LoadFrom(InternalEditorUtility.GetEditorAssemblyPath());
            var sceneViewType = asmUnityEditor.GetType("UnityEditor.SceneView");
            Assert.IsNotNull(pi_viewIsLockedToObject = sceneViewType.GetProperty("viewIsLockedToObject", BindingFlags.NonPublic | BindingFlags.Instance));
        }

        public void SetViewIsLockedToObject(SceneView instance, bool flag)
        {
            pi_viewIsLockedToObject.SetValue(instance, flag, null);
        }

        public bool Frame(SceneView instance, Bounds bounds, bool instant = true)
        {
            return instance.Frame(bounds, instant);
        }
    }
}
