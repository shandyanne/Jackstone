using System;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Jackstone.EditorTools
{
    /// <summary>
    /// Sets the Game view to a fixed portrait resolution for screenshot runs.
    /// GameViewSizes is a ScriptableSingleton, so it is reached through ScriptableSingleton&lt;T&gt;.instance.
    /// </summary>
    public static class GameViewSize
    {
        [MenuItem("Tools/Week 18/Set Game View 1080x1920")]
        public static void Set()
        {
            Debug.Log("[Week18] " + Apply(1080, 1920));
        }

        public static string Apply(int width, int height)
        {
            StringBuilder log = new StringBuilder();

            try
            {
                Assembly editor = typeof(Editor).Assembly;
                Type sizesType = editor.GetType("UnityEditor.GameViewSizes");
                Type singletonType = editor.GetType("UnityEditor.ScriptableSingleton`1").MakeGenericType(sizesType);
                object sizes = singletonType.GetProperty("instance",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).GetValue(null);
                object group = sizesType.GetProperty("currentGroup").GetValue(sizes);
                Type groupType = group.GetType();

                int count = (int)groupType.GetMethod("GetTotalCount").Invoke(group, null);
                MethodInfo getSize = groupType.GetMethod("GetGameViewSize");
                int index = -1;

                for (int i = 0; i < count; i++)
                {
                    object size = getSize.Invoke(group, new object[] { i });
                    Type sizeType = size.GetType();
                    int w = (int)sizeType.GetProperty("width").GetValue(size);
                    int h = (int)sizeType.GetProperty("height").GetValue(size);
                    log.Append($"[{i}] {w}x{h}; ");

                    if (w == width && h == height)
                    {
                        index = i;
                    }
                }

                if (index < 0)
                {
                    Type sizeClass = editor.GetType("UnityEditor.GameViewSize");
                    Type sizeKind = editor.GetType("UnityEditor.GameViewSizeType");
                    object fixedResolution = Enum.Parse(sizeKind, "FixedResolution");
                    object created = Activator.CreateInstance(sizeClass, fixedResolution, width, height, "Jackstone portrait");
                    groupType.GetMethod("AddCustomSize").Invoke(group, new[] { created });
                    index = (int)groupType.GetMethod("GetTotalCount").Invoke(group, null) - 1;
                    log.Append($"(added {width}x{height}); ");
                }

                Type viewType = editor.GetType("UnityEditor.GameView");
                EditorWindow view = null;

                foreach (UnityEngine.Object candidate in Resources.FindObjectsOfTypeAll(viewType))
                {
                    view = candidate as EditorWindow;

                    if (view != null)
                    {
                        break;
                    }
                }

                if (view == null)
                {
                    view = EditorWindow.GetWindow(viewType);
                }

                if (view == null)
                {
                    log.Append("no Game view window; ");
                    return log.ToString();
                }

                viewType.GetProperty("selectedSizeIndex").SetValue(view, index);
                view.Repaint();
                log.Append($"selected={index}");
            }
            catch (Exception e)
            {
                log.Append("FAILED " + e.GetType().Name + ": " + e.Message);
            }

            return log.ToString();
        }
    }
}
