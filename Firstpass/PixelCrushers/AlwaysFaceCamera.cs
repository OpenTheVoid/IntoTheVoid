// Decompiled with JetBrains decompiler
// Type: PixelCrushers.AlwaysFaceCamera
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class AlwaysFaceCamera : MonoBehaviour
{
  [Tooltip("Leave Y rotation untouched.")]
  [SerializeField]
  private bool m_yAxisOnly;
  [Tooltip("Flip 180 degrees.")]
  [SerializeField]
  private bool m_rotate180;
  private Camera m_mainCamera;

  public bool yAxisOnly
  {
    get => this.m_yAxisOnly;
    set => this.m_yAxisOnly = value;
  }

  public bool rotate180
  {
    get => this.m_rotate180;
    set => this.m_rotate180 = value;
  }

  private void Update()
  {
    if ((Object) this.m_mainCamera == (Object) null)
      this.m_mainCamera = Camera.main;
    if ((Object) this.m_mainCamera == (Object) null)
      return;
    if (this.rotate180)
    {
      if (this.yAxisOnly)
        this.transform.rotation = Quaternion.Euler(this.transform.rotation.eulerAngles.x, (this.m_mainCamera.transform.rotation.eulerAngles + 180f * Vector3.up).y, this.transform.rotation.eulerAngles.x);
      else
        this.transform.rotation = Quaternion.LookRotation(-this.m_mainCamera.transform.forward, this.m_mainCamera.transform.up);
    }
    else if (this.yAxisOnly)
      this.transform.rotation = Quaternion.Euler(this.transform.rotation.eulerAngles.x, this.m_mainCamera.transform.rotation.eulerAngles.y, this.transform.rotation.eulerAngles.x);
    else
      this.transform.rotation = this.m_mainCamera.transform.rotation;
  }
}
