// Decompiled with JetBrains decompiler
// Type: CommonGetLinkAndSkillIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetLinkAndSkillIDComponent : CommonComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPInt inputID;
  public SkillIndex skillIndex;
  public SharedPInt r_skillID;
  public LinkType linkType;
  public SharedPInt R_Val1;
  public SharedPInt R_Val2;
  public SharedPInt R_Val3;
  public SharedPInt R_Val4;
  public SharedPInt R_Val5;
  public SharedPInt R_Val6;
  public SharedPInt R_Val7;
  public SharedPInt R_Val8;
  public SharedPInt R_Val9;
  public SharedPInt R_Val10;

  public override void EditorInit()
  {
    this.r_skillID = SharedPInt.Acquire();
    this.R_Val1 = SharedPInt.Acquire();
    this.R_Val2 = SharedPInt.Acquire();
    this.R_Val3 = SharedPInt.Acquire();
    this.R_Val4 = SharedPInt.Acquire();
    this.R_Val5 = SharedPInt.Acquire();
    this.R_Val6 = SharedPInt.Acquire();
    this.R_Val7 = SharedPInt.Acquire();
    this.R_Val8 = SharedPInt.Acquire();
    this.R_Val9 = SharedPInt.Acquire();
    this.R_Val10 = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.inputUnit?.SafeSetReferenceID(uid);
    this.inputID?.SafeSetReferenceID(uid);
    this.r_skillID?.SafeSetReferenceID(uid);
    this.R_Val1?.SafeSetReferenceID(uid);
    this.R_Val2?.SafeSetReferenceID(uid);
    this.R_Val3?.SafeSetReferenceID(uid);
    this.R_Val4?.SafeSetReferenceID(uid);
    this.R_Val5?.SafeSetReferenceID(uid);
    this.R_Val6?.SafeSetReferenceID(uid);
    this.R_Val7?.SafeSetReferenceID(uid);
    this.R_Val8?.SafeSetReferenceID(uid);
    this.R_Val9?.SafeSetReferenceID(uid);
    this.R_Val10?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetLinkAndSkillIDComponent skillIdComponent = ReferencePool.Acquire<CommonGetLinkAndSkillIDComponent>();
    skillIdComponent.inputUnit = this.inputUnit?.Copy();
    skillIdComponent.inputID = this.inputID?.Copy();
    skillIdComponent.skillIndex = this.skillIndex;
    skillIdComponent.linkType = this.linkType;
    skillIdComponent.r_skillID = this.r_skillID?.Copy();
    skillIdComponent.R_Val1 = this.R_Val1?.Copy();
    skillIdComponent.R_Val2 = this.R_Val2?.Copy();
    skillIdComponent.R_Val3 = this.R_Val3?.Copy();
    skillIdComponent.R_Val4 = this.R_Val4?.Copy();
    skillIdComponent.R_Val5 = this.R_Val5?.Copy();
    skillIdComponent.R_Val6 = this.R_Val6?.Copy();
    skillIdComponent.R_Val7 = this.R_Val7?.Copy();
    skillIdComponent.R_Val8 = this.R_Val8?.Copy();
    skillIdComponent.R_Val9 = this.R_Val9?.Copy();
    skillIdComponent.R_Val10 = this.R_Val10?.Copy();
    return (IComponent) skillIdComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    SharedPInt inputId = this.inputID;
    if (inputId != null)
      ((IReference) inputId).Release();
    SharedPInt rSkillId = this.r_skillID;
    if (rSkillId != null)
      ((IReference) rSkillId).Release();
    SharedPInt rVal1 = this.R_Val1;
    if (rVal1 != null)
      ((IReference) rVal1).Release();
    SharedPInt rVal2 = this.R_Val2;
    if (rVal2 != null)
      ((IReference) rVal2).Release();
    SharedPInt rVal3 = this.R_Val3;
    if (rVal3 != null)
      ((IReference) rVal3).Release();
    SharedPInt rVal4 = this.R_Val4;
    if (rVal4 != null)
      ((IReference) rVal4).Release();
    SharedPInt rVal5 = this.R_Val5;
    if (rVal5 != null)
      ((IReference) rVal5).Release();
    SharedPInt rVal6 = this.R_Val6;
    if (rVal6 != null)
      ((IReference) rVal6).Release();
    SharedPInt rVal7 = this.R_Val7;
    if (rVal7 != null)
      ((IReference) rVal7).Release();
    SharedPInt rVal8 = this.R_Val8;
    if (rVal8 != null)
      ((IReference) rVal8).Release();
    SharedPInt rVal9 = this.R_Val9;
    if (rVal9 != null)
      ((IReference) rVal9).Release();
    SharedPInt rVal10 = this.R_Val10;
    if (rVal10 == null)
      return;
    ((IReference) rVal10).Release();
  }

  public override bool OnEnter()
  {
    this.r_skillID?.SetValue(0);
    if (this.inputID != null)
      return this.FindByID(this.inputID.Value);
    int skillId;
    if (this.inputUnit != null)
    {
      if (this.inputUnit.Value == null)
      {
        LogManager.LogError($"@策划 【通用获取link值与技能ID组件】传入的指定单位参数value为空,请检查配置! {this.OwnerExcelID}");
        return false;
      }
      if (this.inputUnit.Value is CharacterUnit characterUnit)
      {
        skillId = characterUnit.GetSkillID(this.skillIndex);
      }
      else
      {
        LogManager.LogError($"@策划 【通用获取link值与技能ID组件】传入的指定单位不是角色,请检查配置! {this.OwnerExcelID}");
        return false;
      }
    }
    else if (this.Caster is CharacterUnit caster)
    {
      skillId = caster.GetSkillID(this.skillIndex);
    }
    else
    {
      LogManager.LogError($"@策划 【通用获取link值与技能ID组件】创建者不是角色,请检查配置! {this.OwnerExcelID}");
      return false;
    }
    this.r_skillID?.SetValue(skillId);
    return this.FindByID(skillId);
  }

  public override bool OnExit() => true;

  private bool FindByID(int id)
  {
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(id);
    if (allValueSht == null)
    {
      LogManager.LogError($"@策划 获取[AllValueSht] weaponID: {id} 错误,请查看配置! {this.OwnerExcelID}");
      return false;
    }
    switch (this.linkType)
    {
      case LinkType.LinkBuff:
        this.SetValue(allValueSht.LinkBuff);
        break;
      case LinkType.LinkPrefab:
        this.SetValue(allValueSht.LinkPrefab);
        break;
      case LinkType.LinkPool:
        this.SetValue(allValueSht.LinkPool);
        break;
      case LinkType.LinkSpawner:
        this.SetValue(allValueSht.LinkSpawner);
        break;
      case LinkType.LinkEntity:
        this.SetValue(allValueSht.LinkEntity);
        break;
      case LinkType.LinkCard:
        this.SetValue(allValueSht.LinkCard);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  private void SetValue(int[] value)
  {
    for (int index = 0; index < value.Length; ++index)
    {
      SharedPInt sharedPint;
      switch (index)
      {
        case 0:
          sharedPint = this.R_Val1;
          break;
        case 1:
          sharedPint = this.R_Val2;
          break;
        case 2:
          sharedPint = this.R_Val3;
          break;
        case 3:
          sharedPint = this.R_Val4;
          break;
        case 4:
          sharedPint = this.R_Val5;
          break;
        case 5:
          sharedPint = this.R_Val6;
          break;
        case 6:
          sharedPint = this.R_Val7;
          break;
        case 7:
          sharedPint = this.R_Val8;
          break;
        case 8:
          sharedPint = this.R_Val9;
          break;
        case 9:
          sharedPint = this.R_Val10;
          break;
        default:
          return;
      }
      sharedPint.SetValue(value[index]);
    }
  }
}
