// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Integrations.ControlFreak.ControlFreakInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.UltimateCharacterController.Input;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Integrations.ControlFreak;

public class ControlFreakInput : PlayerInput
{
  [Tooltip("Hide all controls when non in gameplay mode?")]
  public bool m_HideAllTouchControlsWhenNotInGameplay = true;
  [Tooltip("Rig Switch used to disable gameplay-only controls.")]
  public string m_NonGameplaySwitchName = "Non-Gameplay";

  protected override bool GetButtonInternal(string name) => CF2Input.GetButton(name);

  protected override bool GetButtonDownInternal(string name) => CF2Input.GetButtonDown(name);

  protected override object GetCDSpriteBaseInternal(string name)
  {
    return (object) CF2Input.GetCDSpriteBase(name);
  }

  protected override bool GetButtonUpInternal(string name) => CF2Input.GetButtonUp(name);

  protected override float GetAxisInternal(string name) => CF2Input.GetAxis(name);

  protected override float GetAxisRawInternal(string name)
  {
    if ((Object) CF2Input.activeRig == (Object) null)
      return 0.0f;
    if (name != this.m_HorizontalLookInputName && name != this.m_VerticalLookInputName)
      return CF2Input.GetAxisRaw(name);
    InputRig.AxisConfig axisConfig = CF2Input.activeRig.GetAxisConfig(name);
    if (axisConfig == null)
      return 0.0f;
    double scale = (double) axisConfig.scale;
    return CF2Input.GetAxisRaw(name);
  }

  public override Vector2 GetMousePosition() => (Vector2) Vector3.zero;

  public override bool IsPointerOverUI() => false;

  protected override void EnableGameplayInput(bool enable)
  {
    base.EnableGameplayInput(enable);
    int num = (Object) CF2Input.activeRig != (Object) null ? 1 : 0;
  }
}
