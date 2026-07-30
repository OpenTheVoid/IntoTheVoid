// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.QuestIconObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class QuestIconObject : IconObject
{
  public bool isArea;
  public bool isFollow;
  public Vector3 orinScale;

  protected override Vector3 StayOnTheCircle(Vector3 position, float radius)
  {
    if (!this.isArea)
      return base.StayOnTheCircle(position, radius);
    if ((double) position.magnitude > (double) radius + (double) this.iconHW.x / 2.0)
      position = position.normalized * (radius - this.arrowHW.x / 2f);
    return position;
  }

  public override void UpdatePos(
    Vector3 characterPos,
    float scale,
    float width,
    float height,
    float offsetAngle)
  {
    base.UpdatePos(characterPos, scale, width, height, offsetAngle);
    if (!((Object) this.m_BeUnit.beObject != (Object) null) || !this.isFollow || !(bool) (Object) this.iconObject)
      return;
    Vector3 vector3 = this.orinScale * scale;
    if (!(this.iconObject.transform.localScale != vector3))
      return;
    this.iconObject.transform.localScale = vector3;
  }
}
