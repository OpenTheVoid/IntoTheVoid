// Decompiled with JetBrains decompiler
// Type: CommonAddModComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.DesData;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonAddModComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBool M_addOrRmv;
  public SharedPInt M_ModID;
  public SharedPFloat M_ModLV;
  public SharedPFloat M_ModVal1;

  public override void EditorInit()
  {
    this.M_addOrRmv = SharedPBool.Acquire();
    this.M_addOrRmv.Value = true;
    this.M_ModID = SharedPInt.Acquire();
    this.M_ModLV = SharedPFloat.Acquire();
    this.M_ModVal1 = SharedPFloat.EditorAcquire(1f);
  }

  public override void OnAwake(int uid)
  {
    this.M_addOrRmv?.SafeSetReferenceID(uid);
    this.M_ModID?.SafeSetReferenceID(uid);
    this.BeUnit?.SafeSetReferenceID(uid);
    this.M_ModLV?.SafeSetReferenceID(uid);
    this.M_ModVal1?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonAddModComponent commonAddModComponent = ReferencePool.Acquire<CommonAddModComponent>();
    commonAddModComponent.M_addOrRmv = this.M_addOrRmv?.Copy();
    commonAddModComponent.M_ModID = this.M_ModID?.Copy();
    commonAddModComponent.BeUnit = this.BeUnit?.Copy();
    commonAddModComponent.M_ModLV = this.M_ModLV?.Copy();
    commonAddModComponent.M_ModVal1 = this.M_ModVal1?.Copy();
    return (IComponent) commonAddModComponent;
  }

  public override void Clear()
  {
    SharedPBool addOrRmv = this.M_addOrRmv;
    if (addOrRmv != null)
      ((IReference) addOrRmv).Release();
    SharedPInt modId = this.M_ModID;
    if (modId != null)
      ((IReference) modId).Release();
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPFloat modLv = this.M_ModLV;
    if (modLv != null)
      ((IReference) modLv).Release();
    SharedPFloat modVal1 = this.M_ModVal1;
    if (modVal1 == null)
      return;
    ((IReference) modVal1).Release();
  }

  public override bool OnEnter()
  {
    if (this.BeUnit == null)
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          this.GetAttr(this.Self.OriginalCreator);
          break;
        case ComponentType.SKill:
          this.GetAttr(this.Self.OriginalCreator);
          break;
        case ComponentType.Buff:
          this.GetAttr(((BuffUnit) this.Self).Target?.GetBeUnit());
          break;
      }
    }
    else
    {
      TPS.RunTime.BeUnit caster = this.BeUnit?.GetValue();
      if (caster == null)
        LogManager.LogError("@策划 【添加或移除角色动态Mod】指定目标值为null,请查看配置!" + this.Self.ExcelID.ToString());
      else
        this.GetAttr(caster);
    }
    return base.OnEnter();
  }

  private bool GetAttr(TPS.RunTime.BeUnit caster)
  {
    SharedPInt modId = this.M_ModID;
    int num1 = modId != null ? modId.GetValue() : 0;
    SharedPFloat modLv = this.M_ModLV;
    int num2 = modLv != null ? (int) modLv.GetValue() : 0;
    SharedPFloat modVal1 = this.M_ModVal1;
    float modval1 = modVal1 != null ? modVal1.GetValue() : 0.0f;
    SharedPBool addOrRmv = this.M_addOrRmv;
    bool flag = addOrRmv != null && addOrRmv.GetValue();
    ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(num1);
    if (modSht == null)
      return true;
    if (caster is CharacterUnit characterUnit)
    {
      if (flag)
      {
        Dictionary<int, (System.Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(num1, num2, modval1);
        Singleton<LevelManager>.instance.levelModData?.AddModToCharacter(characterUnit, modSht, num2, modTypeValue);
        if (modTypeValue != null)
          IDictionaryPool<int, (System.Type, float, string)>.Release(modTypeValue);
      }
      else
      {
        Dictionary<int, (System.Type, float, string)> modTypeValue = ValueDesData.GetModTypeValue(num1, num2, modval1);
        Singleton<LevelManager>.instance.levelModData?.RemoveModToCharacter(characterUnit, modSht, num2, modTypeValue);
        if (modTypeValue != null)
          IDictionaryPool<int, (System.Type, float, string)>.Release(modTypeValue);
      }
    }
    else
      LogManager.LogError("@策划 【添加或移除角色动态Mod】目标不是角色！,请查看配置!" + this.Self.ExcelID.ToString());
    return true;
  }
}
