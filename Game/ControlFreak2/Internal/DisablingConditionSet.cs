// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.DisablingConditionSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class DisablingConditionSet
{
  public DisablingConditionSet.MobileModeRelation mobileModeRelation;
  public bool disableWhenTouchScreenInactive;
  public bool disableWhenCursorIsUnlocked;
  public List<DisablingConditionSet.DisablingRigSwitch> switchList;
  [NonSerialized]
  private InputRig rig;

  public DisablingConditionSet(InputRig rig)
  {
    this.rig = rig;
    this.switchList = new List<DisablingConditionSet.DisablingRigSwitch>(32 /*0x20*/);
    this.mobileModeRelation = DisablingConditionSet.MobileModeRelation.EnabledOnlyInMobileMode;
    this.disableWhenTouchScreenInactive = true;
    this.disableWhenCursorIsUnlocked = false;
  }

  public void SetRig(InputRig rig) => this.rig = rig;

  public bool IsInEffect()
  {
    return this.mobileModeRelation != DisablingConditionSet.MobileModeRelation.AlwaysEnabled && (CF2Input.IsInMobileMode() ? (this.mobileModeRelation == DisablingConditionSet.MobileModeRelation.DisabledInMobileMode ? 1 : 0) : (this.mobileModeRelation == DisablingConditionSet.MobileModeRelation.EnabledOnlyInMobileMode ? 1 : 0)) != 0 || !((UnityEngine.Object) this.rig == (UnityEngine.Object) null) && (this.disableWhenTouchScreenInactive && this.rig.AreTouchControlsSleeping() || this.disableWhenCursorIsUnlocked && !CFScreen.lockCursor || this.IsDisabledByRigSwitches());
  }

  public bool IsDisabledByRigSwitches()
  {
    if ((UnityEngine.Object) this.rig == (UnityEngine.Object) null)
      return false;
    for (int index = 0; index < this.switchList.Count; ++index)
    {
      if (this.switchList[index].IsInEffect(this.rig))
        return true;
    }
    return false;
  }

  public enum MobileModeRelation
  {
    EnabledOnlyInMobileMode,
    DisabledInMobileMode,
    AlwaysEnabled,
  }

  [Serializable]
  public class DisablingRigSwitch
  {
    public string name;
    public bool disableWhenSwitchIsOff;
    private int cachedId;

    public DisablingRigSwitch() => this.name = "";

    public DisablingRigSwitch(string name) => this.name = name;

    public bool IsInEffect(InputRig rig)
    {
      return rig.rigSwitches.GetSwitchState(this.name, ref this.cachedId, this.disableWhenSwitchIsOff) != this.disableWhenSwitchIsOff;
    }
  }
}
