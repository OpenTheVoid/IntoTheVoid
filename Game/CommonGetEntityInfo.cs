// Decompiled with JetBrains decompiler
// Type: CommonGetEntityInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class CommonGetEntityInfo : CommonComponentBase
{
  public SharedPInt EntityID;
  public SharedPBool CheckCreator;
  public SharedPVector3 R_Position;
  public SharedPFloat R_Nember;
  public SharedPFloat R_Velocity;

  public override void EditorInit()
  {
    this.EntityID = SharedPInt.Acquire();
    this.CheckCreator = SharedPBool.Acquire();
    this.R_Position = SharedPVector3.Acquire();
    this.R_Nember = SharedPFloat.Acquire();
    this.R_Velocity = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.EntityID?.SafeSetReferenceID(uid);
    this.R_Position?.SafeSetReferenceID(uid);
    this.R_Nember?.SafeSetReferenceID(uid);
    this.R_Velocity?.SafeSetReferenceID(uid);
    this.CheckCreator?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetEntityInfo commonGetEntityInfo = ReferencePool.Acquire<CommonGetEntityInfo>();
    commonGetEntityInfo.EntityID = this.EntityID?.Copy();
    commonGetEntityInfo.R_Position = this.R_Position?.Copy();
    commonGetEntityInfo.R_Nember = this.R_Nember?.Copy();
    commonGetEntityInfo.R_Velocity = this.R_Velocity?.Copy();
    commonGetEntityInfo.CheckCreator = this.CheckCreator?.Copy();
    return (IComponent) commonGetEntityInfo;
  }

  public override void Clear()
  {
    SharedPInt entityId = this.EntityID;
    if (entityId != null)
      ((IReference) entityId).Release();
    SharedPVector3 rPosition = this.R_Position;
    if (rPosition != null)
      ((IReference) rPosition).Release();
    SharedPFloat rNember = this.R_Nember;
    if (rNember != null)
      ((IReference) rNember).Release();
    SharedPFloat rVelocity = this.R_Velocity;
    if (rVelocity != null)
      ((IReference) rVelocity).Release();
    SharedPBool checkCreator = this.CheckCreator;
    if (checkCreator == null)
      return;
    ((IReference) checkCreator).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt entityId = this.EntityID;
    int excelId = entityId != null ? entityId.Value : 0;
    SharedPBool checkCreator = this.CheckCreator;
    bool flag = checkCreator != null && checkCreator.Value;
    EntityUnit entityUnit;
    if (excelId == 0)
    {
      if (this.Self is EntityUnit self)
      {
        entityUnit = self;
        excelId = self.ExcelID;
      }
      else
      {
        LogManager.LogError($"【获取实体信息】实体数据出错!!! OwnerID:{this.OwnerExcelID} entityID:{excelId}");
        return false;
      }
    }
    else
      entityUnit = flag ? Singleton<EntityManager>.GetInstance().GetUnitByCreator(excelId, this.Caster) : Singleton<EntityManager>.GetInstance().GetUnitByExcelID(excelId);
    if (entityUnit != null && (Object) entityUnit.beObject != (Object) null)
    {
      this.R_Position?.SetValue(entityUnit.beObject.transform.position);
      this.R_Velocity?.SetValue(entityUnit.GetAttrValue(EntityAttr.AttrType.Velocity));
    }
    this.R_Nember?.SetValue((float) Singleton<EntityManager>.GetInstance().GetUnitListCountByExcelID(excelId));
    return true;
  }

  public override bool OnExit() => true;
}
