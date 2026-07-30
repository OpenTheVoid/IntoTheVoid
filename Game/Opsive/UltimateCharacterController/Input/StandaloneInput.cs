// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.StandaloneInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public class StandaloneInput : InputBase
{
  public override bool GetButton(string name, InputBase.ButtonAction action)
  {
    switch (action)
    {
      case InputBase.ButtonAction.GetButton:
        return UnityEngine.Input.GetButton(name);
      case InputBase.ButtonAction.GetButtonDown:
        return UnityEngine.Input.GetButtonDown(name);
      case InputBase.ButtonAction.GetButtonUp:
        return UnityEngine.Input.GetButtonUp(name);
      default:
        return false;
    }
  }

  public override float GetAxis(string name) => UnityEngine.Input.GetAxis(name);

  public override float GetAxisRaw(string name) => UnityEngine.Input.GetAxisRaw(name);
}
