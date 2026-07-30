// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator.SetIntegerParameter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAnimator;

[TaskCategory("Unity/Animator")]
[TaskDescription("Sets the int parameter on an animator. Returns Success.")]
public class SetIntegerParameter : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the parameter")]
  public SharedString paramaterName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value of the int parameter")]
  public SharedInt intValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the value be reverted back to its original value after it has been set?")]
  public bool setOnce;
  private int hashID;
  private Animator animator;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.animator = defaultGameObject.GetComponent<Animator>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.animator == (Object) null)
    {
      Debug.LogWarning((object) "Animator is null");
      return TaskStatus.Failure;
    }
    this.hashID = Animator.StringToHash(this.paramaterName.Value);
    int integer = this.animator.GetInteger(this.hashID);
    this.animator.SetInteger(this.hashID, this.intValue.Value);
    if (this.setOnce)
      this.StartCoroutine(this.ResetValue(integer));
    return TaskStatus.Success;
  }

  public IEnumerator ResetValue(int origVale)
  {
    yield return (object) null;
    this.animator.SetInteger(this.hashID, origVale);
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.paramaterName = (SharedString) "";
    this.intValue = (SharedInt) 0;
  }
}
