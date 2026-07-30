// Decompiled with JetBrains decompiler
// Type: EnemyComposerFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class EnemyComposerFactory : Singleton<EnemyComposerFactory>
{
  public EnemyComposer Create(EnemyComposerFactory.EnemyComposerData data)
  {
    if (data.count <= 0)
    {
      Debug.LogError((object) "[newQuantity] 数量为 0 !!");
      return (EnemyComposer) null;
    }
    EnemyComposer enemyComposer;
    switch (data.groupType)
    {
      case BeUnitGroupType.JointDistribution:
        enemyComposer = (EnemyComposer) new EnemyJointDistribution();
        break;
      case BeUnitGroupType.Sector:
        enemyComposer = (EnemyComposer) new EnemySectorFire();
        break;
      case BeUnitGroupType.RandomSector:
        enemyComposer = (EnemyComposer) new EnemyRandomSectorFire();
        break;
      case BeUnitGroupType.RegularSector:
        enemyComposer = (EnemyComposer) new EnemyRegularSector();
        break;
      default:
        return (EnemyComposer) null;
    }
    enemyComposer.m_Data = data;
    enemyComposer.m_CasterObj = data.creator.OriginalCreator == null || (Object) data.creator.OriginalCreator.beObject == (Object) null ? (BeObject) data.creator.beObject : data.creator.OriginalCreator.beObject;
    enemyComposer.m_EntityCreatorObj = data.creator.beObject;
    enemyComposer.m_bCustomPoint = data.customPoint;
    enemyComposer.m_PointType = data.pointType;
    enemyComposer.m_Count = data.count;
    enemyComposer.m_MaxCount = data.maxCount;
    enemyComposer.m_Loop = data.isLoop;
    return enemyComposer;
  }

  public struct EnemyComposerData
  {
    public EntityUnit creator;
    public BeUnitGroupType groupType;
    public int count;
    public EntityGroupStartPosType startPosType;
    public string areaName;
    public bool customPoint;
    public TPSData.PointType pointType;
    public Vector3 startDynamicPos;
    public Vector3 startPosDynamic;
    public Vector3 startPosSpaceDynamic;
    public Vector3 startRotSpaceDynamic;
    public Vector3 dynamicTargetPos;
    public EntityGroupStartRotationType directionType;
    public int maxCount;
    public bool isLoop;
  }
}
