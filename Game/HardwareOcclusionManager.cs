// Decompiled with JetBrains decompiler
// Type: HardwareOcclusionManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class HardwareOcclusionManager : MonoBehaviour
{
  private HardwareOcclusion _HardwareOcclusion;
  private bool _State = true;

  private void Start() => this._HardwareOcclusion = this.GetComponent<HardwareOcclusion>();

  private void OnApplicationFocus(bool hasFocus)
  {
    if (this._State == hasFocus || !(bool) (Object) this._HardwareOcclusion)
      return;
    this._HardwareOcclusion.enabled = hasFocus;
    this._State = hasFocus;
  }
}
