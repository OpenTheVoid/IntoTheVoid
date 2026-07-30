// Decompiled with JetBrains decompiler
// Type: WeaponClickEditManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class WeaponClickEditManager : MonoBehaviour
{
  [SerializeField]
  private Button btnRemove;
  [SerializeField]
  private Button btnRotate;
  [SerializeField]
  private RectTransform transDropDown;
  [SerializeField]
  private RectTransform rectTrans;
  private WallRackShowItem _ClickItem;
  private Canvas rootCanvas;

  public WallRackShowItem ClickItem
  {
    get => this._ClickItem;
    set => this._ClickItem = value;
  }

  private void Awake()
  {
    this.btnRemove.onClick.AddListener(new UnityAction(this.OnClickRemove));
    this.btnRotate.onClick.AddListener(new UnityAction(this.OnClickRotate));
    this.rootCanvas = this.transform.GetComponent<Canvas>();
    this.rootCanvas.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
  }

  private void Refresh()
  {
    int num = (Object) this.ClickItem == (Object) null ? 1 : 0;
  }

  public void ShowCanvas(Vector2 screenPointPos, WeaponData info)
  {
    this.transDropDown.gameObject.SetActive(true);
    Vector2 finalPos;
    if (!UGUITool.ScreenPointToLocalPoint(this.rectTrans, screenPointPos, Singleton<UICameraManager>.instance.uiCamera, out finalPos))
      return;
    Vector2 zero = Vector2.zero;
    float num1 = info.XCount % 2 != 0 ? (float) ((double) info.XCount * 0.5 * 27.149999618530273) : ((double) finalPos.x < 0.0 ? (float) (((double) math.floor((float) info.XCount * 0.5f) - 0.5) * 27.149999618530273) : (float) (((double) math.floor((float) info.XCount * 0.5f) - 0.5) * 27.149999618530273));
    float num2 = info.YCount % 2 != 0 ? (float) (((double) info.YCount * 0.5 + 1.5) * 27.149999618530273) : (float) (((double) math.floor((float) info.YCount * 0.5f) + 1.0) * 27.149999618530273);
    zero.x = (double) finalPos.x >= 0.0 ? -num1 : num1;
    zero.y = -num2;
    this.transDropDown.anchoredPosition = finalPos + zero;
  }

  public void HideCanvas() => this.transDropDown.gameObject.SetActive(false);

  public void OnClickRemove()
  {
    if (!((Object) this.ClickItem != (Object) null))
      return;
    Singleton<WeaponWallManager>.instance.EditWeaponItemId = this.ClickItem.WeaponInfo.seqID;
    Singleton<WeaponWallManager>.instance.OnRemoveWeapon(this.ClickItem.WeaponInfo.seqID);
  }

  public void OnClickRotate()
  {
    if (!((Object) this.ClickItem != (Object) null))
      return;
    Singleton<WeaponWallManager>.instance.EditWeaponItemId = this.ClickItem.WeaponInfo.seqID;
    Singleton<WeaponWallManager>.instance.RotateWeapon(this.ClickItem.WeaponInfo.seqID);
  }
}
