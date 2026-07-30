// Decompiled with JetBrains decompiler
// Type: TPSFramework.MapIconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPSFramework;

public class MapIconObject : CommonEntityObject
{
  private bool _lastShow;
  private RectTransform iconRect;
  private RectTransform arrowRect;

  protected internal override void OnInit(object userData)
  {
    base.OnInit(userData);
    if ((Object) this.arrowRect == (Object) null)
    {
      this.arrowRect = this.transform.Find("Root/Arrow")?.GetComponent<RectTransform>();
      if ((bool) (Object) this.arrowRect)
      {
        this.arrowRect.gameObject.UICustomActiveWithCache(false);
        this._lastShow = false;
      }
    }
    if (!((Object) this.iconRect == (Object) null))
      return;
    this.iconRect = this.transform.Find("Root/Icon")?.GetComponent<RectTransform>();
  }

  protected internal override void OnRecycle()
  {
    this._lastShow = false;
    this.OnObjectRecycle();
  }

  protected override void OnHideSetParent()
  {
  }

  public Vector2 CalculateIconHW(Vector3 localScale)
  {
    return !(bool) (Object) this.iconRect ? Vector2.zero : new Vector2(this.iconRect.rect.width * localScale.x, this.iconRect.rect.height * localScale.y);
  }

  public Vector2 CalculateArrowHW(Vector3 localScale)
  {
    return !(bool) (Object) this.arrowRect ? Vector2.zero : new Vector2(this.arrowRect.rect.width * localScale.x, this.arrowRect.rect.height * localScale.y);
  }

  public void UpdateArrow(Vector3 dir)
  {
    if (!(bool) (Object) this.arrowRect)
      return;
    bool bActive = (double) dir.sqrMagnitude > 0.0099999997764825821;
    if (this._lastShow != bActive)
    {
      this._lastShow = bActive;
      this.arrowRect.gameObject.UICustomActive(bActive);
      if ((bool) (Object) this.iconRect)
        this.iconRect.gameObject.UICustomActiveWithCache(!bActive);
    }
    if (!bActive)
      return;
    this.arrowRect.eulerAngles = new Vector3(0.0f, 0.0f, Vector3.SignedAngle(dir, (Vector3) Vector2.right, Vector3.back));
  }
}
