// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.AxisBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class AxisBinding : InputBindingBase
{
  public List<AxisBinding.TargetElem> targetList;

  private void BasicConstructor()
  {
    this.enabled = false;
    this.targetList = new List<AxisBinding.TargetElem>(1);
  }

  public AxisBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.BasicConstructor();
  }

  public AxisBinding(string singleName, bool enabled, InputBindingBase parent = null)
    : base(parent)
  {
    this.BasicConstructor();
    this.AddTarget().SetSingleAxis(singleName, false);
    if (!enabled)
      return;
    this.Enable();
  }

  public void CopyFrom(AxisBinding b)
  {
    if (!(this.enabled = b.enabled))
      return;
    this.Enable();
    if (this.targetList.Count != b.targetList.Count)
    {
      this.targetList.Clear();
      for (int index = 0; index < b.targetList.Count; ++index)
        this.AddTarget();
    }
    for (int index = 0; index < b.targetList.Count; ++index)
      this.targetList[index].CopyFrom(b.targetList[index]);
  }

  public void Clear() => this.targetList.Clear();

  public AxisBinding.TargetElem AddTarget()
  {
    AxisBinding.TargetElem targetElem = new AxisBinding.TargetElem();
    this.targetList.Add(targetElem);
    return targetElem;
  }

  public void RemoveLastTarget()
  {
    if (this.targetList.Count <= 0)
      return;
    this.targetList.RemoveAt(this.targetList.Count - 1);
  }

  public void ReplaceOrAddTarget(int axisElemId, string name, bool flip)
  {
    (this.GetTarget(axisElemId) ?? this.AddTarget()).SetSingleAxis(name, flip);
  }

  public AxisBinding.TargetElem GetTarget(int axisElemId)
  {
    return axisElemId >= 0 && axisElemId < this.targetList.Count ? this.targetList[axisElemId] : (AxisBinding.TargetElem) null;
  }

  public void SyncFloat(float val, InputRig.InputSource source, InputRig rig)
  {
    if ((UnityEngine.Object) rig == (UnityEngine.Object) null || !this.enabled)
      return;
    for (int index = 0; index < this.targetList.Count; ++index)
      this.targetList[index].SyncFloat(val, source, rig);
  }

  public void SyncScroll(int val, InputRig rig)
  {
    if ((UnityEngine.Object) rig == (UnityEngine.Object) null || !this.enabled)
      return;
    for (int index = 0; index < this.targetList.Count; ++index)
      this.targetList[index].SyncScroll(val, rig);
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    if (!this.enabled)
      return false;
    for (int index = 0; index < this.targetList.Count; ++index)
    {
      if (this.targetList[index].IsBoundToAxis(axisName))
        return true;
    }
    return false;
  }

  protected override bool OnIsBoundToKey(KeyCode keycode, InputRig rig) => false;

  public float GetAxis(InputRig rig)
  {
    if (!this.enabled)
      return 0.0f;
    if ((UnityEngine.Object) rig == (UnityEngine.Object) null)
      rig = CF2Input.activeRig;
    return (UnityEngine.Object) rig == (UnityEngine.Object) null || this.targetList == null || this.targetList.Count == 0 ? 0.0f : this.targetList[0].GetAxis(rig);
  }

  [Serializable]
  public class TargetElem
  {
    public bool separateAxes;
    public string singleAxis;
    public bool reverseSingleAxis;
    public string positiveAxis;
    public string negativeAxis;
    public bool positiveAxisAsPositive;
    public bool negativeAxisAsPositive;
    private int singleAxisId;
    private int positiveAxisId;
    private int negativeAxisId;

    public TargetElem()
    {
      this.separateAxes = false;
      this.singleAxis = "";
      this.reverseSingleAxis = false;
      this.positiveAxis = "";
      this.negativeAxis = "";
      this.positiveAxisAsPositive = true;
      this.negativeAxisAsPositive = true;
      this.singleAxisId = -1;
      this.positiveAxisId = 0;
      this.negativeAxisId = 0;
    }

    public void SetSingleAxis(string name, bool flip)
    {
      this.separateAxes = false;
      this.singleAxis = name;
      this.reverseSingleAxis = flip;
      this.singleAxisId = -1;
    }

    public void SetSeparateAxis(string name, bool positiveSide, bool asPositive)
    {
      this.separateAxes = true;
      if (positiveSide)
      {
        this.positiveAxis = name;
        this.positiveAxisAsPositive = asPositive;
      }
      else
      {
        this.negativeAxis = name;
        this.negativeAxisAsPositive = asPositive;
      }
    }

    public void SyncFloat(float val, InputRig.InputSource source, InputRig rig)
    {
      if (this.separateAxes)
      {
        if ((double) val >= 0.0)
          rig.SetAxis(this.positiveAxis, ref this.positiveAxisId, this.positiveAxisAsPositive ? val : -val, source);
        else
          rig.SetAxis(this.negativeAxis, ref this.negativeAxisId, this.negativeAxisAsPositive ? -val : val, source);
      }
      else
        rig.SetAxis(this.singleAxis, ref this.singleAxisId, this.reverseSingleAxis ? -val : val, source);
    }

    public void SyncScroll(int val, InputRig rig)
    {
      if (this.separateAxes)
        return;
      rig.SetAxisScroll(this.singleAxis, ref this.singleAxisId, this.reverseSingleAxis ? -val : val);
    }

    public float GetAxis(InputRig rig)
    {
      if ((UnityEngine.Object) rig == (UnityEngine.Object) null)
        return 0.0f;
      return this.separateAxes ? (float) ((this.positiveAxisAsPositive ? 1.0 : -1.0) * (double) rig.GetAxis(this.positiveAxis, ref this.positiveAxisId) - (this.negativeAxisAsPositive ? 1.0 : -1.0) * (double) rig.GetAxis(this.negativeAxis, ref this.negativeAxisId)) : rig.GetAxis(this.singleAxis, ref this.singleAxisId);
    }

    public bool IsBoundToAxis(string axisName)
    {
      if (!this.separateAxes)
        return this.singleAxis == axisName;
      return this.positiveAxis == axisName || this.negativeAxis == axisName;
    }

    public void CopyFrom(AxisBinding.TargetElem elem)
    {
      this.separateAxes = elem.separateAxes;
      this.singleAxis = elem.singleAxis;
      this.reverseSingleAxis = elem.reverseSingleAxis;
      this.positiveAxis = elem.positiveAxis;
      this.positiveAxisAsPositive = elem.positiveAxisAsPositive;
      this.negativeAxis = elem.negativeAxis;
      this.negativeAxisAsPositive = elem.negativeAxisAsPositive;
    }
  }
}
