// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace UI.ThreeDimensional;

[RequireComponent(typeof (RectTransform))]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class UIObject3DImage : Image, ILayoutElement
{
  void ILayoutElement.CalculateLayoutInputHorizontal()
  {
  }

  void ILayoutElement.CalculateLayoutInputVertical()
  {
  }

  float ILayoutElement.flexibleHeight => 1f;

  float ILayoutElement.flexibleWidth => 1f;

  int ILayoutElement.layoutPriority => -1;

  float ILayoutElement.minHeight => 0.0f;

  float ILayoutElement.minWidth => 0.0f;

  float ILayoutElement.preferredHeight => 0.0f;

  float ILayoutElement.preferredWidth => 0.0f;
}
