// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.LookAtCameraTextDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Guirao.UltimateTextDamage;

public class LookAtCameraTextDamage : MonoBehaviour
{
  public Transform trCamera;

  private void LateUpdate()
  {
    if ((Object) this.trCamera == (Object) null)
      return;
    this.transform.rotation = Quaternion.LookRotation(((this.trCamera.position - this.transform.position) with
    {
      y = 0.0f
    }).normalized);
  }
}
