// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Composite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public abstract class Composite : ParentTask
{
  public SharedEvaluation mEvaluation;
  [Tooltip("Specifies the type of conditional abort. More information is located at https://www.opsive.com/support/documentation/behavior-designer/conditional-aborts/.")]
  [SerializeField]
  protected AbortType abortType;

  public AbortType AbortType => this.abortType;

  public virtual bool OnReevaluationStarted() => false;

  public virtual void OnReevaluationEnded(TaskStatus status)
  {
  }

  public override float GetUtility(bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    return this.mEvaluation?.Value?.GetUtility((Task) this, ignoreRefreshRate, out inRefreshRate) ?? default;
  }

  public override float GetPriority(bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    return this.mEvaluation?.Value?.GetPriority((Task) this, ignoreRefreshRate, out inRefreshRate) ?? default;
  }
}
