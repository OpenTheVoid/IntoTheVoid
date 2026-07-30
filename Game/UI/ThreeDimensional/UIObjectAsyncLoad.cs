// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObjectAsyncLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public class UIObjectAsyncLoad
{
  public static async UniTask StartUIObjectTask(
    GameObject role,
    CharaWFData dataInter,
    bool fromTeam = false)
  {
    Transform roleTrans;
    if (!(bool) (UnityEngine.Object) role)
    {
      roleTrans = (Transform) null;
    }
    else
    {
      AccessoryLoadGroupFlag groupFlag = fromTeam ? AccessoryLoadGroupFlag.Team : AccessoryLoadGroupFlag.Show;
      roleTrans = role.transform;
      CharaWFData fwData = dataInter;
      Singleton<CharacterManager>.instance.ChangeCharacterWeapon(roleTrans, fwData.weaponShtID, (Action<List<Transform>>) null);
      List<int> accessoryIDList = IPool<int>.Get();
      List<int> indexList = IPool<int>.Get();
      if (fwData.accessoryData.cloakShtID > 0)
        await Singleton<CharacterManager>.instance.SetCloakCommonAcc(roleTrans, fwData.accessoryData.cloakShtID, fwData.frameSuitShtID, AccessoryLoadGroupFlag.Show);
      else
        Singleton<CharacterManager>.instance.RemoveCloak(role.transform);
      if (!(bool) (UnityEngine.Object) roleTrans)
      {
        IPool<int>.Release(accessoryIDList);
        IPool<int>.Release(indexList);
        roleTrans = (Transform) null;
      }
      else
      {
        fwData.WrapAccessory(roleTrans, ref accessoryIDList, ref indexList);
        await Singleton<CharacterManager>.instance.ChangeCharacterAccessoryArray(roleTrans, fwData.frameSuitShtID, groupFlag, accessoryIDList, indexList, (Action<List<Transform>>) null);
        if (fwData.accessoryData.tailShtID > 0)
        {
          CommonEntityData commonEntityData1 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.tailShtID, fwData.frameSuitShtID, 9, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 9, AccessoryType.Tail);
        if (fwData.accessoryData.helmetShtID > 0)
        {
          CommonEntityData commonEntityData2 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.helmetShtID, fwData.frameSuitShtID, 10, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 10, AccessoryType.Helmet);
        if (fwData.accessoryData.circletShtID > 0)
        {
          CommonEntityData commonEntityData3 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.circletShtID, fwData.frameSuitShtID, 11, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 11, AccessoryType.Circlet);
        if (fwData.accessoryData.afterimageShtID > 0)
        {
          CommonEntityData commonEntityData4 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.afterimageShtID, fwData.frameSuitShtID, 12, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 12, AccessoryType.Afterimage);
        if (fwData.accessoryData.suspensionShtID > 0 && !fromTeam)
        {
          CommonEntityData commonEntityData5 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.suspensionShtID, fwData.frameSuitShtID, 13, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 13, AccessoryType.Suspension);
        if (fwData.accessoryData.phantomShtID > 0)
        {
          CommonEntityData commonEntityData6 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.phantomShtID, fwData.frameSuitShtID, 14, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 14, AccessoryType.Phantom);
        if (fwData.accessoryData.wingShtID > 0)
        {
          CommonEntityData commonEntityData7 = await Singleton<CharacterManager>.instance.ChangeCharacterCommonAccessory(roleTrans, fwData.accessoryData.wingShtID, fwData.frameSuitShtID, 15, AccessoryLoadGroupFlag.Show);
        }
        else
          Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(roleTrans, 15, AccessoryType.Wing);
        IPool<int>.Release(accessoryIDList);
        IPool<int>.Release(indexList);
        accessoryIDList = (List<int>) null;
        indexList = (List<int>) null;
        roleTrans = (Transform) null;
      }
    }
  }

  public static async UniTask StartUIObjectTask(
    GameObject role,
    PetHelpData dataInter,
    Action<List<Transform>> allPetAppearanceLoadFun = null,
    Action<Transform> lightEntityLoadFun = null)
  {
    Transform roleTrans;
    PetHelpData petHelp;
    if (!(bool) (UnityEngine.Object) role)
    {
      roleTrans = (Transform) null;
      petHelp = new PetHelpData();
    }
    else
    {
      roleTrans = role.transform;
      petHelp = dataInter;
      UniTask uniTask = Singleton<CharacterManager>.instance.ChangePetAppearanceArray(roleTrans, petHelp.petID, petHelp.petAppearanceIDs, allPetAppearanceLoadFun);
      await uniTask;
      uniTask = Singleton<CharacterManager>.instance.SetPetLightEffect(roleTrans, petHelp.petLight, lightEntityLoadFun);
      await uniTask;
      Singleton<CharacterManager>.instance.SetPetColor(roleTrans, dataInter.colorIndex, petHelp.petLight);
      roleTrans = (Transform) null;
      petHelp = new PetHelpData();
    }
  }
}
