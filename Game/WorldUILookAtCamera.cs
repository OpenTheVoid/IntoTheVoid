// Decompiled with JetBrains decompiler
// Type: WorldUILookAtCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class WorldUILookAtCamera : MonoBehaviour
{
  private Transform _cameraTrans;

  public void SetCamera(Transform cameraTrans) => this._cameraTrans = cameraTrans;

  private void Update()
  {
    if ((Object) this._cameraTrans == (Object) null)
      return;
    this.transform.transform.rotation = Quaternion.LookRotation(this.transform.position - this._cameraTrans.transform.position);
  }
}
