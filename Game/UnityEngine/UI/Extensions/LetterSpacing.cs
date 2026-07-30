// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.LetterSpacing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Letter Spacing")]
public class LetterSpacing : BaseMeshEffect
{
  [SerializeField]
  private float m_spacing;

  protected LetterSpacing()
  {
  }

  public float spacing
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
    Text component = this.GetComponent<Text>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) "LetterSpacing: Missing Text component");
    }
    else
    {
      string[] strArray = component.text.Split('\n', StringSplitOptions.None);
      float num1 = (float) ((double) this.spacing * (double) component.fontSize / 100.0);
      float num2 = 0.0f;
      int num3 = 0;
      switch (component.alignment)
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
        float num4 = (float) (str.Length - 1) * num1 * num2;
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
          Vector3 vector3 = Vector3.right * (num1 * (float) index2 - num4);
          uiVertex1.position += vector3;
          uiVertex2.position += vector3;
          uiVertex3.position += vector3;
          uiVertex4.position += vector3;
          uiVertex5.position += vector3;
          uiVertex6.position += vector3;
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
}
