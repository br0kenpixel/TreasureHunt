
using UnityEngine;
using UnityEditor;
using System.IO;

public static class ConvertLegacyAnimation
{
    [MenuItem("Tools/Convert Legacy Animation Clip")]
    private static void Convert()
    {
        AnimationClip source = Selection.activeObject as AnimationClip;

        if (source == null)
        {
            Debug.LogError("Select an Animation Clip first!");
            return;
        }

        AnimationClip converted = new AnimationClip();
        converted.name = source.name + "_Animator";
        converted.frameRate = source.frameRate;
        converted.legacy = false;

        // Copy animation curves
        foreach (var binding in AnimationUtility.GetCurveBindings(source))
        {
            var curve = AnimationUtility.GetEditorCurve(source, binding);
            AnimationUtility.SetEditorCurve(converted, binding, curve);
        }

        // Copy object reference curves
        foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(source))
        {
            var curve = AnimationUtility.GetObjectReferenceCurve(source, binding);
            AnimationUtility.SetObjectReferenceCurve(converted, binding, curve);
        }

        // Copy animation settings and events
        var settings = AnimationUtility.GetAnimationClipSettings(source);
        settings.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(converted, settings);

        AnimationUtility.SetAnimationEvents(
            converted,
            AnimationUtility.GetAnimationEvents(source)
        );

        string sourcePath = AssetDatabase.GetAssetPath(source);
        string directory = Path.GetDirectoryName(sourcePath);
        string newPath = AssetDatabase.GenerateUniqueAssetPath(
            directory + "/" + converted.name + ".anim"
        );

        AssetDatabase.CreateAsset(converted, newPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Animation converted: " + newPath);
    }
}
