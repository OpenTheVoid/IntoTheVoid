// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ControllerManagerObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

public class ControllerManagerObject : MonoBehaviour
{
  [SerializeField]
  private GameObject targetObject;
  [SerializeField]
  private ControllerManagerObject.ObjectType objectType = ControllerManagerObject.ObjectType.Gamepad;

  private void Start()
  {
    if ((Object) ControllerManager.instance == (Object) null)
      return;
    if ((Object) this.targetObject == (Object) null)
      this.targetObject = this.gameObject;
    if (this.objectType == ControllerManagerObject.ObjectType.Gamepad)
    {
      ControllerManager.instance.gamepadObjects.Add(this.targetObject);
    }
    else
    {
      if (this.objectType != ControllerManagerObject.ObjectType.Keyboard)
        return;
      ControllerManager.instance.keyboardObjects.Add(this.targetObject);
    }
  }

  public enum ObjectType
  {
    Keyboard,
    Gamepad,
  }
}
