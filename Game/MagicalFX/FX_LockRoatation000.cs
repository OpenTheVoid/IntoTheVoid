// Decompiled with JetBrains decompiler
// Type: MagicalFX.FX_LockRoatation000
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MagicalFX;

public class FX_LockRoatation000 : MonoBehaviour
{
  private Quaternion rotation;

  private void Awake() => this.rotation = this.transform.rotation;

  private void LateUpdate() => this.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
}
