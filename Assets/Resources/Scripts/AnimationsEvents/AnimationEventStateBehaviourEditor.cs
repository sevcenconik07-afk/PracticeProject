using UnityEditor;
using UnityEditor.Animations;
using System.Linq;
using System;
using UnityEngine;



[CustomEditor(typeof(AnimationEventStateBehaviour) , true)]
public class AnimationEventStateBehaviourEditor : Editor
{
    AnimationClip animationClip;

    float previewTime;


    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
       
        AnimationEventStateBehaviour behaviour = (AnimationEventStateBehaviour)target;

        if (Validate(behaviour,out string errorMes))
        {
            GUILayout.Space(10);

            PreviewAnimationClip(behaviour);

            GUILayout.Label($"Previewing at {previewTime:F2} s");
        }
        else
        {
           EditorGUILayout.HelpBox(errorMes, MessageType.Info);
        }
    }
  

    void PreviewAnimationClip(AnimationEventStateBehaviour stateBehaviour)
    {
        if (animationClip == null)
        {
            Debug.Log("1");
            return;
        }

        previewTime = stateBehaviour.triggerTime * animationClip.length;

        AnimationMode.StartAnimationMode();
        AnimationMode.SampleAnimationClip(Selection.activeGameObject,animationClip,previewTime);
        AnimationMode.StopAnimationMode();
    }

    bool Validate(AnimationEventStateBehaviour StateBehaviour, out string errorMes)
    {
      AnimatorController animatorController = GetValidAnimController(out  errorMes);

        if(animatorController == null) return false;    

      ChildAnimatorState currentState = animatorController.layers.
            SelectMany(layer=>layer.stateMachine.states).
            FirstOrDefault(i=>i.state.behaviours.Contains(StateBehaviour));

        animationClip = currentState.state?.motion as AnimationClip;

        if (animationClip  == null)
        {
            errorMes = "No valid Animation clip";

            return false;
        }

        return true;
    }


    AnimatorController GetValidAnimController(out string  errorMes)
    {
        errorMes = string.Empty;

        GameObject targetgameObject = Selection.activeGameObject;

        if (targetgameObject == null)
        {
            errorMes = "Selected object with an Animator component";

            return null;
        }

        Animator animator = targetgameObject.GetComponent<Animator>();

        if (animator == null)
        {
            errorMes = "The selected object doesn't have in an Animator component";

            return null;
        }

        AnimatorController animatorController = animator.runtimeAnimatorController as AnimatorController;

        if (animatorController == null)
        {
            errorMes = "The selected Animator doesn't have  a valid Animator Controller";

            return null;
        }

        return animatorController;
    }
}




