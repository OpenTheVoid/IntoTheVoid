// Decompiled with JetBrains decompiler
// Type: CommonGetBuffNumberComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetBuffNumberComponent : CommonComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPInt m_BuffID;
  public BuffType m_BuffType;
  public SubBuffType m_SubBuffType;
  public SharedPBool m_CountBuffLayer;
  public SharedPFloat R_Number;
  public SharedPBool R_Bool;

  public override void EditorInit()
  {
    this.m_CountBuffLayer = SharedPBool.Acquire();
    this.R_Number = SharedPFloat.Acquire();
    this.R_Bool = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_BuffID?.SafeSetReferenceID(uid);
    this.m_CountBuffLayer?.SafeSetReferenceID(uid);
    this.R_Number?.SafeSetReferenceID(uid);
    this.R_Bool?.SafeSetReferenceID(uid);
    this.inputUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetBuffNumberComponent buffNumberComponent = ReferencePool.Acquire<CommonGetBuffNumberComponent>();
    buffNumberComponent.m_BuffID = this.m_BuffID?.Copy();
    buffNumberComponent.m_BuffType = this.m_BuffType;
    buffNumberComponent.m_SubBuffType = this.m_SubBuffType;
    buffNumberComponent.m_CountBuffLayer = this.m_CountBuffLayer?.Copy();
    buffNumberComponent.R_Number = this.R_Number?.Copy();
    buffNumberComponent.R_Bool = this.R_Bool?.Copy();
    buffNumberComponent.inputUnit = this.inputUnit?.Copy();
    return (IComponent) buffNumberComponent;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.m_BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPBool countBuffLayer = this.m_CountBuffLayer;
    if (countBuffLayer != null)
      ((IReference) countBuffLayer).Release();
    SharedPFloat rNumber = this.R_Number;
    if (rNumber != null)
      ((IReference) rNumber).Release();
    SharedPBool rBool = this.R_Bool;
    if (rBool != null)
      ((IReference) rBool).Release();
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit == null)
      return;
    ((IReference) inputUnit).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.SKill:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.Buff:
        this.Invoke(this.Self.OriginalCreator, this.Self, ((BuffUnit) this.Self).Target?.GetBeUnit());
        break;
    }
    return base.OnEnter();
  }

  public bool Invoke(BeUnit caster, BaseUnit self, BeUnit target)
  {
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) (this.inputUnit?.GetValue() ?? CommonComponentBase.GetOwner(caster, self, target)));
    int num1 = 0;
    if (buffs != null)
    {
      foreach (BuffUnit buffUnit in buffs.Values)
      {
        if ((this.m_BuffID == null || this.m_BuffID.Value == buffUnit.ExcelID) && (this.m_BuffType == BuffType.Null || this.m_BuffType == buffUnit.BuffType) && (this.m_SubBuffType == SubBuffType.Null || this.m_SubBuffType == buffUnit.BuffSht.SubBuffType))
        {
          int num2 = num1;
          SharedPBool countBuffLayer = this.m_CountBuffLayer;
          int num3 = (countBuffLayer != null ? (countBuffLayer.Value ? 1 : 0) : 0) != 0 ? buffUnit.buffLayer : 1;
          num1 = num2 + num3;
        }
      }
    }
    this.R_Number?.SetValue((float) num1);
    this.R_Bool?.SetValue(num1 > 0);
    return true;
  }
}
