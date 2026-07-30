// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.MonoSpacing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Mono Spacing")]
[RequireComponent(typeof (Text))]
[RequireComponent(typeof (RectTransform))]
public class MonoSpacing : BaseMeshEffect
{
  [SerializeField]
  private float m_spacing;
  public float HalfCharWidth = 1f;
  public bool UseHalfCharWidth;
  private RectTransform rectTransform;
  private Text text;

  protected MonoSpacing()
  {
  }

  protected override void Awake()
  {
    this.text = this.GetComponent<Text>();
    if ((UnityEngine.Object) this.text == (UnityEngine.Object) null)
      Debug.LogWarning((object) "MonoSpacing: Missing Text component");
    else
      this.rectTransform = this.text.GetComponent<RectTransform>();
  }

  public float Spacing
  {
    get => this.m_spacing;
    set
    {
      if ((double) this.m_spacing == (double) value)
        return;
      this.m_spacing = value;
      if (!((UnityEngine.Object) this.graphic != (UnityEngine.Object) null))
        return;
      this.graphic.SetVerticesDirty();
    }
  }

  public override void ModifyMesh(VertexHelper vh)
  {
    if (!this.IsActive())
      return;
    List<UIVertex> uiVertexList = new List<UIVertex>();
    vh.GetUIVertexStream(uiVertexList);
    string[] strArray = this.text.text.Split('\n', StringSplitOptions.None);
    float num1 = (float) ((double) this.Spacing * (double) this.text.fontSize / 100.0);
    float num2 = 0.0f;
    int num3 = 0;
    switch (this.text.alignment)
    {
      case TextAnchor.UpperLeft:
      case TextAnchor.MiddleLeft:
      case TextAnchor.LowerLeft:
        num2 = 0.0f;
        break;
      case TextAnchor.UpperCenter:
      case TextAnchor.MiddleCenter:
      case TextAnchor.LowerCenter:
        num2 = 0.5f;
        break;
      case TextAnchor.UpperRight:
      case TextAnchor.MiddleRight:
      case TextAnchor.LowerRight:
        num2 = 1f;
        break;
    }
    for (int index1 = 0; index1 < strArray.Length; ++index1)
    {
      string str = strArray[index1];
      float num4 = (float) (-((double) (str.Length - 1) * (double) num1 * (double) num2 - ((double) num2 - 0.5) * (double) this.rectTransform.rect.width) + (double) num1 / 2.0 * (1.0 - (double) num2 * 2.0));
      for (int index2 = 0; index2 < str.Length; ++index2)
      {
        int index3 = num3 * 6;
        int index4 = num3 * 6 + 1;
        int index5 = num3 * 6 + 2;
        int index6 = num3 * 6 + 3;
        int index7 = num3 * 6 + 4;
        int index8 = num3 * 6 + 5;
        if (index8 > uiVertexList.Count - 1)
          return;
        UIVertex uiVertex1 = uiVertexList[index3];
        UIVertex uiVertex2 = uiVertexList[index4];
        UIVertex uiVertex3 = uiVertexList[index5];
        UIVertex uiVertex4 = uiVertexList[index6];
        UIVertex uiVertex5 = uiVertexList[index7];
        UIVertex uiVertex6 = uiVertexList[index8];
        float x = (uiVertex2.position - uiVertex1.position).x;
        int num5 = !this.UseHalfCharWidth ? 0 : ((double) x < (double) this.HalfCharWidth ? 1 : 0);
        float num6 = num5 != 0 ? (float) (-(double) num1 / 4.0) : 0.0f;
        uiVertex1.position += new Vector3((float) (-(double) uiVertex1.position.x + (double) num4 + -0.5 * (double) x) + num6, 0.0f, 0.0f);
        uiVertex2.position += new Vector3((float) (-(double) uiVertex2.position.x + (double) num4 + 0.5 * (double) x) + num6, 0.0f, 0.0f);
        uiVertex3.position += new Vector3((float) (-(double) uiVertex3.position.x + (double) num4 + 0.5 * (double) x) + num6, 0.0f, 0.0f);
        uiVertex4.position += new Vector3((float) (-(double) uiVertex4.position.x + (double) num4 + 0.5 * (double) x) + num6, 0.0f, 0.0f);
        uiVertex5.position += new Vector3((float) (-(double) uiVertex5.position.x + (double) num4 + -0.5 * (double) x) + num6, 0.0f, 0.0f);
        uiVertex6.position += new Vector3((float) (-(double) uiVertex6.position.x + (double) num4 + -0.5 * (double) x) + num6, 0.0f, 0.0f);
        if (num5 != 0)
          num4 += num1 / 2f;
        else
          num4 += num1;
        uiVertexList[index3] = uiVertex1;
        uiVertexList[index4] = uiVertex2;
        uiVertexList[index5] = uiVertex3;
        uiVertexList[index6] = uiVertex4;
        uiVertexList[index7] = uiVertex5;
        uiVertexList[index8] = uiVertex6;
        ++num3;
      }
      ++num3;
    }
    vh.Clear();
    vh.AddUIVertexTriangleStream(uiVertexList);
  }
}
