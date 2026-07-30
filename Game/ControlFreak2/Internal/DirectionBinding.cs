// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.DirectionBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class DirectionBinding : InputBindingBase
{
  public bool bindDiagonals;
  public DirectionBinding.BindMode bindMode;
  public DigitalBinding dirBindingU;
  public DigitalBinding dirBindingUR;
  public DigitalBinding dirBindingR;
  public DigitalBinding dirBindingDR;
  public DigitalBinding dirBindingD;
  public DigitalBinding dirBindingDL;
  public DigitalBinding dirBindingL;
  public DigitalBinding dirBindingUL;
  public DigitalBinding dirBindingN;
  public DigitalBinding dirBindingAny;

  public DirectionBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.bindDiagonals = true;
    this.dirBindingN = new DigitalBinding((InputBindingBase) this);
    this.dirBindingAny = new DigitalBinding((InputBindingBase) this);
    this.dirBindingU = new DigitalBinding((InputBindingBase) this);
    this.dirBindingUR = new DigitalBinding((InputBindingBase) this);
    this.dirBindingR = new DigitalBinding((InputBindingBase) this);
    this.dirBindingDR = new DigitalBinding((InputBindingBase) this);
    this.dirBindingD = new DigitalBinding((InputBindingBase) this);
    this.dirBindingDL = new DigitalBinding((InputBindingBase) this);
    this.dirBindingL = new DigitalBinding((InputBindingBase) this);
    this.dirBindingUL = new DigitalBinding((InputBindingBase) this);
  }

  public void CopyFrom(DirectionBinding b)
  {
    if (!(this.enabled = b.enabled))
      return;
    this.Enable();
    this.bindDiagonals = b.bindDiagonals;
    this.bindMode = b.bindMode;
    this.dirBindingN.CopyFrom(b.dirBindingN);
    this.dirBindingAny.CopyFrom(b.dirBindingAny);
    this.dirBindingU.CopyFrom(b.dirBindingU);
    this.dirBindingUR.CopyFrom(b.dirBindingUR);
    this.dirBindingR.CopyFrom(b.dirBindingR);
    this.dirBindingDR.CopyFrom(b.dirBindingDR);
    this.dirBindingD.CopyFrom(b.dirBindingD);
    this.dirBindingDL.CopyFrom(b.dirBindingDL);
    this.dirBindingD.CopyFrom(b.dirBindingL);
    this.dirBindingUL.CopyFrom(b.dirBindingUL);
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    descList.Add((InputBindingBase) this.dirBindingN, "Neutral", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.dirBindingAny, "Any Non-Neutral", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.dirBindingU, "Up", parentMenuPath, undoObject);
    if (descList.addUnusedBindings || this.bindDiagonals)
      descList.Add((InputBindingBase) this.dirBindingUR, "Up-Right", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.dirBindingR, "Right", parentMenuPath, undoObject);
    if (descList.addUnusedBindings || this.bindDiagonals)
      descList.Add((InputBindingBase) this.dirBindingDR, "Down-Right", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.dirBindingD, "Down", parentMenuPath, undoObject);
    if (descList.addUnusedBindings || this.bindDiagonals)
      descList.Add((InputBindingBase) this.dirBindingDL, "Down-Left", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.dirBindingL, "Left", parentMenuPath, undoObject);
    if (!descList.addUnusedBindings && !this.bindDiagonals)
      return;
    descList.Add((InputBindingBase) this.dirBindingUL, "Up-Left", parentMenuPath, undoObject);
  }

  public void SyncDirectionState(DirectionState dirState, InputRig rig)
  {
    switch (this.bindMode)
    {
      case DirectionBinding.BindMode.Normal:
        this.SyncDirRaw(dirState.GetCur(), rig);
        break;
      case DirectionBinding.BindMode.OnChange:
        if (dirState.GetCur() == dirState.GetPrev())
          break;
        this.SyncDirRaw(dirState.GetCur(), rig);
        break;
      case DirectionBinding.BindMode.OnRelease:
        if (dirState.GetCur() != Dir.N || dirState.GetPrev() == Dir.N)
          break;
        this.SyncDirRaw(dirState.GetPrev(), rig);
        break;
      case DirectionBinding.BindMode.OriginalOnStart:
        if (dirState.GetOriginal() == Dir.N || dirState.GetPrevOriginal() == dirState.GetOriginal())
          break;
        this.SyncDirRaw(dirState.GetOriginal(), rig);
        break;
      case DirectionBinding.BindMode.OriginalUntilRelease:
        if (dirState.GetOriginal() == Dir.N)
          break;
        this.SyncDirRaw(dirState.GetOriginal(), rig);
        break;
      case DirectionBinding.BindMode.OriginalUntilChange:
        if (dirState.GetOriginal() == Dir.N || dirState.GetOriginal() != dirState.GetCur())
          break;
        this.SyncDirRaw(dirState.GetOriginal(), rig);
        break;
    }
  }

  public void SyncDirRaw(Dir dir, InputRig rig)
  {
    if ((UnityEngine.Object) rig == (UnityEngine.Object) null || !this.enabled)
      return;
    if (dir != Dir.N)
      this.dirBindingAny.Sync(true, rig);
    if (this.bindDiagonals)
    {
      switch (dir)
      {
        case Dir.N:
          this.dirBindingN.Sync(true, rig);
          break;
        case Dir.U:
          this.dirBindingU.Sync(true, rig);
          break;
        case Dir.UR:
          this.dirBindingUR.Sync(true, rig);
          break;
        case Dir.R:
          this.dirBindingR.Sync(true, rig);
          break;
        case Dir.DR:
          this.dirBindingDR.Sync(true, rig);
          break;
        case Dir.D:
          this.dirBindingD.Sync(true, rig);
          break;
        case Dir.DL:
          this.dirBindingDL.Sync(true, rig);
          break;
        case Dir.L:
          this.dirBindingL.Sync(true, rig);
          break;
        case Dir.UL:
          this.dirBindingUL.Sync(true, rig);
          break;
      }
    }
    else
    {
      if (dir == Dir.U || dir == Dir.UL || dir == Dir.UR)
        this.dirBindingU.Sync(true, rig);
      if (dir == Dir.R || dir == Dir.UR || dir == Dir.DR)
        this.dirBindingR.Sync(true, rig);
      if (dir == Dir.D || dir == Dir.DL || dir == Dir.DR)
        this.dirBindingD.Sync(true, rig);
      if (dir != Dir.L && dir != Dir.UL && dir != Dir.DL)
        return;
      this.dirBindingL.Sync(true, rig);
    }
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    if (!this.enabled)
      return false;
    if (this.dirBindingN.IsBoundToAxis(axisName, rig) || this.dirBindingAny.IsBoundToAxis(axisName, rig) || this.dirBindingU.IsBoundToAxis(axisName, rig) || this.dirBindingR.IsBoundToAxis(axisName, rig) || this.dirBindingD.IsBoundToAxis(axisName, rig) || this.dirBindingL.IsBoundToAxis(axisName, rig))
      return true;
    if (!this.bindDiagonals)
      return false;
    return this.dirBindingUR.IsBoundToAxis(axisName, rig) || this.dirBindingDR.IsBoundToAxis(axisName, rig) || this.dirBindingDL.IsBoundToAxis(axisName, rig) || this.dirBindingUL.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode keyCode, InputRig rig)
  {
    if (!this.enabled)
      return false;
    if (this.dirBindingN.IsBoundToKey(keyCode, rig) || this.dirBindingAny.IsBoundToKey(keyCode, rig) || this.dirBindingU.IsBoundToKey(keyCode, rig) || this.dirBindingR.IsBoundToKey(keyCode, rig) || this.dirBindingD.IsBoundToKey(keyCode, rig) || this.dirBindingL.IsBoundToKey(keyCode, rig))
      return true;
    if (!this.bindDiagonals)
      return false;
    return this.dirBindingUR.IsBoundToKey(keyCode, rig) || this.dirBindingDR.IsBoundToKey(keyCode, rig) || this.dirBindingDL.IsBoundToKey(keyCode, rig) || this.dirBindingUL.IsBoundToKey(keyCode, rig);
  }

  public enum BindMode
  {
    Normal,
    OnChange,
    OnRelease,
    OriginalOnStart,
    OriginalUntilRelease,
    OriginalUntilChange,
  }
}
