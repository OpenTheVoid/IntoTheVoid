// Decompiled with JetBrains decompiler
// Type: TextVirtical
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
[AddComponentMenu("UI/TextVirtical", 10)]
public class TextVirtical : Text
{
  public bool m_Virtical = true;
  private float lineSpace = 1f;
  private float textSpace = 1f;
  private float xOffset;
  private float yOffset;

  protected override void OnPopulateMesh(VertexHelper toFill)
  {
    base.OnPopulateMesh(toFill);
    if (!this.m_Virtical)
      return;
    this.VirticalText(toFill);
  }

  private void VirticalText(VertexHelper toFill)
  {
    if (!this.IsActive())
      return;
    this.lineSpace = (float) this.fontSize * this.lineSpacing;
    this.textSpace = (float) this.fontSize * this.lineSpacing;
    this.xOffset = this.rectTransform.sizeDelta.x / 2f - (float) (this.fontSize / 2);
    this.yOffset = this.rectTransform.sizeDelta.y / 2f - (float) (this.fontSize / 2);
    for (int index = 0; index < this.cachedTextGenerator.lines.Count; ++index)
    {
      UILineInfo line1 = this.cachedTextGenerator.lines[index];
      int charXPos = index;
      if (index + 1 < this.cachedTextGenerator.lines.Count)
      {
        UILineInfo line2 = this.cachedTextGenerator.lines[index + 1];
        int num = 0;
        for (int startCharIdx = line1.startCharIdx; startCharIdx < line2.startCharIdx - 1; ++startCharIdx)
          this.modifyText(toFill, startCharIdx, num++, charXPos);
      }
      else if (index + 1 == this.cachedTextGenerator.lines.Count)
      {
        int num = 0;
        for (int startCharIdx = line1.startCharIdx; startCharIdx < this.cachedTextGenerator.characterCountVisible; ++startCharIdx)
          this.modifyText(toFill, startCharIdx, num++, charXPos);
      }
    }
  }

  private void modifyText(VertexHelper helper, int i, int charYPos, int charXPos)
  {
    UIVertex vertex1 = new UIVertex();
    helper.PopulateUIVertex(ref vertex1, i * 4);
    UIVertex vertex2 = new UIVertex();
    helper.PopulateUIVertex(ref vertex2, i * 4 + 1);
    UIVertex vertex3 = new UIVertex();
    helper.PopulateUIVertex(ref vertex3, i * 4 + 2);
    UIVertex vertex4 = new UIVertex();
    helper.PopulateUIVertex(ref vertex4, i * 4 + 3);
    Matrix4x4 matrix4x4_1 = Matrix4x4.TRS(-Vector3.Lerp(vertex1.position, vertex3.position, 0.5f), Quaternion.identity, Vector3.one);
    Matrix4x4 matrix4x4_2 = Matrix4x4.TRS(new Vector3((float) -charXPos * this.lineSpace + this.xOffset, (float) -charYPos * this.textSpace + this.yOffset, 0.0f), Quaternion.identity, Vector3.one) * matrix4x4_1;
    vertex1.position = matrix4x4_2.MultiplyPoint(vertex1.position);
    vertex2.position = matrix4x4_2.MultiplyPoint(vertex2.position);
    vertex3.position = matrix4x4_2.MultiplyPoint(vertex3.position);
    vertex4.position = matrix4x4_2.MultiplyPoint(vertex4.position);
    helper.SetUIVertex(vertex1, i * 4);
    helper.SetUIVertex(vertex2, i * 4 + 1);
    helper.SetUIVertex(vertex3, i * 4 + 2);
    helper.SetUIVertex(vertex4, i * 4 + 3);
  }
}
