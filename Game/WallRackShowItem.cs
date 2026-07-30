// Decompiled with JetBrains decompiler
// Type: WallRackShowItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class WallRackShowItem : MonoBehaviour
{
  private Color greenClr = new Color(0.293f, 0.67f, 0.269f, 0.22f);
  private Color redClr = new Color(0.774f, 0.252f, 0.299f, 0.227f);
  private SpriteRenderer gridSprit;
  private BoxCollider collider;
  private WeaponData _WeaponInfo;
  private GameObject _GridBG;
  private CommonEntityObject _EntityObj;
  private bool _BWrongState;

  public GameObject GridBG
  {
    get => this._GridBG;
    set
    {
      this._GridBG = value;
      this.gridSprit = this._GridBG.GetComponent<SpriteRenderer>();
    }
  }

  public WeaponData WeaponInfo
  {
    set
    {
      this._WeaponInfo = value;
      this.RefreshCollider();
    }
    get => this._WeaponInfo;
  }

  public CommonEntityObject EntityObj
  {
    set => this._EntityObj = value;
    get => this._EntityObj;
  }

  public bool BWrongState
  {
    get => this._BWrongState;
    set
    {
      this._BWrongState = value;
      this.SetWrongState(this._BWrongState);
    }
  }

  private void Awake()
  {
    this.collider = this.GetComponent<BoxCollider>();
    if ((Object) this.collider == (Object) null)
    {
      this.collider = this.gameObject.AddComponent<BoxCollider>();
      this.RefreshCollider();
    }
    this.collider.isTrigger = true;
  }

  private void RefreshCollider()
  {
    if (!(bool) (Object) this.collider || this.WeaponInfo == null)
      return;
    Vector3 localScale = this.transform.localScale;
    this.collider.size = new Vector3(0.2f, (float) ((double) this.WeaponInfo.YCount * 0.05000000074505806 / ((double) localScale.y * 1.0)), (float) ((double) this.WeaponInfo.XCount * 0.05000000074505806 / ((double) localScale.z * 1.0)));
  }

  public void HideEntity()
  {
    if ((bool) (Object) this.GridBG)
      this.GridBG.SetActive(false);
    if (!(bool) (Object) this.EntityObj)
      return;
    this.EntityObj.gameObject.SetActive(false);
  }

  public void ShowEntity()
  {
    if ((bool) (Object) this.GridBG)
      this.GridBG.SetActive(true);
    if (!(bool) (Object) this.EntityObj)
      return;
    this.EntityObj.gameObject.SetActive(true);
  }

  public void DestroyEntity()
  {
    EntityExtension.HideCommonEntity((BaseObject) this.EntityObj);
    if (!(bool) (Object) this.GridBG)
      return;
    Object.Destroy((Object) this.GridBG);
  }

  public void ShowGridSprite(bool bShow) => this.gridSprit.enabled = bShow;

  public void SetWrongState(bool bWrong)
  {
    this._BWrongState = bWrong;
    if (!((Object) this.gridSprit != (Object) null))
      return;
    this.gridSprit.color = bWrong ? this.redClr : this.greenClr;
  }
}
