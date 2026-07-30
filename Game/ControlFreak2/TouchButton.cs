// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchButton : DynamicTouchControl, IBindingContainer
{
  public bool toggle;
  public TouchButton.ToggleOnAction toggleOnAction;
  public TouchButton.ToggleOffAction toggleOffAction;
  public bool toggleOffWhenHiding;
  public bool autoToggleOff;
  public float autoToggleOffTimeOut;
  public bool linkToggleToRigSwitch;
  public string toggleRigSwitchName;
  private int toggleRigSwitchId;
  public DigitalBinding pressBinding;
  public DigitalBinding toggleOnlyBinding;
  public bool emulateTouchPressure;
  public AxisBinding touchPressureBinding;
  private bool toggledCur;
  private bool toggledPrev;
  private bool curTouchToggledOn;
  private float elapsedSinceToggled;

  public TouchButton()
  {
    this.pressBinding = new DigitalBinding();
    this.toggleOnlyBinding = new DigitalBinding();
    this.emulateTouchPressure = true;
    this.touchPressureBinding = new AxisBinding();
    this.centerWhenFollowing = true;
    this.toggleOnAction = TouchButton.ToggleOnAction.OnPress;
    this.toggleOffAction = TouchButton.ToggleOffAction.OnRelease;
    this.autoToggleOff = false;
    this.autoToggleOffTimeOut = 1f;
  }

  public bool Toggled() => this.toggledCur;

  public bool JustToggled() => this.toggledCur && !this.toggledPrev;

  public bool JustUntoggled() => !this.toggledCur && this.toggledPrev;

  public bool PressedOrToggled() => this.Pressed() || this.Toggled();

  protected override void OnInitControl()
  {
    base.OnInitControl();
    if (this.toggle && this.linkToggleToRigSwitch && (Object) this.rig != (Object) null)
      this.ChangeToggleState(this.rig.GetSwitchState(this.toggleRigSwitchName, ref this.toggleRigSwitchId, false), false);
    this.ResetControl();
  }

  public override void ResetControl()
  {
    base.ResetControl();
    this.ReleaseAllTouches();
    this.touchStateWorld.Reset();
    this.touchStateScreen.Reset();
    this.touchStateOriented.Reset();
  }

  protected override void OnUpdateControl()
  {
    base.OnUpdateControl();
    this.toggledPrev = this.toggledCur;
    if (!this.toggle)
    {
      this.toggledCur = false;
    }
    else
    {
      bool flag = false;
      if (!this.Toggled())
      {
        if (this.toggleOnAction == TouchButton.ToggleOnAction.OnPress)
        {
          if (this.touchStateWorld.JustPressedRaw())
          {
            flag = true;
            this.curTouchToggledOn = true;
          }
        }
        else if (this.toggleOnAction == TouchButton.ToggleOnAction.OnRelease && !this.curTouchToggledOn && this.touchStateWorld.JustReleasedRaw())
        {
          flag = true;
          this.curTouchToggledOn = false;
        }
      }
      else if (this.toggleOffAction == TouchButton.ToggleOffAction.OnPress)
      {
        if (this.touchStateWorld.JustPressedRaw())
        {
          flag = true;
          this.curTouchToggledOn = true;
        }
      }
      else if (this.toggleOffAction == TouchButton.ToggleOffAction.OnRelease && !this.curTouchToggledOn && this.touchStateWorld.JustReleasedRaw())
      {
        flag = true;
        this.curTouchToggledOn = false;
      }
      if (!this.touchStateWorld.PressedRaw())
        this.curTouchToggledOn = false;
      if (flag)
        this.ChangeToggleState(!this.toggledCur);
      else if (this.toggle && this.linkToggleToRigSwitch)
        this.ChangeToggleState(this.rig.rigSwitches.GetSwitchState(this.toggleRigSwitchName, ref this.toggleRigSwitchId, this.toggledCur), false);
      if (this.Toggled() && (this.autoToggleOff || this.toggleOffAction == TouchButton.ToggleOffAction.OnTimeout))
      {
        if (this.Pressed())
          this.elapsedSinceToggled = 0.0f;
        else if ((double) (this.elapsedSinceToggled += CFUtils.realDeltaTime) > (double) this.autoToggleOffTimeOut)
          this.ChangeToggleState(false);
      }
    }
    if (!this.IsActive())
      return;
    this.SyncRigState();
  }

  public void ChangeToggleState(bool toggleState, bool syncRigSwitch = true)
  {
    this.toggledCur = toggleState;
    this.elapsedSinceToggled = 0.0f;
    if (!syncRigSwitch || !this.linkToggleToRigSwitch || !((Object) this.rig != (Object) null))
      return;
    this.rig.rigSwitches.SetSwitchState(this.toggleRigSwitchName, ref this.toggleRigSwitchId, toggleState);
  }

  public void ForceSyncRigState(bool state)
  {
    this.pressBinding.Sync(true, this.rig);
    if (this.IsTouchPressureSensitive())
    {
      this.touchPressureBinding.SyncFloat(this.GetTouchPressure(), InputRig.InputSource.Analog, this.rig);
    }
    else
    {
      if (!this.emulateTouchPressure)
        return;
      this.touchPressureBinding.SyncFloat(1f, InputRig.InputSource.Digital, this.rig);
    }
  }

  private void SyncRigState()
  {
    if (this.PressedOrToggled())
      this.pressBinding.Sync(true, this.rig);
    this.toggleOnlyBinding.Sync(this.Toggled(), this.rig);
    if (!this.Pressed())
      return;
    if (this.IsTouchPressureSensitive())
    {
      this.touchPressureBinding.SyncFloat(this.GetTouchPressure(), InputRig.InputSource.Analog, this.rig);
    }
    else
    {
      if (!this.emulateTouchPressure)
        return;
      this.touchPressureBinding.SyncFloat(1f, InputRig.InputSource.Digital, this.rig);
    }
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    Object undoObject,
    string parentMenuPath)
  {
    descList.Add((InputBindingBase) this.pressBinding, "Press", parentMenuPath, (Object) this);
    descList.Add(this.touchPressureBinding, InputRig.InputSource.Analog, "Touch Pressure", parentMenuPath, (Object) this);
    if (!this.toggle && !descList.addUnusedBindings)
      return;
    descList.Add((InputBindingBase) this.toggleOnlyBinding, "Toggle", parentMenuPath, (Object) this);
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    return this.pressBinding.IsBoundToAxis(axisName, rig) || this.touchPressureBinding.IsBoundToAxis(axisName, rig) || this.toggleOnlyBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode key, InputRig rig)
  {
    return this.pressBinding.IsBoundToKey(key, rig) || this.touchPressureBinding.IsBoundToKey(key, rig) || this.toggleOnlyBinding.IsBoundToKey(key, rig);
  }

  public override void ReleaseAllTouches()
  {
    base.ReleaseAllTouches();
    this.ChangeToggleState(false, this.toggleOffWhenHiding);
  }

  public void SetCD(TouchButtonCDSpriteBase a) => this.cdSpriteBase = a;

  public void RemoveCD(TouchButtonCDSpriteBase a)
  {
    this.cdSpriteBase = (TouchButtonCDSpriteBase) null;
  }

  public enum ToggleOnAction
  {
    OnPress,
    OnRelease,
  }

  public enum ToggleOffAction
  {
    OnPress,
    OnRelease,
    OnTimeout,
  }
}
