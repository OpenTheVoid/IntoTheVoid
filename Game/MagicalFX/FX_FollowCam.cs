// Decompiled with JetBrains decompiler
// Type: MagicalFX.FX_FollowCam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MagicalFX;

public class FX_FollowCam : MonoBehaviour
{
  private Transform m_camera;
  private Vector3 position;
  private Vector3 cam;

  private void Awake() => this.position = this.transform.position;

  private void Update()
  {
    if ((Object) this.m_camera == (Object) null || (Object) this.m_camera.gameObject == (Object) null)
      this.m_camera = Camera.main.transform;
    this.cam = this.m_camera.position;
    this.transform.position = new Vector3(this.cam.x, this.position.y, this.cam.z);
  }
}
