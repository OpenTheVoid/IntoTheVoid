// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.SlowMo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class SlowMo : MonoBehaviour
{
  public KeyCode[] keyCodes;
  public bool mouse0;
  public bool mouse1;
  public float slowMoTimeScale = 0.3f;

  private void Update() => Time.timeScale = this.IsSlowMotion() ? this.slowMoTimeScale : 1f;

  private bool IsSlowMotion()
  {
    if (this.mouse0 && Input.GetMouseButton(0) || this.mouse1 && Input.GetMouseButton(1))
      return true;
    for (int index = 0; index < this.keyCodes.Length; ++index)
    {
      if (Input.GetKey(this.keyCodes[index]))
        return true;
    }
    return false;
  }
}
