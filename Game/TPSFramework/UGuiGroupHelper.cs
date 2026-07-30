// Decompiled with JetBrains decompiler
// Type: TPSFramework.UGuiGroupHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public class UGuiGroupHelper : UIGroupHelperBase
{
  public const int DepthFactor = 10000;
  private int m_Depth;
  private Canvas m_CachedCanvas;

  public override void SetDepth(int depth)
  {
    this.m_Depth = depth;
    this.m_CachedCanvas.overrideSorting = true;
    this.m_CachedCanvas.sortingOrder = 10000 * depth;
  }

  private void Awake()
  {
    this.m_CachedCanvas = this.gameObject.GetOrAddComponent<Canvas>();
    this.gameObject.GetOrAddComponent<GraphicRaycaster>();
  }

  private void Start()
  {
    this.m_CachedCanvas.overrideSorting = true;
    this.m_CachedCanvas.sortingOrder = 10000 * this.m_Depth;
    RectTransform component = this.GetComponent<RectTransform>();
    component.anchorMin = Vector2.zero;
    component.anchorMax = Vector2.one;
    component.anchoredPosition = Vector2.zero;
    component.sizeDelta = Vector2.zero;
  }
}
