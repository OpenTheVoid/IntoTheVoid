// Decompiled with JetBrains decompiler
// Type: CommonEquipWeapon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class CommonEquipWeapon : CommonComponentBase
{
  public SharedPBeUnit Target;
  public SharedPInt WeaponID;
  public CommonDissolveComponent Dissolve;
  private CommonEntityData weapon;

  public override void EditorInit()
  {
    this.Target = SharedPBeUnit.Acquire();
    this.WeaponID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Target?.SafeSetReferenceID(this.UID);
    this.WeaponID?.SafeSetReferenceID(this.UID);
    if (this.Dissolve == null)
      return;
    this.Dissolve.UID = uid;
    this.Dissolve.OwnerExcelID = this.OwnerExcelID;
    this.Dissolve.Type = this.Type;
    this.Dissolve.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    CommonEquipWeapon commonEquipWeapon = ReferencePool.Acquire<CommonEquipWeapon>();
    commonEquipWeapon.Target = this.Target?.Copy();
    commonEquipWeapon.WeaponID = this.WeaponID?.Copy();
    commonEquipWeapon.Dissolve = (CommonDissolveComponent) this.Dissolve?.Copy();
    return (IComponent) commonEquipWeapon;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt weaponId = this.WeaponID;
    if (weaponId != null)
      ((IReference) weaponId).Release();
    this.Dissolve?.Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = (BeUnit) null;
    beUnit = this.Target != null ? this.Target.Value : this.Caster;
    if ((UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null)
      return false;
    SharedPInt weaponId = this.WeaponID;
    int value = weaponId != null ? weaponId.Value : 0;
    if (value <= 0)
      return false;
    bool hasDis = this.Dissolve != null;
    CharacterUnit characterUnit = beUnit as CharacterUnit;
    if (characterUnit != null)
    {
      Singleton<CharacterManager>.instance.ChangeCharacterWeapon(characterUnit.beObject.transform, value, (Action<List<Transform>>) (weapons =>
      {
        characterUnit.ReplaceWeaponID(value);
        Singleton<CharacterManager>.instance.CharacterObj.ReloadRuntime();
        if (!hasDis)
          return;
        this.Dissolve.OnEnter();
      }), !hasDis);
    }
    else
    {
      beUnit.AddPerformanceState(PerformFlag.WeaponPrefab);
      Singleton<CharacterManager>.instance.ChangeCharacterWeapon(beUnit.beObject.transform, value, (Action<List<Transform>>) (weapons =>
      {
        beUnit.beObject.ReloadRuntime();
        if (!hasDis)
          return;
        this.Dissolve.OnEnter();
      }), !hasDis);
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.weapon != null)
    {
      this.weapon?.OnRecycle();
      this.weapon = (CommonEntityData) null;
    }
    return true;
  }
}
