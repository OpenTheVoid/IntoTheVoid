// Decompiled with JetBrains decompiler
// Type: FX_LookAtCam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FX_LookAtCam : MonoBehaviour
{
  private Transform _camera;
  public bool LockY;
  private Vector3 rot;

  private void Start()
  {
    this._camera = Camera.main.transform;
    this.rot = this.transform.eulerAngles;
  }

  private void Update()
  {
    if (!this.LockY)
      this.transform.LookAt(this._camera);
    else
      this.transform.LookAt(this._camera);
    this.transform.eulerAngles = new Vector3(this.rot.x, this.transform.eulerAngles.y, this.rot.z);
  }
}
