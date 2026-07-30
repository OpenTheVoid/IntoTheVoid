// Decompiled with JetBrains decompiler
// Type: CommonSelectEntityToDestroy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class CommonSelectEntityToDestroy : CommonComponentBase
{
  public SharedPInt[] m_CreatorIds;
  public SharedPInt[] m_EntityIds;
  public SharedPInt m_Number;
  public SharedPBool CheckSelf;
  public SharedPBeUnit CheckUnit;

  public override void EditorInit()
  {
    this.m_CreatorIds = new SharedPInt[0];
    this.m_EntityIds = new SharedPInt[0];
    this.m_Number = SharedPInt.Acquire();
    this.CheckUnit = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    SharedPInt[] creatorIds = this.m_CreatorIds;
    if (creatorIds != null)
      creatorIds.SafeSetReferenceID(uid);
    SharedPInt[] entityIds = this.m_EntityIds;
    if (entityIds != null)
      entityIds.SafeSetReferenceID(uid);
    this.m_Number?.SafeSetReferenceID(uid);
    this.CheckSelf?.SafeSetReferenceID(uid);
    this.CheckUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSelectEntityToDestroy selectEntityToDestroy = ReferencePool.Acquire<CommonSelectEntityToDestroy>();
    SharedPInt[] creatorIds = this.m_CreatorIds;
    selectEntityToDestroy.m_CreatorIds = creatorIds != null ? creatorIds.Copy() : (SharedPInt[]) null;
    SharedPInt[] entityIds = this.m_EntityIds;
    selectEntityToDestroy.m_EntityIds = entityIds != null ? entityIds.Copy() : (SharedPInt[]) null;
    selectEntityToDestroy.m_Number = this.m_Number?.Copy();
    selectEntityToDestroy.CheckSelf = this.CheckSelf?.Copy();
    selectEntityToDestroy.CheckUnit = this.CheckUnit?.Copy();
    return (IComponent) selectEntityToDestroy;
  }

  public override void Clear()
  {
    SharedPInt[] creatorIds = this.m_CreatorIds;
    if (creatorIds != null)
      creatorIds.Release();
    SharedPInt[] entityIds = this.m_EntityIds;
    if (entityIds != null)
      entityIds.Release();
    SharedPInt number = this.m_Number;
    if (number != null)
      ((IReference) number).Release();
    SharedPBool checkSelf = this.CheckSelf;
    if (checkSelf != null)
      ((IReference) checkSelf).Release();
    SharedPBeUnit checkUnit = this.CheckUnit;
    if (checkUnit == null)
      return;
    ((IReference) checkUnit).Release();
  }

  public override bool OnEnter()
  {
    HashSet<int> list1 = IHashSetPool<int>.Get();
    if (this.m_CreatorIds != null)
    {
      for (int index = 0; index < this.m_CreatorIds.Length; ++index)
      {
        SharedPInt creatorId = this.m_CreatorIds[index];
        if (creatorId != null)
          list1.Add(creatorId.Value);
      }
    }
    HashSet<int> list2 = (HashSet<int>) null;
    if (this.m_EntityIds != null && this.m_EntityIds.Length != 0)
    {
      list2 = IHashSetPool<int>.Get();
      for (int index = 0; index < this.m_EntityIds.Length; ++index)
      {
        SharedPInt entityId = this.m_EntityIds[index];
        if (entityId != null)
          list2.Add(entityId.Value);
      }
    }
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.instance.GetAllUnit();
    SharedPInt number = this.m_Number;
    int num1 = number != null ? number.Value : int.MaxValue;
    SharedPBool checkSelf = this.CheckSelf;
    bool flag1 = checkSelf != null && checkSelf.Value;
    BeUnit caster = this.Caster;
    BeUnit beUnit = this.CheckUnit?.GetValue() ?? (BeUnit) null;
    for (int index1 = 0; index1 < ((IReadOnlyCollection<EntityUnit>) allUnit).Count && num1 > 0; ++index1)
    {
      EntityUnit entityUnit = allUnit[index1];
      int num2 = beUnit == null ? 0 : (entityUnit.OriginalCreator == beUnit ? 1 : 0);
      bool flag2 = flag1 && entityUnit.OriginalCreator == caster;
      bool flag3 = beUnit == null && !flag1;
      if (num2 != 0 || flag2 || flag3)
      {
        if (list2 != null && list2.Contains(entityUnit.ExcelID))
        {
          --num1;
          entityUnit.SetDestroyed();
        }
        else
        {
          bool flag4 = false;
          List<int> results = IPool<int>.Get();
          Singleton<ContextManager>.instance.GetParentExcelIDs((BaseUnit) entityUnit, results);
          for (int index2 = 0; index2 < results.Count; ++index2)
          {
            if (list1.Contains(results[index2]))
            {
              flag4 = true;
              break;
            }
          }
          if (flag4)
          {
            --num1;
            entityUnit.SetDestroyed();
          }
        }
      }
    }
    if (list2 != null)
      IHashSetPool<int>.Release(list2);
    IHashSetPool<int>.Release(list1);
    return true;
  }
}
