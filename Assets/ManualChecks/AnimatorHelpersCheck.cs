using System.Collections;
using Toolbox.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>Builds a clip and a controller in memory and exercises the animator helpers, for the manual check in the animator pull request.</summary>
public class AnimatorHelpersCheck : MonoBehaviour
{
    private IEnumerator Start()
    {
        AnimationClip ramp = new AnimationClip();
        AnimationUtility.SetEditorCurve(
            ramp,
            EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), "localPosition.x"),
            AnimationCurve.Linear(0f, 0f, 1f, 1f));

        // 1. ForceAnimState holds a cube at time 0.5 of the ramp.
        GameObject forced = GameObject.CreatePrimitive(PrimitiveType.Cube);
        forced.name = "Forced";
        forced.SetActive(false);
        ForceAnimState force = forced.AddComponent<ForceAnimState>();
        SerializedObject forceObject = new SerializedObject(force);
        forceObject.FindProperty("_animation").objectReferenceValue = ramp;
        forceObject.FindProperty("_time").floatValue = 0.5f;
        forceObject.ApplyModifiedPropertiesWithoutUndo();
        forced.SetActive(true);
        yield return null;
        yield return null; // the sample is applied in LateUpdate, after this first resume
        Debug.Log("ForceAnimState x = " + forced.transform.localPosition.x.ToString("0.00"));

        // 2. RandomAnim plays the ramp on a second cube.
        GameObject played = GameObject.CreatePrimitive(PrimitiveType.Cube);
        played.name = "Played";
        played.transform.position = new Vector3(0f, 2f, 0f);
        played.SetActive(false);
        Animator playedAnimator = played.AddComponent<Animator>();
        RandomAnim random = played.AddComponent<RandomAnim>();
        SerializedObject randomObject = new SerializedObject(random);
        randomObject.FindProperty("_animator").objectReferenceValue = playedAnimator;
        SerializedProperty clips = randomObject.FindProperty("_animations");
        clips.arraySize = 1;
        clips.GetArrayElementAtIndex(0).objectReferenceValue = ramp;
        randomObject.ApplyModifiedPropertiesWithoutUndo();
        played.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        Debug.Log("RandomAnim moved the cube: " + (played.transform.localPosition.x > 0.05f));

        // 3. SetAnimatorBool with a 0.5 second delay.
        AnimatorController controller = new AnimatorController();
        controller.AddParameter("Flag", AnimatorControllerParameterType.Bool);
        controller.AddLayer("Base");
        controller.layers[0].stateMachine.AddState("Idle");
        GameObject holder = new GameObject("Holder");
        holder.SetActive(false);
        Animator animator = holder.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        SetAnimatorBool setter = holder.AddComponent<SetAnimatorBool>();
        SerializedObject setterObject = new SerializedObject(setter);
        setterObject.FindProperty("_delay").floatValue = 0.5f;
        setterObject.ApplyModifiedPropertiesWithoutUndo();
        holder.SetActive(true);

        setter.SetTrue("Flag");
        Debug.Log("SetAnimatorBool right after SetTrue: Flag = " + animator.GetBool("Flag"));
        yield return new WaitForSeconds(0.8f);
        Debug.Log("SetAnimatorBool after the delay: Flag = " + animator.GetBool("Flag"));
    }
}
