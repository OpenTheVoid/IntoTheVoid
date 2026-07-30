// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.SectionPointInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct SectionPointInfo
{
  public Vector3 Position;
  public float DistanceToSectionStart;
  public Vector3 Tangent;

  internal Vector3 GetField(Field field)
  {
    Vector3 field1;
    switch (field)
    {
      case Field.Position:
        field1 = this.Position;
        break;
      case Field.Tangent:
        field1 = this.Tangent;
        break;
      default:
        Debug.LogError((object) ("Unknown field=" + field.ToString()));
        field1 = Vector3.negativeInfinity;
        break;
    }
    return field1;
  }

  internal Vector3 LerpTo(Field field, SectionPointInfo to, float ratio)
  {
    return Vector3.Lerp(this.GetField(field), to.GetField(field), ratio);
  }
}
