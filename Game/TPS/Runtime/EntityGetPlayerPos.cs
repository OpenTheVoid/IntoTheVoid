// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetPlayerPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetPlayerPos : EntityGetStartPosBase
{
  public global::MountPointType mountPointType = global::MountPointType.ByPointType;
  public SharedPString PointName;
  public TPSData.PointType PointType;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.PointName?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartPos Copy()
  {
    EntityGetPlayerPos entityGetPlayerPos = ReferencePool.Acquire<EntityGetPlayerPos>();
    entityGetPlayerPos.PointType = this.PointType;
    entityGetPlayerPos.mountPointType = this.mountPointType;
    entityGetPlayerPos.PointName = this.PointName?.Copy();
    return (IEntityGetStartPos) entityGetPlayerPos;
  }

  public override Vector3 GetPos()
  {
    CharacterObject character = Singleton<GameGlobalManager>.GetInstance().Character;
    if ((Object) character != (Object) null && (Object) character.gameObject != (Object) null)
      return this.mountPointType == global::MountPointType.ByPointName ? character.GetPointPosByName(this.PointName.Value) : character.GetPointPos(this.PointType);
    LogManager.LogError($"@Id: {this._excelID} [创建实体组]->[获取起点位置]->[获取玩家坐标] => character == Null");
    return new Vector3(0.0f, 9999f, 0.0f);
  }

  public override void Clear()
  {
    SharedPString pointName = this.PointName;
    if (pointName == null)
      return;
    ((IReference) pointName).Release();
  }
}
