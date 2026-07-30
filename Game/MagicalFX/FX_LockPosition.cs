// Decompiled with JetBrains decompiler
// Type: MagicalFX.FX_LockPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MagicalFX;

public class FX_LockPosition : MonoBehaviour
{
  private Vector3 position;
  public bool posX = true;
  public bool posY = true;
  public bool posZ = true;

  private void Awake() => this.position = this.transform.position;

  private void LateUpdate()
  {
    if (this.posX)
      this.transform.position = new Vector3(this.position.x, this.transform.position.y, this.transform.position.z);
    if (this.posY)
      this.transform.position = new Vector3(this.transform.position.x, this.position.y, this.transform.position.z);
    if (!this.posZ)
      return;
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, this.position.z);
  }
}
