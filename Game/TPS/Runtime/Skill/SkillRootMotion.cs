// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillRootMotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public struct SkillRootMotion
{
  public int SkillID;
  private Vector3 positionTickLocal;
  private Vector3 deltaPosWorld;
  private Vector3 targetPos;
  private Quaternion rotationTickLocal;
  private Quaternion deltaRotWorld;
  private int StartFrame;
  private int Duration;
  private MyLayerMask LayerMask;
  private MyLayerMask MoveStopLayerMask;
  private static Vector3 NaNPos;
  private float curFrameFloat;
  private float lastFrameFloat;

  public Matrix4x4 SkillToWorldMatrix { get; set; }

  public bool UseAstarPath { get; set; }

  public bool CanMove { get; set; }

  public Dictionary<int, Vector3> FrameData { get; set; }

  public void Reset(int skillid)
  {
    this.SkillID = skillid;
    this.UseAstarPath = false;
    this.positionTickLocal = Vector3.zero;
    this.rotationTickLocal = Quaternion.identity;
    this.deltaPosWorld = Vector3.zero;
    this.deltaRotWorld = Quaternion.identity;
    this.targetPos = Vector3.zero;
    SkillRootMotion.NaNPos.SetNaN();
  }

  public void ClearFrameData()
  {
    if (this.FrameData == null)
      this.FrameData = new Dictionary<int, Vector3>();
    this.FrameData.Clear();
  }

  public void SetFrame(int startFrame, int duration)
  {
    this.StartFrame = startFrame;
    this.Duration = duration;
  }

  public void GetFrame(out int startFrame, out int duration)
  {
    startFrame = this.StartFrame;
    duration = this.Duration;
  }

  public void SetLayMask(MyLayerMask layerMask, MyLayerMask moveStopLayer)
  {
    this.LayerMask = layerMask;
    this.MoveStopLayerMask = moveStopLayer;
  }

  public UnityEngine.LayerMask GetLayMask() => (UnityEngine.LayerMask) this.LayerMask.value;

  public UnityEngine.LayerMask GetMoveStopLayerMask() => (UnityEngine.LayerMask) this.MoveStopLayerMask.value;

  public void UpdateSkillToWorldMatrix(BeObject beObject)
  {
    Matrix4x4 localToWorldMatrix = beObject.transform.localToWorldMatrix;
    localToWorldMatrix.SetTRS(localToWorldMatrix.GetPosition(), localToWorldMatrix.rotation, Vector3.one);
    this.SkillToWorldMatrix = localToWorldMatrix;
  }

  public void Cal(Vector3 position, Quaternion rotation)
  {
    this.positionTickLocal += position;
    this.rotationTickLocal *= rotation;
  }

  public Vector3 GetDelPosByFrame(int frame, float floatFrame)
  {
    if (frame < this.StartFrame || frame > this.StartFrame + this.Duration)
      return SkillRootMotion.NaNPos;
    if (frame == this.StartFrame)
    {
      Vector3 vector3;
      return !this.FrameData.TryGetValue(this.StartFrame, out vector3) ? SkillRootMotion.NaNPos : vector3;
    }
    if (frame == this.StartFrame + this.Duration)
    {
      Vector3 vector3;
      return !this.FrameData.TryGetValue(this.StartFrame + this.Duration, out vector3) ? SkillRootMotion.NaNPos : vector3;
    }
    if ((double) floatFrame >= (double) frame)
    {
      if (frame < this.StartFrame)
        return SkillRootMotion.NaNPos;
      Vector3 vector3_1;
      Vector3 vector3_2;
      Vector3 vector3_3;
      return frame + 1 >= this.StartFrame + this.Duration ? (!this.FrameData.TryGetValue(this.StartFrame + this.Duration, out vector3_1) ? SkillRootMotion.NaNPos : vector3_1) : (this.FrameData.TryGetValue(frame + 1, out vector3_2) && this.FrameData.TryGetValue(frame, out vector3_3) ? vector3_3 + (floatFrame - (float) frame) * (vector3_2 - vector3_3) : SkillRootMotion.NaNPos);
    }
    Vector3 vector3_4;
    Vector3 vector3_5;
    Vector3 vector3_6;
    Vector3 vector3_7;
    return frame - 1 <= this.StartFrame ? (!this.FrameData.TryGetValue(this.StartFrame, out vector3_4) ? SkillRootMotion.NaNPos : vector3_4) : (frame >= this.StartFrame + this.Duration ? (!this.FrameData.TryGetValue(this.StartFrame + this.Duration, out vector3_5) ? SkillRootMotion.NaNPos : vector3_5) : (this.FrameData.TryGetValue(frame - 1, out vector3_6) && this.FrameData.TryGetValue(frame, out vector3_7) ? vector3_6 + (floatFrame - (float) (frame - 1)) * (vector3_7 - vector3_6) : SkillRootMotion.NaNPos));
  }

  public Vector3 GetDelPos() => this.GetDelPosByFrame(this.curFrame, this.curFrameFloat);

  public Vector3 GetResultPos()
  {
    return (Vector3) (this.SkillToWorldMatrix * (Vector4) this.positionTickLocal);
  }

  public Vector3 GetDeltaPosWorld() => this.GetResultPos() + this.deltaPosWorld;

  public Quaternion GetRotWorld() => this.rotationTickLocal * this.deltaRotWorld;

  private int curFrame
  {
    get => Mathf.Min(this.StartFrame + this.Duration, Mathf.RoundToInt(this.curFrameFloat));
  }

  private int lastFrame => Mathf.RoundToInt(this.lastFrameFloat);

  public void UpdateFrame(float curFrameFloat, float lastFrameFloat)
  {
    this.curFrameFloat = curFrameFloat;
    this.lastFrameFloat = lastFrameFloat;
  }

  public void Move(BeUnit beUnit, float curFrameFloat, float lastFrameFloat)
  {
    this.UpdateFrame(curFrameFloat, lastFrameFloat);
    beUnit?.Move(ref this);
  }

  public bool CheckCollision(BeUnit beUnit) => beUnit != null && beUnit.CheckCollision(this);

  public void BeginRootMotion(BeUnit beUnit) => beUnit?.BeginRootMotion(this);

  public void ResetRootMotion(BeUnit beUnit) => beUnit?.ResetRootMotion(this);

  public void EndRootMotion(BeUnit beUnit) => beUnit?.EndRootMotion(this);
}
