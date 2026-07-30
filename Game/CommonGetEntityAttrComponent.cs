// Decompiled with JetBrains decompiler
// Type: CommonGetEntityAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Runtime.CompilerServices;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetEntityAttrComponent : EntityComponentBase
{
  public SharedPBeUnit InputEUnit;
  public CommonGetEntityAttrComponent.EntityAttrSign entityAttrSign = CommonGetEntityAttrComponent.EntityAttrSign.DynamicType;
  public CommonGetEntityAttrComponent.EntityMonoType entityMonoType;
  public EntityAttr.AttrType AttrType;
  public SharedPInt R_IntValue;
  public SharedPFloat R_FloatValue;
  public SharedPVector3 R_VectorValue;

  public override void EditorInit() => this.R_FloatValue = SharedPFloat.Acquire();

  public override void OnAwake(int uid)
  {
    this.R_IntValue?.SafeSetReferenceID(uid);
    this.R_FloatValue?.SafeSetReferenceID(uid);
    this.R_VectorValue?.SafeSetReferenceID(uid);
    this.InputEUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetEntityAttrComponent entityAttrComponent = ReferencePool.Acquire<CommonGetEntityAttrComponent>();
    entityAttrComponent.AttrType = this.AttrType;
    entityAttrComponent.R_FloatValue = this.R_FloatValue?.Copy();
    entityAttrComponent.R_IntValue = this.R_IntValue?.Copy();
    entityAttrComponent.entityAttrSign = this.entityAttrSign;
    entityAttrComponent.entityMonoType = this.entityMonoType;
    entityAttrComponent.R_VectorValue = this.R_VectorValue?.Copy();
    entityAttrComponent.InputEUnit = this.InputEUnit?.Copy();
    return (IComponent) entityAttrComponent;
  }

  public override void Clear()
  {
    SharedPInt rIntValue = this.R_IntValue;
    if (rIntValue != null)
      ((IReference) rIntValue).Release();
    SharedPFloat rFloatValue = this.R_FloatValue;
    if (rFloatValue != null)
      ((IReference) rFloatValue).Release();
    SharedPVector3 rVectorValue = this.R_VectorValue;
    if (rVectorValue != null)
      ((IReference) rVectorValue).Release();
    SharedPBeUnit inputEunit = this.InputEUnit;
    if (inputEunit == null)
      return;
    ((IReference) inputEunit).Release();
  }

  public override bool OnEnter()
  {
    if (!((this.InputEUnit?.GetValue() ?? (BeUnit) this.m_Entity) is EntityUnit entityUnit))
    {
      LogManager.LogError($"@策划 【获取实体属性】传入的指定单位不是实体单位,请检查配置! {this.OwnerExcelID}");
      return false;
    }
    if (this.entityAttrSign == CommonGetEntityAttrComponent.EntityAttrSign.DynamicType)
    {
      float attrValue = entityUnit.GetAttrValue(this.AttrType);
      this.R_IntValue?.SetValue((int) attrValue);
      this.R_FloatValue?.SetValue(attrValue);
      return true;
    }
    EntityObject beObject = entityUnit.beObject;
    if (beObject == null)
      return false;
    Transform transform = beObject.transform;
    CommonGetEntityAttrComponent.EntityMonoType entityMonoType = this.entityMonoType;
    Vector3 vector3;
    switch (entityMonoType)
    {
      case CommonGetEntityAttrComponent.EntityMonoType.Scale:
        vector3 = transform.localScale;
        break;
      case CommonGetEntityAttrComponent.EntityMonoType.Euler:
        vector3 = transform.localEulerAngles;
        break;
      default:
        throw new SwitchExpressionException((object) entityMonoType);
    }
    this.R_VectorValue?.SetValue(vector3);
    return true;
  }

  public override bool OnExit() => true;

  public enum EntityAttrSign : byte
  {
    MonoType,
    DynamicType,
  }

  public enum EntityMonoType : byte
  {
    Scale,
    Euler,
  }
}
