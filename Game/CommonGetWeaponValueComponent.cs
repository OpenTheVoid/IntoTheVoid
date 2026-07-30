// Decompiled with JetBrains decompiler
// Type: CommonGetWeaponValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetWeaponValueComponent : CommonComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPFloat R_Val1;
  public SharedPFloat R_Val2;
  public SharedPFloat R_Val3;
  public SharedPFloat R_Val4;
  public SharedPFloat R_Val5;
  public SharedPFloat R_Val6;
  public SharedPFloat R_Val7;
  public SharedPFloat R_Val8;
  public SharedPFloat R_Val9;
  public SharedPFloat R_Val10;

  public override void EditorInit()
  {
    this.R_Val1 = SharedPFloat.Acquire();
    this.R_Val2 = SharedPFloat.Acquire();
    this.R_Val3 = SharedPFloat.Acquire();
    this.R_Val4 = SharedPFloat.Acquire();
    this.R_Val5 = SharedPFloat.Acquire();
    this.R_Val6 = SharedPFloat.Acquire();
    this.R_Val7 = SharedPFloat.Acquire();
    this.R_Val8 = SharedPFloat.Acquire();
    this.R_Val9 = SharedPFloat.Acquire();
    this.R_Val10 = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.inputUnit?.SafeSetReferenceID(uid);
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
    CommonGetWeaponValueComponent weaponValueComponent = ReferencePool.Acquire<CommonGetWeaponValueComponent>();
    weaponValueComponent.inputUnit = this.inputUnit?.Copy();
    weaponValueComponent.R_Val1 = this.R_Val1?.Copy();
    weaponValueComponent.R_Val2 = this.R_Val2?.Copy();
    weaponValueComponent.R_Val3 = this.R_Val3?.Copy();
    weaponValueComponent.R_Val4 = this.R_Val4?.Copy();
    weaponValueComponent.R_Val5 = this.R_Val5?.Copy();
    weaponValueComponent.R_Val6 = this.R_Val6?.Copy();
    weaponValueComponent.R_Val7 = this.R_Val7?.Copy();
    weaponValueComponent.R_Val8 = this.R_Val8?.Copy();
    weaponValueComponent.R_Val9 = this.R_Val9?.Copy();
    weaponValueComponent.R_Val10 = this.R_Val10?.Copy();
    return (IComponent) weaponValueComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    SharedPFloat rVal1 = this.R_Val1;
    if (rVal1 != null)
      ((IReference) rVal1).Release();
    SharedPFloat rVal2 = this.R_Val2;
    if (rVal2 != null)
      ((IReference) rVal2).Release();
    SharedPFloat rVal3 = this.R_Val3;
    if (rVal3 != null)
      ((IReference) rVal3).Release();
    SharedPFloat rVal4 = this.R_Val4;
    if (rVal4 != null)
      ((IReference) rVal4).Release();
    SharedPFloat rVal5 = this.R_Val5;
    if (rVal5 != null)
      ((IReference) rVal5).Release();
    SharedPFloat rVal6 = this.R_Val6;
    if (rVal6 != null)
      ((IReference) rVal6).Release();
    SharedPFloat rVal7 = this.R_Val7;
    if (rVal7 != null)
      ((IReference) rVal7).Release();
    SharedPFloat rVal8 = this.R_Val8;
    if (rVal8 != null)
      ((IReference) rVal8).Release();
    SharedPFloat rVal9 = this.R_Val9;
    if (rVal9 != null)
      ((IReference) rVal9).Release();
    SharedPFloat rVal10 = this.R_Val10;
    if (rVal10 == null)
      return;
    ((IReference) rVal10).Release();
  }

  public override bool OnEnter()
  {
    this.ResetAllValues();
    if ((this.inputUnit?.Value ?? this.Caster) is CharacterUnit characterUnit)
      return this.TryGetWeaponValue(characterUnit.WeaponID);
    LogManager.LogError($"@策划 【通用获取武器Val数值】无效的单位类型 (配置ID: {this.OwnerExcelID})");
    return false;
  }

  public override bool OnExit() => true;

  private void ResetAllValues()
  {
    this.R_Val1?.SetValue(0.0f);
    this.R_Val2?.SetValue(0.0f);
    this.R_Val3?.SetValue(0.0f);
    this.R_Val4?.SetValue(0.0f);
    this.R_Val5?.SetValue(0.0f);
    this.R_Val6?.SetValue(0.0f);
    this.R_Val7?.SetValue(0.0f);
    this.R_Val8?.SetValue(0.0f);
    this.R_Val9?.SetValue(0.0f);
    this.R_Val10?.SetValue(0.0f);
  }

  private bool TryGetWeaponValue(int weaponID)
  {
    AllValueSht data = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(weaponID);
    if (data == null)
    {
      LogManager.LogError($"@策划 [通用获取武器Val数值] 无效的武器ID: {weaponID} (配置ID: {this.OwnerExcelID})");
      return false;
    }
    this.SetWeaponValues(data);
    return true;
  }

  private void SetWeaponValues(AllValueSht data)
  {
    this.R_Val1?.SetValue(data.Val_1);
    this.R_Val2?.SetValue(data.Val_2);
    this.R_Val3?.SetValue(data.Val_3);
    this.R_Val4?.SetValue(data.Val_4);
    this.R_Val5?.SetValue(data.Val_5);
    this.R_Val6?.SetValue(data.Val_6);
    this.R_Val7?.SetValue(data.Val_7);
    this.R_Val8?.SetValue(data.Val_8);
    this.R_Val9?.SetValue(data.Val_9);
    this.R_Val10?.SetValue(data.Val_10);
  }
}
