// Decompiled with JetBrains decompiler
// Type: TPS.Utility.ScrollRectContentAnchorController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.Utility;

[RequireComponent(typeof (ScrollRect))]
public class ScrollRectContentAnchorController : MonoBehaviour
{
  [Header("设置")]
  [Tooltip("是否以高度为基准进行判断（默认以宽度为基准）")]
  public bool useHeightAsReference;
  [SerializeField]
  [Tooltip("是否在Update中持续检查")]
  private bool isUpdate;
  private ScrollRect _scrollRect;
  private RectTransform _viewportRect;
  private RectTransform _contentRect;
  private float _lastViewportSize;
  private float _lastContentSize;

  private void Awake()
  {
    this._scrollRect = this.GetComponent<ScrollRect>();
    if (!(bool) (Object) this._scrollRect)
    {
      this.enabled = false;
    }
    else
    {
      this._viewportRect = this._scrollRect.viewport;
      if (!(bool) (Object) this._viewportRect)
      {
        this.enabled = false;
      }
      else
      {
        this._contentRect = this._scrollRect.content;
        if ((bool) (Object) this._contentRect)
          return;
        this.enabled = false;
      }
    }
  }

  private void Start() => this.AdjustContentAnchor();

  private void Update()
  {
    if (!this.isUpdate)
      return;
    this.CheckAndAdjust();
  }

  private void CheckAndAdjust()
  {
    float a1 = this.useHeightAsReference ? this.GetViewportHeight() : this.GetViewportWidth();
    float a2 = this.useHeightAsReference ? this.GetContentHeight() : this.GetContentWidth();
    if (Mathf.Approximately(a1, this._lastViewportSize) && Mathf.Approximately(a2, this._lastContentSize))
      return;
    this.AdjustContentAnchor();
    this._lastViewportSize = a1;
    this._lastContentSize = a2;
  }

  private void AdjustContentAnchor()
  {
    if (!(bool) (Object) this._contentRect || !(bool) (Object) this._viewportRect)
      return;
    float num1 = this.useHeightAsReference ? this.GetViewportHeight() : this.GetViewportWidth();
    float num2 = this.useHeightAsReference ? this.GetContentHeight() : this.GetContentWidth();
    if (this.useHeightAsReference)
    {
      if ((double) num2 <= (double) num1)
      {
        this._contentRect.anchorMin = new Vector2(0.5f, 0.5f);
        this._contentRect.anchorMax = new Vector2(0.5f, 0.5f);
        this._contentRect.pivot = new Vector2(0.5f, 0.5f);
      }
      else
      {
        this._contentRect.anchorMin = new Vector2(0.5f, 1f);
        this._contentRect.anchorMax = new Vector2(0.5f, 1f);
        this._contentRect.pivot = new Vector2(0.5f, 1f);
      }
    }
    else if ((double) num2 <= (double) num1)
    {
      this._contentRect.anchorMin = new Vector2(0.5f, 0.5f);
      this._contentRect.anchorMax = new Vector2(0.5f, 0.5f);
      this._contentRect.pivot = new Vector2(0.5f, 0.5f);
    }
    else
    {
      this._contentRect.anchorMin = new Vector2(0.0f, 0.5f);
      this._contentRect.anchorMax = new Vector2(0.0f, 0.5f);
      this._contentRect.pivot = new Vector2(0.0f, 0.5f);
    }
    this._lastViewportSize = num1;
    this._lastContentSize = num2;
  }

  private float GetViewportWidth() => this._viewportRect.rect.width;

  private float GetViewportHeight() => this._viewportRect.rect.height;

  private float GetContentWidth() => this._contentRect.rect.width;

  private float GetContentHeight() => this._contentRect.rect.height;

  public void ManualAdjust() => this.AdjustContentAnchor();

  public void ManualCheckAndAdjust() => this.CheckAndAdjust();

  public void SetReferenceMode(bool useHeight)
  {
    if (this.useHeightAsReference == useHeight)
      return;
    this.useHeightAsReference = useHeight;
    this.AdjustContentAnchor();
  }

  public void SetContinuousCheck(bool continuous) => this.isUpdate = continuous;
}
