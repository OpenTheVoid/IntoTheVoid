// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.DigitalBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class DigitalBinding : InputBindingBase
{
  public List<DigitalBinding.AxisElem> axisList;
  public List<KeyCode> keyList;

  public void ReplaceOrAddTarget(int axisElemId, string name, bool flip)
  {
    (this.GetTarget(axisElemId) ?? this.AddTarget()).SetAxis(name, flip);
  }

  public DigitalBinding.AxisElem AddTarget()
  {
    DigitalBinding.AxisElem axisElem = new DigitalBinding.AxisElem();
    this.axisList.Add(axisElem);
    return axisElem;
  }

  public DigitalBinding.AxisElem GetTarget(int axisElemId)
  {
    return axisElemId >= 0 && axisElemId < this.axisList.Count ? this.axisList[axisElemId] : (DigitalBinding.AxisElem) null;
  }

  private void BasicConstructor()
  {
    this.enabled = false;
    this.keyList = new List<KeyCode>(1);
    this.axisList = new List<DigitalBinding.AxisElem>(1);
  }

  public DigitalBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.BasicConstructor();
  }

  public DigitalBinding(
    KeyCode key,
    bool bindToAxis,
    string axisName,
    bool axisNegSide,
    bool enabled,
    InputBindingBase parent = null)
    : base(parent)
  {
    this.BasicConstructor();
    if (enabled)
      this.Enable();
    if (key != KeyCode.None)
      this.AddKey(key);
    if (string.IsNullOrEmpty(axisName))
      return;
    this.AddAxis().SetAxis(axisName, !axisNegSide);
  }

  public DigitalBinding(KeyCode key, string axisName, bool enabled, InputBindingBase parent = null)
    : base(parent)
  {
    this.BasicConstructor();
    if (enabled)
      this.Enable();
    if (key != KeyCode.None)
      this.AddKey(key);
    if (string.IsNullOrEmpty(axisName))
      return;
    this.AddAxis().SetAxis(axisName, true);
  }

  public DigitalBinding(KeyCode key, bool enabled, InputBindingBase parent = null)
    : base(parent)
  {
    this.BasicConstructor();
    if (enabled)
      this.Enable();
    if (key == KeyCode.None)
      return;
    this.AddKey(key);
  }

  public void CopyFrom(DigitalBinding b)
  {
    if (b == null || !(this.enabled = b.enabled))
      return;
    this.Enable();
    if (this.axisList.Count != b.axisList.Count)
    {
      this.axisList.Clear();
      for (int index = 0; index < b.axisList.Count; ++index)
        this.AddAxis();
    }
    for (int index = 0; index < b.axisList.Count; ++index)
      this.axisList[index].CopyFrom(b.axisList[index]);
    if (this.keyList.Count != b.keyList.Count)
    {
      this.keyList.Clear();
      for (int index = 0; index < b.keyList.Count; ++index)
        this.AddKey(b.keyList[index]);
    }
    else
    {
      for (int index = 0; index < b.keyList.Count; ++index)
        this.keyList[index] = b.keyList[index];
    }
  }

  public void Sync(bool state, InputRig rig, bool skipIfTargetIsMuted = false)
  {
    if (!state || (UnityEngine.Object) rig == (UnityEngine.Object) null || !this.enabled)
      return;
    for (int index = 0; index < this.keyList.Count; ++index)
      rig.SetKeyCode(this.keyList[index]);
    for (int index = 0; index < this.axisList.Count; ++index)
      this.axisList[index].ApplyToRig(rig, skipIfTargetIsMuted);
  }

  public void Clear()
  {
    this.ClearKeys();
    this.ClearAxes();
  }

  public void ClearKeys() => this.keyList.Clear();

  public void ClearAxes() => this.axisList.Clear();

  public void AddKey(KeyCode code) => this.keyList.Add(code);

  public void RemoveLastKey()
  {
    if (this.keyList.Count <= 0)
      return;
    this.keyList.RemoveAt(this.keyList.Count - 1);
  }

  public void ReplaceOrAddKey(int keyElemId, KeyCode key)
  {
    if (this.keyList.Count == 0)
    {
      this.AddKey(key);
    }
    else
    {
      if (keyElemId < 0 || keyElemId >= this.keyList.Count)
        return;
      this.keyList[keyElemId] = key;
    }
  }

  public void ReplaceKey(int keyElemId, KeyCode key)
  {
    if (keyElemId < 0 || keyElemId >= this.keyList.Count)
      return;
    this.keyList[keyElemId] = key;
  }

  public DigitalBinding.AxisElem AddAxis()
  {
    DigitalBinding.AxisElem axisElem = new DigitalBinding.AxisElem();
    this.axisList.Add(axisElem);
    return axisElem;
  }

  public DigitalBinding.AxisElem GetAxisElem(int id)
  {
    return id >= 0 && id < this.axisList.Count ? this.axisList[id] : (DigitalBinding.AxisElem) null;
  }

  public void RemoveLastAxis()
  {
    if (this.axisList.Count <= 0)
      return;
    this.axisList.RemoveAt(this.axisList.Count - 1);
  }

  protected override bool OnIsBoundToKey(KeyCode keycode, InputRig rig)
  {
    return this.enabled && this.keyList.Count > 0 && this.keyList.IndexOf(keycode) >= 0;
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    return this.enabled && this.axisList.Count > 0 && this.axisList.FindIndex((Predicate<DigitalBinding.AxisElem>) (x => x.axisName == axisName)) >= 0;
  }

  [Serializable]
  public class AxisElem
  {
    public string axisName;
    public bool axisPositiveSide;
    [NonSerialized]
    private int cachedAxisId;

    public AxisElem()
    {
      this.axisPositiveSide = true;
      this.axisName = string.Empty;
      this.cachedAxisId = -1;
    }

    private bool OnIsBoundToAxis(string axisName, InputRig rig) => this.axisName == axisName;

    public void SetAxis(string axisName, bool positiveSide)
    {
      this.axisName = axisName;
      this.axisPositiveSide = positiveSide;
    }

    public void CopyFrom(DigitalBinding.AxisElem b)
    {
      this.axisName = b.axisName;
      this.axisPositiveSide = b.axisPositiveSide;
    }

    public void ApplyToRig(InputRig rig, bool skipIfTargetIsMuted)
    {
      InputRig.AxisConfig axisConfig = rig.GetAxisConfig(this.axisName, ref this.cachedAxisId);
      if (axisConfig == null || skipIfTargetIsMuted && axisConfig.IsMuted())
        return;
      axisConfig.SetSignedDigital(this.axisPositiveSide);
    }
  }
}
