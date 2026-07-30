// Decompiled with JetBrains decompiler
// Type: AppendedLevelItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class AppendedLevelItem : MonoBehaviour
{
  public Transform target;
  private Camera _mapCamera;
  private Camera _UICamera;
  [SerializeField]
  private bool updateEnable = true;
  private float minCameraY = GameConfigUtilities.CityMapCarmeraY[0];
  private float maxCameraY = GameConfigUtilities.CityMapCarmeraY[1];
  public float scaleFactor = 200f;
  public float scaleMin = 1f;
  public float scaleMax = 3f;
  public Vector3 offset = new Vector3(0.0f, 0.0f, 0.0f);

  private void Awake() => this._UICamera = Singleton<UICameraManager>.instance.uiCamera;

  public void SetMapCamera(Camera camera)
  {
    if (!((Object) camera != (Object) null))
      return;
    this._mapCamera = camera;
  }

  public void SetTargetParent(Transform trans) => this.target = trans;

  public void AdjustSize()
  {
    float num = math.lerp(this.scaleMin, this.scaleMax, 1f - math.clamp((float) (((double) this._mapCamera.transform.localPosition.y - (double) this.minCameraY) / ((double) this.maxCameraY - (double) this.minCameraY)), 0.0f, 1f));
    this.transform.localScale = new Vector3(num, num, num);
  }

  private void LateUpdate()
  {
    if (!((Object) this.target != (Object) null) || !this.updateEnable || !((Object) this._mapCamera != (Object) null))
      return;
    Vector3 screenPoint = this._mapCamera.WorldToScreenPoint(this.target.position);
    if ((Object) this._UICamera != (Object) null)
      this.transform.position = this._UICamera.ScreenToWorldPoint(screenPoint) with
      {
        z = 0.0f
      } + this.offset * this.transform.localScale.x;
    else
      Debug.LogError((object) "没有获取到UICamera>>>>>>>>>>>>>>");
    this.AdjustSize();
  }
}
