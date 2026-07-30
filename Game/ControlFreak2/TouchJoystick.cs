// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchJoystick
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchJoystick : DynamicTouchControl
{
  public JoystickConfig config;
  private JoystickState state;
  public DigitalBinding pressBinding;
  public JoystickStateBinding joyStateBinding;
  public bool emulateTouchPressure;
  public AxisBinding touchPressureBinding;

  public TouchJoystick()
  {
    this.joyStateBinding = new JoystickStateBinding();
    this.pressBinding = new DigitalBinding();
    this.emulateTouchPressure = true;
    this.touchPressureBinding = new AxisBinding();
    this.centerWhenFollowing = false;
    this.config = new JoystickConfig();
    this.state = new JoystickState(this.config);
  }

  protected override void OnInitControl()
  {
    base.OnInitControl();
    this.ResetControl();
  }

  public Vector2 GetVector() => this.state.GetVector();

  public Vector2 GetVectorRaw() => this.state.GetVectorRaw();

  public Dir GetDir() => this.state.GetDir();

  public JoystickState GetState() => this.state;

  public override void ResetControl()
  {
    base.ResetControl();
    this.ReleaseAllTouches();
    this.touchStateWorld.Reset();
    this.touchStateScreen.Reset();
    this.touchStateOriented.Reset();
    this.state.Reset();
  }

  protected override void OnUpdateControl()
  {
    base.OnUpdateControl();
    if (this.touchStateWorld.PressedRaw())
      this.state.ApplyUnclampedVec(this.WorldToNormalizedPos(this.touchStateWorld.GetCurPosSmooth(), this.GetOriginOffset(), out Vector2 _));
    this.state.Update();
    if (!this.IsActive())
      return;
    this.SyncRigState();
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    return this.pressBinding.IsBoundToAxis(axisName, rig) || this.touchPressureBinding.IsBoundToAxis(axisName, rig) || this.joyStateBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode key, InputRig rig)
  {
    return this.pressBinding.IsBoundToKey(key, rig) || this.touchPressureBinding.IsBoundToKey(key, rig) || this.joyStateBinding.IsBoundToKey(key, rig);
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    Object undoObject,
    string parentMenuPath)
  {
    descList.Add((InputBindingBase) this.pressBinding, "Press", parentMenuPath, (Object) this);
    descList.Add(this.touchPressureBinding, InputRig.InputSource.Analog, "Touch Pressure", parentMenuPath, (Object) this);
    descList.Add((InputBindingBase) this.joyStateBinding, "Joy State", parentMenuPath, (Object) this);
  }

  public override bool IsUsingKeyForEmulation(KeyCode key) => false;

  private void SyncRigState()
  {
    if (this.Pressed())
    {
      this.pressBinding.Sync(true, this.rig);
      if (this.IsTouchPressureSensitive())
        this.touchPressureBinding.SyncFloat(this.GetTouchPressure(), InputRig.InputSource.Analog, this.rig);
      else if (this.emulateTouchPressure)
        this.touchPressureBinding.SyncFloat(1f, InputRig.InputSource.Digital, this.rig);
    }
    this.joyStateBinding.SyncJoyState(this.state, this.rig);
  }
}
