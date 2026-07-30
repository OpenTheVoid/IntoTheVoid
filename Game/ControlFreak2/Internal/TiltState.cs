// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.TiltState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class TiltState
{
  public Vector2 analogRange;
  private Vector3 curVec;
  private Vector3 nextFrVec;
  private Vector2 anglesNeutral;
  private Vector2 anglesAbsCur;
  private Vector2 anglesAbsRaw;
  private Vector2 anglesCur;
  private Vector2 analogCur;
  private bool calibrated;
  private bool setRefAnglesFlag;

  public TiltState()
  {
    this.analogRange = new Vector2(25f, 25f);
    this.anglesNeutral = new Vector2(0.0f, 135f);
    this.calibrated = false;
    this.Reset();
  }

  public void Reset()
  {
    this.calibrated = false;
    this.analogCur = Vector2.zero;
    this.anglesCur = Vector2.zero;
  }

  public void InternalApplyVector(Vector3 v) => this.nextFrVec += v;

  public static bool IsAvailable() => Input.acceleration != Vector3.zero;

  public void Calibate() => this.setRefAnglesFlag = true;

  public bool IsCalibrated() => this.calibrated;

  public void Update()
  {
    this.curVec = this.nextFrVec;
    this.nextFrVec = Vector3.zero;
    float sqrMagnitude = this.curVec.sqrMagnitude;
    if ((double) sqrMagnitude < 9.9999999747524271E-07)
    {
      this.curVec = Vector3.zero;
      this.anglesAbsRaw = this.anglesNeutral;
    }
    else
    {
      if ((double) Mathf.Abs(sqrMagnitude - 1f) > 1.0 / 1000.0)
        this.curVec.Normalize();
      this.anglesAbsRaw.x = Mathf.Atan2(this.curVec.x, Mathf.Max(Mathf.Abs(this.curVec.y), Mathf.Abs(this.curVec.z))) * 57.29578f;
      this.anglesAbsRaw.y = Mathf.Atan2(-this.curVec.y, this.curVec.z) * 57.29578f;
    }
    this.anglesAbsCur = this.anglesAbsRaw;
    if (this.setRefAnglesFlag)
    {
      this.calibrated = true;
      this.setRefAnglesFlag = false;
      this.anglesNeutral = this.anglesAbsRaw;
      this.anglesNeutral.x = 0.0f;
    }
    this.anglesCur = this.anglesAbsCur - this.anglesNeutral;
    if (!this.calibrated)
      this.anglesCur.y = 0.0f;
    for (int index = 0; index < 2; ++index)
    {
      float f = this.anglesCur[index];
      float num1 = Mathf.Abs(f);
      float num2 = this.analogRange[index];
      this.analogCur[index] = (float) (((double) num1 >= (double) num2 ? 1.0 : (double) num1 / (double) num2) * ((double) f < 0.0 ? -1.0 : 1.0));
    }
  }

  public Vector2 GetAngles() => this.anglesCur;

  public Vector2 GetAnalog() => this.analogCur;
}
