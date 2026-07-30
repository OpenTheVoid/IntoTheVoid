// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ContextData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class ContextData : IReference
{
  public ContextType CType;
  public int Uid;
  public ContextData Next;
  public ContextData Previous;

  public BaseUnit beUnit
  {
    get
    {
      switch (this.CType)
      {
        case ContextType.NULL:
          return (BaseUnit) null;
        case ContextType.SKILL:
          return (BaseUnit) Singleton<SkillManager>.GetInstance().GetUnit(this.Uid);
        case ContextType.BUFF:
          return (BaseUnit) Singleton<BuffManager>.GetInstance().GetUnit(this.Uid);
        case ContextType.ENTITY:
          return (BaseUnit) Singleton<EntityManager>.GetInstance().GetUnit(this.Uid);
        case ContextType.ENVIRONMENT:
          return (BaseUnit) Singleton<EnvironmentManager>.GetInstance().GetUnit(this.Uid);
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  public void Clear()
  {
    this.Previous = (ContextData) null;
    this.Next = (ContextData) null;
  }

  public virtual void Init(int uid) => this.Uid = uid;

  public int GetExcelID()
  {
    BaseUnit beUnit = this.beUnit;
    return beUnit == null ? 0 : beUnit.ExcelID;
  }
}
