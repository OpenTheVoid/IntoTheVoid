// Decompiled with JetBrains decompiler
// Type: CommonGetEntityByIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class CommonGetEntityByIDComponent : CommonComponentBase
{
  public SharedPInt m_TargetExcelID;
  public SharedPBool CreateByMySelf;
  public SharedPBeUnitList R_BeUnitList;
  public SharedPGameObjectList R_BeEntityList;

  public override void EditorInit()
  {
    this.m_TargetExcelID = SharedPInt.Acquire();
    this.R_BeEntityList = SharedPGameObjectList.Acquire();
    this.R_BeUnitList = SharedPBeUnitList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_TargetExcelID?.SafeSetReferenceID(uid);
    this.R_BeEntityList?.SafeSetReferenceID(uid);
    this.R_BeUnitList?.SafeSetReferenceID(uid);
    this.CreateByMySelf?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetEntityByIDComponent entityByIdComponent = ReferencePool.Acquire<CommonGetEntityByIDComponent>();
    entityByIdComponent.m_TargetExcelID = this.m_TargetExcelID?.Copy();
    entityByIdComponent.R_BeEntityList = this.R_BeEntityList?.Copy();
    entityByIdComponent.R_BeUnitList = this.R_BeUnitList?.Copy();
    entityByIdComponent.CreateByMySelf = this.CreateByMySelf?.Copy();
    return (IComponent) entityByIdComponent;
  }

  public override void Clear()
  {
    SharedPInt targetExcelId = this.m_TargetExcelID;
    if (targetExcelId != null)
      ((IReference) targetExcelId).Release();
    SharedPGameObjectList rBeEntityList = this.R_BeEntityList;
    if (rBeEntityList != null)
      ((IReference) rBeEntityList).Release();
    SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
    if (rBeUnitList != null)
      ((IReference) rBeUnitList).Release();
    SharedPBool createByMySelf = this.CreateByMySelf;
    if (createByMySelf == null)
      return;
    ((IReference) createByMySelf).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt targetExcelId = this.m_TargetExcelID;
    int num1 = targetExcelId != null ? targetExcelId.GetValue() : 0;
    if (num1 == 0)
      return false;
    this.R_BeEntityList.SetValue((List<GameObject>) null);
    this.R_BeUnitList.SetValue((List<BeUnit>) null);
    List<GameObject> gameObjectList = new List<GameObject>();
    List<BeUnit> beUnitList = new List<BeUnit>();
    SharedPBool createByMySelf = this.CreateByMySelf;
    if (createByMySelf != null)
    {
      int num2 = createByMySelf.Value ? 1 : 0;
    }
    BeUnit caster = this.Caster;
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<EntityUnit>) allUnit).Count; ++index)
    {
      EntityUnit entityUnit = allUnit[index];
      if (entityUnit.ExcelID == num1 && entityUnit != null && (Object) entityUnit.beObject != (Object) null)
      {
        beUnitList.Add((BeUnit) entityUnit);
        gameObjectList.Add(entityUnit.beObject.gameObject);
      }
    }
    this.R_BeUnitList.SetValue(beUnitList);
    this.R_BeEntityList.SetValue(gameObjectList);
    return true;
  }
}
