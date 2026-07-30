// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.MotionAbsorb
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class MotionAbsorb : OffsetModifier
{
  [Tooltip("Use either effector position, position weight, rotation, rotationWeight or positionOffset and rotating the bone directly.")]
  public MotionAbsorb.Mode mode;
  [Tooltip("Array containing the absorbers")]
  public MotionAbsorb.Absorber[] absorbers;
  [Tooltip("Weight falloff curve (how fast will the effect reduce after impact)")]
  public AnimationCurve falloff;
  [Tooltip("How fast will the impact fade away. (if 1, effect lasts for 1 second)")]
  public float falloffSpeed = 1f;
  private float timer;
  private float w;
  private MotionAbsorb.Mode initialMode;

  protected override void Start()
  {
    base.Start();
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPostUpdate = solver.OnPostUpdate + new IKSolver.UpdateDelegate(this.AfterIK);
    this.initialMode = this.mode;
  }

  private void OnCollisionEnter(Collision c)
  {
    if ((double) this.timer > 0.0)
      return;
    this.timer = 1f;
    for (int index = 0; index < this.absorbers.Length; ++index)
      this.absorbers[index].SetToBone(this.ik.solver, this.mode);
  }

  protected override void OnModifyOffset()
  {
    if ((double) this.timer <= 0.0)
      return;
    this.mode = this.initialMode;
    this.timer -= Time.deltaTime * this.falloffSpeed;
    this.w = this.falloff.Evaluate(this.timer);
    if (this.mode == MotionAbsorb.Mode.Position)
    {
      for (int index = 0; index < this.absorbers.Length; ++index)
        this.absorbers[index].UpdateEffectorWeights(this.w * this.weight);
    }
    else
    {
      for (int index = 0; index < this.absorbers.Length; ++index)
        this.absorbers[index].SetPosition(this.w * this.weight);
    }
  }

  private void AfterIK()
  {
    if ((double) this.timer <= 0.0 || this.mode == MotionAbsorb.Mode.Position)
      return;
    for (int index = 0; index < this.absorbers.Length; ++index)
      this.absorbers[index].SetRotation(this.w * this.weight);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    if (!((UnityEngine.Object) this.ik != (UnityEngine.Object) null))
      return;
    IKSolverFullBodyBiped solver = this.ik.solver;
    solver.OnPostUpdate = solver.OnPostUpdate - new IKSolver.UpdateDelegate(this.AfterIK);
  }

  [Serializable]
  public enum Mode
  {
    Position,
    PositionOffset,
  }

  [Serializable]
  public class Absorber
  {
    [Tooltip("The type of effector (hand, foot, shoulder...) - this is just an enum")]
    public FullBodyBipedEffector effector;
    [Tooltip("How much should motion be absorbed on this effector")]
    public float weight = 1f;
    private Vector3 position;
    private Quaternion rotation = Quaternion.identity;
    private IKEffector e;

    public void SetToBone(IKSolverFullBodyBiped solver, MotionAbsorb.Mode mode)
    {
      this.e = solver.GetEffector(this.effector);
      if (mode != MotionAbsorb.Mode.Position)
      {
        if (mode != MotionAbsorb.Mode.PositionOffset)
          return;
        this.position = this.e.bone.position;
        this.rotation = this.e.bone.rotation;
      }
      else
      {
        this.e.position = this.e.bone.position;
        this.e.rotation = this.e.bone.rotation;
      }
    }

    public void UpdateEffectorWeights(float w)
    {
      this.e.positionWeight = w * this.weight;
      this.e.rotationWeight = w * this.weight;
    }

    public void SetPosition(float w)
    {
      this.e.positionOffset += (this.position - this.e.bone.position) * w * this.weight;
    }

    public void SetRotation(float w)
    {
      this.e.bone.rotation = Quaternion.Slerp(this.e.bone.rotation, this.rotation, w * this.weight);
    }
  }
}
