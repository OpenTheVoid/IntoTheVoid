// Decompiled with JetBrains decompiler
// Type: TextPro
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[AddComponentMenu("UI/Extensions/TextPro")]
public class TextPro : Text
{
  private const string alignRightString = "<align=\"right\">";
  private const string alignLeftString = "<align=\"left\">";
  private const string alignCenterString = "<align=\"center\">";

  protected override void OnPopulateMesh(VertexHelper toFill)
  {
    this.RichTextAlignDataSupport(toFill);
  }

  private void RemoveSameAlignData(List<AlignData> alignDatas)
  {
    IList<UILineInfo> lines = this.cachedTextGenerator.lines;
    List<AlignData> alignDataList = new List<AlignData>();
    for (int index1 = 0; index1 < alignDatas.Count; ++index1)
    {
      AlignData alignData = alignDatas[index1];
      for (int index2 = 0; index2 < lines.Count; ++index2)
      {
        UILineInfo uiLineInfo = lines[index2];
        if (uiLineInfo.startCharIdx <= alignData.startCharIndex)
        {
          alignData.lineIndex = index2;
          alignData.lineStartCharIndex = uiLineInfo.startCharIdx;
          if (index2 == lines.Count - 1)
          {
            if (alignData.startCharIndex > this.cachedTextGenerator.characterCountVisible)
              alignDataList.Add(alignData);
            else
              alignData.lineEndCharIndex = this.cachedTextGenerator.characterCountVisible;
          }
        }
        else
        {
          alignData.lineEndCharIndex = uiLineInfo.startCharIdx - 1;
          break;
        }
      }
      alignDatas[index1] = alignData;
    }
    List<int> intList = new List<int>();
    for (int index = 0; index < alignDatas.Count; ++index)
    {
      AlignData alignData = alignDatas[index];
      if (intList.Contains(alignData.lineIndex))
        alignDataList.Add(alignData);
      else
        intList.Add(alignData.lineIndex);
    }
    for (int index = 0; index < alignDataList.Count; ++index)
      alignDatas.Remove(alignDataList[index]);
  }

  private void RichTextAlignDataSupport(VertexHelper toFill)
  {
    if (!this.supportRichText)
    {
      base.OnPopulateMesh(toFill);
    }
    else
    {
      List<AlignData> alignDatas = new List<AlignData>();
      string text = this.m_Text;
      this.m_Text = this.DealWithTextContent(this.m_Text, ref alignDatas);
      base.OnPopulateMesh(toFill);
      this.m_Text = text;
      float x1 = this.GetComponent<RectTransform>().sizeDelta.x;
      IList<UICharInfo> characters = this.cachedTextGenerator.characters;
      Rect rectExtents = this.cachedTextGenerator.rectExtents;
      List<UIVertex> uiVertexList = new List<UIVertex>();
      toFill.GetUIVertexStream(uiVertexList);
      toFill.Clear();
      this.RemoveSameAlignData(alignDatas);
      for (int index1 = 0; index1 < alignDatas.Count; ++index1)
      {
        AlignData alignData = alignDatas[index1];
        if (alignData.lineEndCharIndex < characters.Count && alignData.lineStartCharIndex < characters.Count && alignData.lineEndCharIndex * 6 <= uiVertexList.Count && alignData.lineStartCharIndex * 6 < uiVertexList.Count)
        {
          int index2 = alignData.lineEndCharIndex * 6 - 3;
          int index3 = alignData.lineStartCharIndex * 6;
          if (alignData.alignType == AlignType.Right)
          {
            float x2 = x1 / 2f - uiVertexList[index2].position.x;
            for (int index4 = alignData.lineStartCharIndex * 6; index4 < alignData.lineEndCharIndex * 6; ++index4)
            {
              UIVertex uiVertex = uiVertexList[index4];
              uiVertex.position += new Vector3(x2, 0.0f, 0.0f);
              uiVertexList[index4] = uiVertex;
            }
          }
          else if (alignData.alignType == AlignType.Left)
          {
            float x3 = (float) (-(double) x1 / 2.0) - uiVertexList[index3].position.x;
            for (int index5 = alignData.lineStartCharIndex * 6; index5 < alignData.lineEndCharIndex * 6; ++index5)
            {
              UIVertex uiVertex = uiVertexList[index5];
              uiVertex.position += new Vector3(x3, 0.0f, 0.0f);
              uiVertexList[index5] = uiVertex;
            }
          }
          else if (alignData.alignType == AlignType.Center)
          {
            float x4 = (float) (((double) Mathf.Abs(uiVertexList[index2].position.x) + (double) Mathf.Abs(uiVertexList[index3].position.x)) / 2.0) - uiVertexList[index2].position.x;
            for (int index6 = alignData.lineStartCharIndex * 6; index6 < alignData.lineEndCharIndex * 6; ++index6)
            {
              UIVertex uiVertex = uiVertexList[index6];
              uiVertex.position += new Vector3(x4, 0.0f, 0.0f);
              uiVertexList[index6] = uiVertex;
            }
          }
        }
      }
      toFill.AddUIVertexTriangleStream(uiVertexList);
    }
  }

  private string DealWithTextContent(string content, ref List<AlignData> alignDatas)
  {
    if (alignDatas == null)
      alignDatas = new List<AlignData>();
    alignDatas.Clear();
    string str1 = content;
    for (int index = 0; index < str1.Length; ++index)
    {
      if (str1[index] == '<')
      {
        int num = str1.Length - index - 1;
        string str2 = "";
        bool flag = false;
        if (num >= "<align=\"right\">".Length)
        {
          str2 = str1.Substring(index, "<align=\"right\">".Length);
          if (str2 == "<align=\"right\">")
          {
            flag = true;
            alignDatas.Add(new AlignData()
            {
              alignType = AlignType.Right,
              startCharIndex = index
            });
          }
        }
        if (!flag && num >= "<align=\"left\">".Length)
        {
          str2 = str1.Substring(index, "<align=\"left\">".Length);
          if (str2 == "<align=\"left\">")
          {
            flag = true;
            alignDatas.Add(new AlignData()
            {
              alignType = AlignType.Left,
              startCharIndex = index
            });
          }
        }
        if (!flag && num >= "<align=\"center\">".Length)
        {
          str2 = str1.Substring(index, "<align=\"center\">".Length);
          if (str2 == "<align=\"center\">")
          {
            flag = true;
            alignDatas.Add(new AlignData()
            {
              alignType = AlignType.Center,
              startCharIndex = index
            });
          }
        }
        if (flag)
        {
          str1 = str1.Remove(index, str2.Length);
          index = 0;
        }
      }
    }
    return str1;
  }
}
