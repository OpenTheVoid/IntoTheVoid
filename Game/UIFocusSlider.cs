// Decompiled with JetBrains decompiler
// Type: UIFocusSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UIFocusSlider : BaseUIObject
{
  private const string BeHitAnimName = "Fade";
  private const string enoughAnimName = "Full";
  private Animation _animation;
  private Image _fileImg;
  private GameObject _fullImg;
  private Text _lvText;
  private Transform _lvGroup;
  private bool showFocus = true;
  private int maxLayer = -1;
  private int curLayer = -1;
  private Transform[] lvPoints;

  public override void OnObjectCreate()
  {
    this._lvText = this.transform.Find("Text")?.GetComponent<Text>();
    this._lvGroup = this.transform.Find("Level")?.transform;
    this._fileImg = this.GetComponent<Image>();
    this._fullImg = this.transform.Find("FullImage")?.gameObject;
    this._animation = this.GetComponentInChildren<Animation>();
    this._fileImg.fillAmount = 0.0f;
    this.SetLevelGroup();
    base.OnObjectCreate();
    this.gameObject.CustomActive(true);
  }

  private void SetLevelGroup()
  {
    if (!(bool) (Object) this._lvGroup)
      return;
    this.lvPoints = new Transform[this._lvGroup.childCount];
    for (int index = 0; index < this._lvGroup.childCount; ++index)
      this.lvPoints[index] = this._lvGroup.GetChild(index);
  }

  private void AddFocusPoint(float percent)
  {
    if (!(bool) (Object) this._fileImg)
      return;
    this._fileImg.fillAmount = percent;
    if (1.0 - (double) percent > 0.019999999552965164)
    {
      if ((bool) (Object) this._animation)
        this._animation.gameObject.CustomActive(false);
      if (!(bool) (Object) this._fullImg)
        return;
      this._fullImg.gameObject.CustomActive(false);
    }
    else
    {
      if ((bool) (Object) this._animation)
      {
        this._animation.gameObject.CustomActive(true);
        this._animation.Play("Full");
      }
      if (!(bool) (Object) this._fullImg)
        return;
      this._fullImg.gameObject.CustomActive(true);
    }
  }

  public void SetMaxLayer(int layer)
  {
    if (this.maxLayer == layer)
      return;
    this.maxLayer = layer;
    if (this.lvPoints == null)
      return;
    for (int index = 0; index < this.lvPoints.Length; ++index)
      this.lvPoints[index].gameObject.CustomActive(index < this.maxLayer);
  }

  public void SetCurLayer(int layer)
  {
    if (this.curLayer == layer)
      return;
    if (this.curLayer > this.maxLayer)
      LogManager.LogError($"层级设置出错 curLayer={this.curLayer} maxLayer={this.maxLayer}");
    this.curLayer = layer;
    if (this.lvPoints != null)
    {
      for (int index = 0; index < this.lvPoints.Length; ++index)
      {
        Transform lvPoint = this.lvPoints[index];
        if (lvPoint != null)
        {
          Transform transform = lvPoint.transform.Find("on");
          if (transform != null)
            transform.gameObject.CustomActive(index < this.curLayer);
        }
      }
    }
    this._lvText.text = this.curLayer.ToString() ?? "";
  }

  public void SetImgPercent(float num) => this.AddFocusPoint(num);

  public void SetShowFocus(bool isShow)
  {
    if (this.showFocus == isShow)
      return;
    this.showFocus = isShow;
    this.gameObject.CustomActive(isShow);
  }

  public void BeHit()
  {
    if ((double) this._fileImg.fillAmount <= 0.0 || !(bool) (Object) this._animation)
      return;
    this._animation.gameObject.CustomActive(true);
    this._animation.Play("Fade");
  }
}
