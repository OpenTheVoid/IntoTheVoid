// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcWithCursor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[RequireComponent(typeof (BGCcCursor))]
public abstract class BGCcWithCursor : BGCc
{
  private BGCcCursor cursor;

  public BGCcCursor Cursor
  {
    get
    {
      if ((Object) this.cursor == (Object) null)
        this.cursor = this.GetParent<BGCcCursor>();
      return this.cursor;
    }
    set
    {
      if ((Object) value == (Object) null)
        return;
      this.cursor = value;
      this.SetParent((BGCc) value);
    }
  }

  public override string Error
  {
    get => !((Object) this.Cursor == (Object) null) ? (string) null : "Cursor is null";
  }

  public Quaternion LerpQuaternion(string fieldName, int currentSection = -1)
  {
    int indexFrom;
    int indexTo;
    float t = this.GetT(out indexFrom, out indexTo, currentSection);
    Quaternion a = this.Curve[indexFrom].GetQuaternion(fieldName);
    Quaternion b = this.Curve[indexTo].GetQuaternion(fieldName);
    if ((double) a.x == 0.0 && (double) a.y == 0.0 && (double) a.z == 0.0 && (double) a.w == 0.0)
      a = Quaternion.identity;
    if ((double) b.x == 0.0 && (double) b.y == 0.0 && (double) b.z == 0.0 && (double) b.w == 0.0)
      b = Quaternion.identity;
    Quaternion quaternion = Quaternion.Lerp(a, b, t);
    return !float.IsNaN(quaternion.x) && !float.IsNaN(quaternion.y) && !float.IsNaN(quaternion.z) && !float.IsNaN(quaternion.w) ? quaternion : Quaternion.identity;
  }

  public Vector3 LerpVector(string name, int currentSection = -1)
  {
    int indexFrom;
    int indexTo;
    float t = this.GetT(out indexFrom, out indexTo, currentSection);
    return Vector3.Lerp(this.Curve[indexFrom].GetVector3(name), this.Curve[indexTo].GetVector3(name), t);
  }

  public float GetT(out int indexFrom, out int indexTo, int currentSection = -1)
  {
    BGCurveBaseMath math = this.Cursor.Math.Math;
    float distance = this.Cursor.Distance;
    this.GetFromToIndexes(out indexFrom, out indexTo, currentSection);
    int i = indexFrom;
    BGCurveBaseMath.SectionInfo sectionInfo = math[i];
    return (distance - sectionInfo.DistanceFromStartToOrigin) / sectionInfo.Distance;
  }

  protected void GetFromToIndexes(out int indexFrom, out int indexTo, int currentSection = -1)
  {
    indexFrom = currentSection < 0 ? this.Cursor.CalculateSectionIndex() : currentSection;
    indexTo = indexFrom == this.Curve.PointsCount - 1 ? 0 : indexFrom + 1;
  }
}
