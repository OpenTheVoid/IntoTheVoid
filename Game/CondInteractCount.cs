// Decompiled with JetBrains decompiler
// Type: CondInteractCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CondInteractCount : CondIntCheckerBase
{
  public CondInteractCount.IInteractCountType Type;
  public CondIntCheckerBase.Operator TheOperator;
  public SharedPInt Count;

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override int GetCheckerIntValue(BaseUnit unit)
  {
    int uid = unit.UID;
    if (unit is EntityUnit entityUnit)
    {
      if ((Object) entityUnit.beObject == (Object) null)
        return 0;
      CondInteractCount.IInteractCountType type = this.Type;
      return type == null ? 0 : type.GetCount(uid, entityUnit);
    }
    Debug.LogWarning((object) "@策划, 此条件仅限于交互物! 类型错误");
    return 0;
  }

  protected override CondIntCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override int GetCheckerIntTarget(int uid)
  {
    SharedPInt count = this.Count;
    return count == null ? 0 : count.GetValue(uid);
  }

  public interface IInteractCountType : 
    IDynamicReference,
    IDynamicCopy<CondInteractCount.IInteractCountType>,
    IReference
  {
    int GetCount(int uid, EntityUnit entityUnit);
  }

  public class InteractCount : 
    CondInteractCount.IInteractCountType,
    IDynamicReference,
    IDynamicCopy<CondInteractCount.IInteractCountType>,
    IReference
  {
    public SharedPInt R_Count;

    public void SafeSetReferenceID(int id)
    {
    }

    public CondInteractCount.IInteractCountType Copy()
    {
      return (CondInteractCount.IInteractCountType) this;
    }

    public int GetCount(int uid, EntityUnit entityUnit)
    {
      int attrValue = (int) entityUnit.GetAttrValue(EntityAttr.AttrType.CurInteractCount);
      this.R_Count?.SetValue(uid, attrValue);
      return attrValue;
    }

    public void Clear()
    {
    }
  }

  public class RemainInteractCount : 
    CondInteractCount.IInteractCountType,
    IDynamicReference,
    IDynamicCopy<CondInteractCount.IInteractCountType>,
    IReference
  {
    public SharedPInt R_Count;

    public void SafeSetReferenceID(int id)
    {
    }

    public CondInteractCount.IInteractCountType Copy()
    {
      return (CondInteractCount.IInteractCountType) this;
    }

    public int GetCount(int uid, EntityUnit entityUnit)
    {
      int attrValue = (int) entityUnit.GetAttrValue(EntityAttr.AttrType.InteractCount);
      this.R_Count?.SetValue(uid, attrValue);
      return attrValue;
    }

    public void Clear()
    {
    }
  }
}
