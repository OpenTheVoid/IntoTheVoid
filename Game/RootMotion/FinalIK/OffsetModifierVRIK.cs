// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.OffsetModifierVRIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

public abstract class OffsetModifierVRIK : MonoBehaviour
{
  [Tooltip("The master weight")]
  public float weight = 1f;
  [Tooltip("Reference to the VRIK component")]
  public VRIK ik;
  private float lastTime;

  protected float deltaTime => Time.time - this.lastTime;

  protected abstract void OnModifyOffset();

  protected virtual void Start() => this.StartCoroutine(this.Initiate());

  private IEnumerator Initiate()
  {
    OffsetModifierVRIK offsetModifierVrik = this;
    while ((Object) offsetModifierVrik.ik == (Object) null)
      yield return (object) null;
    IKSolverVR solver = offsetModifierVrik.ik.solver;
    solver.OnPreUpdate = solver.OnPreUpdate + new IKSolver.UpdateDelegate(offsetModifierVrik.ModifyOffset);
    offsetModifierVrik.lastTime = Time.time;
  }

  private void ModifyOffset()
  {
    if (!this.enabled || (double) this.weight <= 0.0 || (double) this.deltaTime <= 0.0 || (Object) this.ik == (Object) null)
      return;
    this.weight = Mathf.Clamp(this.weight, 0.0f, 1f);
    this.OnModifyOffset();
    this.lastTime = Time.time;
  }

  protected virtual void OnDestroy()
  {
    if (!((Object) this.ik != (Object) null))
      return;
    IKSolverVR solver = this.ik.solver;
    solver.OnPreUpdate = solver.OnPreUpdate - new IKSolver.UpdateDelegate(this.ModifyOffset);
  }
}
