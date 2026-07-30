// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.InputBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public abstract class InputBase
{
  protected PlayerInput m_PlayerInput;

  public void Initialize(PlayerInput playerInput) => this.m_PlayerInput = playerInput;

  public abstract bool GetButton(string name, InputBase.ButtonAction action);

  public abstract float GetAxis(string name);

  public abstract float GetAxisRaw(string axisName);

  public enum ButtonAction
  {
    GetButton,
    GetButtonDown,
    GetButtonUp,
  }
}
