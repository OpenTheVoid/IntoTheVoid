// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.FancyGridViewContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class FancyGridViewContext : 
  IFancyGridViewContext,
  IFancyScrollRectContext,
  IFancyCellGroupContext
{
  ScrollDirection IFancyScrollRectContext.ScrollDirection { get; set; }

  Func<(float ScrollSize, float ReuseMargin)> IFancyScrollRectContext.CalculateScrollSize { get; set; }

  GameObject IFancyCellGroupContext.CellTemplate { get; set; }

  Func<int> IFancyCellGroupContext.GetGroupCount { get; set; }

  Func<float> IFancyGridViewContext.GetStartAxisSpacing { get; set; }

  Func<float> IFancyGridViewContext.GetCellSize { get; set; }
}
