// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.TileSizeFitter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("Layout/Extensions/Tile Size Fitter")]
public class TileSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
  [SerializeField]
  private Vector2 m_Border = Vector2.zero;
  [SerializeField]
  private Vector2 m_TileSize = Vector2.zero;
  [NonSerialized]
  private RectTransform m_Rect;
  private DrivenRectTransformTracker m_Tracker;

  public Vector2 Border
  {
    get => this.m_Border;
    set
    {
      if (!SetPropertyUtility.SetStruct<Vector2>(ref this.m_Border, value))
        return;
      this.SetDirty();
    }
  }

  public Vector2 TileSize
  {
    get => this.m_TileSize;
    set
    {
      if (!SetPropertyUtility.SetStruct<Vector2>(ref this.m_TileSize, value))
        return;
      this.SetDirty();
    }
  }

  private RectTransform rectTransform
  {
    get
    {
      if ((UnityEngine.Object) this.m_Rect == (UnityEngine.Object) null)
        this.m_Rect = this.GetComponent<RectTransform>();
      return this.m_Rect;
    }
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.SetDirty();
  }

  protected override void OnDisable()
  {
    this.m_Tracker.Clear();
    LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
    base.OnDisable();
  }

  protected override void OnRectTransformDimensionsChange() => this.UpdateRect();

  private void UpdateRect()
  {
    if (!this.IsActive())
      return;
    this.m_Tracker.Clear();
    this.m_Tracker.Add((UnityEngine.Object) this, this.rectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition);
    this.rectTransform.anchorMin = Vector2.zero;
    this.rectTransform.anchorMax = Vector2.one;
    this.rectTransform.anchoredPosition = Vector2.zero;
    this.m_Tracker.Add((UnityEngine.Object) this, this.rectTransform, DrivenTransformProperties.SizeDelta);
    Vector2 vector2 = this.GetParentSize() - this.Border;
    if ((double) this.TileSize.x > 1.0 / 1000.0)
      vector2.x -= Mathf.Floor(vector2.x / this.TileSize.x) * this.TileSize.x;
    else
      vector2.x = 0.0f;
    if ((double) this.TileSize.y > 1.0 / 1000.0)
      vector2.y -= Mathf.Floor(vector2.y / this.TileSize.y) * this.TileSize.y;
    else
      vector2.y = 0.0f;
    this.rectTransform.sizeDelta = -vector2;
  }

  private Vector2 GetParentSize()
  {
    RectTransform parent = this.rectTransform.parent as RectTransform;
    return !(bool) (UnityEngine.Object) parent ? Vector2.zero : parent.rect.size;
  }

  public virtual void SetLayoutHorizontal()
  {
  }

  public virtual void SetLayoutVertical()
  {
  }

  protected void SetDirty()
  {
    if (!this.IsActive())
      return;
    this.UpdateRect();
  }
}
