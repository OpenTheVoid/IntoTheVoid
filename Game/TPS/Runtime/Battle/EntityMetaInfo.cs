// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityMetaInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class EntityMetaInfo : SharedData
{
  public int ID { get; set; }

  public SharedParams[] SourceParamsList { get; set; }

  public Coverage CreateCoverage { get; set; }

  public BeUnit TargetParmas { get; set; }

  public BeUnit Caster { get; set; }

  public BaseUnit Creator { get; set; }

  public float SkillMult { get; set; }

  public int ItemID { get; set; }

  public static EntityMetaInfo New()
  {
    EntityMetaInfo entityMetaInfo = ReferencePool.Acquire<EntityMetaInfo>();
    entityMetaInfo.RefCount = 0;
    return entityMetaInfo;
  }

  public static EntityMetaInfo Copy(EntityMetaInfo info)
  {
    EntityMetaInfo entityMetaInfo = ReferencePool.Acquire<EntityMetaInfo>();
    entityMetaInfo.RefCount = 1;
    entityMetaInfo.ID = info.ID;
    entityMetaInfo.SourceParamsList = info.SourceParamsList;
    entityMetaInfo.CreateCoverage = info.CreateCoverage;
    entityMetaInfo.Caster = info.Caster;
    entityMetaInfo.Creator = info.Creator;
    entityMetaInfo.SkillMult = info.SkillMult;
    entityMetaInfo.ItemID = info.ItemID;
    return entityMetaInfo;
  }

  public EntityMetaInfo Use()
  {
    ++this.RefCount;
    return this;
  }

  public override void Clear()
  {
    --this.RefCount;
    this.ID = 0;
    this.SourceParamsList = (SharedParams[]) null;
    this.CreateCoverage = (Coverage) null;
    this.Caster = (BeUnit) null;
    this.Creator = (BaseUnit) null;
    this.SkillMult = 1f;
    this.ItemID = 0;
  }
}
