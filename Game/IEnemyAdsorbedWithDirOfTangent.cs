// Decompiled with JetBrains decompiler
// Type: IEnemyAdsorbedWithDirOfTangent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public struct IEnemyAdsorbedWithDirOfTangent : 
  IEnemyAdsorbed,
  IDynamicReference,
  IDynamicCopy<IEnemyAdsorbed>
{
  public SharedPVector3 targentStartPos;
  public SharedPVector3 targentEndPos;

  public void SafeSetReferenceID(int id)
  {
    this.targentStartPos?.SafeSetReferenceID(id);
    this.targentEndPos?.SafeSetReferenceID(id);
  }

  public Vector3 GetEndPos(Vector3 targetPos)
  {
    SharedPVector3 targentStartPos = this.targentStartPos;
    Vector3 vector3_1 = targentStartPos != null ? targentStartPos.Value : Vector3.zero;
    SharedPVector3 targentEndPos = this.targentEndPos;
    Vector3 vector3_2 = targentEndPos != null ? targentEndPos.Value : Vector3.zero;
    if (GlobalConfig.instance.drawGizmos)
    {
      DrawInGame.DrawPointAndHideDelayed(3f, vector3_1, Color.white, "[START]");
      DrawInGame.DrawPointAndHideDelayed(3f, vector3_2, Color.white, "[END]");
    }
    return this.GetClosePointAtPlane(targetPos, vector3_1, vector3_2);
  }

  public void Release()
  {
    SharedPVector3 targentStartPos = this.targentStartPos;
    if (targentStartPos != null)
      ((IReference) targentStartPos).Release();
    SharedPVector3 targentEndPos = this.targentEndPos;
    if (targentEndPos == null)
      return;
    ((IReference) targentEndPos).Release();
  }

  IEnemyAdsorbed IDynamicCopy<IEnemyAdsorbed>.Copy()
  {
    return (IEnemyAdsorbed) new IEnemyAdsorbedWithDirOfTangent()
    {
      targentStartPos = this.targentStartPos?.Copy(),
      targentEndPos = this.targentEndPos?.Copy()
    };
  }

  private Vector3 GetClosePointAtPlane(Vector3 pt, Vector3 begin, Vector3 end)
  {
    float x1 = begin.x - end.x;
    float x2 = begin.y - end.y;
    float x3 = begin.z - end.z;
    if ((double) math.abs(x1) < 1E-08 && (double) math.abs(x2) < 1E-08 && (double) math.abs(x3) < 1E-08)
      return begin;
    float num = (float) (((double) pt.x - (double) begin.x) * ((double) begin.x - (double) end.x) + ((double) pt.y - (double) begin.y) * ((double) begin.y - (double) end.y) + ((double) pt.z - (double) begin.z) * ((double) begin.z - (double) end.z)) / (float) ((double) x1 * (double) x1 + (double) x2 * (double) x2 + (double) x3 * (double) x3);
    return new Vector3(begin.x + num * x1, begin.y + num * x2, begin.z + num * x3);
  }
}
