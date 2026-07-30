// Decompiled with JetBrains decompiler
// Type: BF_FxOnMouseClick
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class BF_FxOnMouseClick : MonoBehaviour
{
  private Camera mainCam;
  public ParticleSystem ps;
  public ParticleSystem psRightClick;

  private void Start() => this.mainCam = this.GetComponent<Camera>();

  private void Update()
  {
    if (Input.GetMouseButton(0))
    {
      Ray ray = this.mainCam.ScreenPointToRay(Input.mousePosition);
      Debug.DrawRay(this.transform.position, ray.direction);
      RaycastHit hitInfo;
      if (Physics.Raycast(ray, out hitInfo, 100f))
      {
        if (!this.ps.isEmitting)
          this.ps.Play();
        ((Component) this.ps).transform.position = hitInfo.point;
      }
    }
    else
      this.ps.Stop();
    if (Input.GetMouseButton(1))
    {
      Ray ray = this.mainCam.ScreenPointToRay(Input.mousePosition);
      Debug.DrawRay(this.transform.position, ray.direction);
      RaycastHit hitInfo;
      if (!Physics.Raycast(ray, out hitInfo, 100f))
        return;
      if (!this.psRightClick.isEmitting)
        this.psRightClick.Play();
      ((Component) this.psRightClick).transform.position = hitInfo.point;
    }
    else
      this.psRightClick.Stop();
  }
}
