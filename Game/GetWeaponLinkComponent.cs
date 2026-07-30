// Decompiled with JetBrains decompiler
// Type: GetWeaponLinkComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class GetWeaponLinkComponent : EntityComponentBase
{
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
    GetWeaponLinkComponent weaponLinkComponent = ReferencePool.Acquire<GetWeaponLinkComponent>();
    weaponLinkComponent.linkType = this.linkType;
    weaponLinkComponent.R_Val1 = this.R_Val1?.Copy();
    weaponLinkComponent.R_Val2 = this.R_Val2?.Copy();
    weaponLinkComponent.R_Val3 = this.R_Val3?.Copy();
    weaponLinkComponent.R_Val4 = this.R_Val4?.Copy();
    weaponLinkComponent.R_Val5 = this.R_Val5?.Copy();
    weaponLinkComponent.R_Val6 = this.R_Val6?.Copy();
    weaponLinkComponent.R_Val7 = this.R_Val7?.Copy();
    weaponLinkComponent.R_Val8 = this.R_Val8?.Copy();
    weaponLinkComponent.R_Val9 = this.R_Val9?.Copy();
    weaponLinkComponent.R_Val10 = this.R_Val10?.Copy();
    return (IComponent) weaponLinkComponent;
  }

  public override void Clear()
  {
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
    this.GetWeaponLinkComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<GetWeaponLinkComponent>("GetWeaponLinkComponent_OnExit", this);
    return base.OnExit();
  }

  private void GetWeaponLinkComponentOnEnter(GetWeaponLinkComponent com)
  {
    int weaponId = Singleton<CharacterManager>.GetInstance().Character.WeaponID;
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(weaponId);
    if (allValueSht == null)
    {
      LogManager.ECLogError((EntityComponentBase) com, $"@策划 获取[AllValueSht] weaponID: {weaponId} 错误,请查看配置!");
    }
    else
    {
      switch (com.linkType)
      {
        case LinkType.LinkBuff:
          _setValue(allValueSht.LinkBuff);
          break;
        case LinkType.LinkPrefab:
          _setValue(allValueSht.LinkPrefab);
          break;
        case LinkType.LinkPool:
          _setValue(allValueSht.LinkPool);
          break;
        case LinkType.LinkSpawner:
          _setValue(allValueSht.LinkSpawner);
          break;
        case LinkType.LinkEntity:
          _setValue(allValueSht.LinkEntity);
          break;
        case LinkType.LinkCard:
          _setValue(allValueSht.LinkCard);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }

    SharedPInt _GetReturnValue(int index)
    {
      switch (index)
      {
        case 0:
          return com.R_Val1;
        case 1:
          return com.R_Val2;
        case 2:
          return com.R_Val3;
        case 3:
          return com.R_Val4;
        case 4:
          return com.R_Val5;
        case 5:
          return com.R_Val6;
        case 6:
          return com.R_Val7;
        case 7:
          return com.R_Val8;
        case 8:
          return com.R_Val9;
        case 9:
          return com.R_Val10;
        default:
          LogManager.ECLogError((EntityComponentBase) com, $"{index} > 9");
          return (SharedPInt) null;
      }
    }

    void _setValue(int[] value)
    {
      for (int index = 0; index < value.Length; ++index)
        _GetReturnValue(index)?.SetValue(value[index]);
    }
  }
}
