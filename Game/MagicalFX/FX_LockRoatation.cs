// Decompiled with JetBrains decompiler
// Type: MagicalFX.FX_LockRoatation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MagicalFX;

public class FX_LockRoatation : MonoBehaviour
{
  public bool posX = true;
  public bool posY = true;
  public bool posZ = true;
  private Quaternion rotation;

  private void Awake() => this.rotation = this.transform.rotation;

  private void LateUpdate()
  {
    this.transform.rotation = this.rotation;
    if (this.posX)
      this.transform.rotation = Quaternion.Euler(this.rotation.x, this.transform.position.y, this.transform.position.z);
    if (this.posY)
      this.transform.rotation = Quaternion.Euler(this.transform.position.x, this.rotation.y, this.transform.position.z);
    if (!this.posZ)
      return;
    this.transform.rotation = Quaternion.Euler(this.transform.position.x, this.transform.position.y, this.rotation.z);
  }
}
