// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureCityPreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using GameFramework.Fsm;
using GameFramework.PreLoad;
using GameFramework.Procedure;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ProcedureCityPreLoad : ProcedureBase
{
  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    ISubLevel levelInterface = Singleton<LevelManager>.instance.levelInterface;
    if (levelInterface is LevelFightManager)
      levelInterface.Clear();
    RenderMachineMgr.EnterState(RenderStateType.JustPanelState);
    this.ResetGameEntry();
  }

  protected override void ResetGameEntry()
  {
    base.ResetGameEntry();
    this.AsyncResetGameEntry().Forget();
  }

  protected async UniTaskVoid AsyncResetGameEntry()
  {
    int num = await UniTask.DelayFrame(0);
    await this.SetLevelData();
    this.StartLoad().Forget();
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    AutoReconnectController.IsOpen = false;
    base.OnLeave(procedureOwner, isShutdown);
  }

  private async UniTask SetLevelData()
  {
    PetItemData petItemData = (PetItemData) null;
    if (Singleton<CharacterManager>.instance.mainPosPetSeqID > 0)
      petItemData = AttributeCalculateUtility.GetPetDataBySeqID(Singleton<CharacterManager>.instance.mainPosPetSeqID);
    ItemData frameDataBySeqId = Singleton<FriendlyUnitAttributeService>.instance.GetFrameDataBySeqID(Singleton<CharacterManager>.instance.mainPosFrameSeqID);
    if (frameDataBySeqId != null)
      await this.SetLevelData(ExcelUtility.GetShtByItemLinkID<FrameSht>(frameDataBySeqId.ItemID).Character, frameDataBySeqId, petItemData);
    else
      Debug.LogError((object) $"Bug!![流程卡死] 没有找到主位Frame信息 FrameSeqID={Singleton<CharacterManager>.instance.mainPosFrameSeqID}");
  }

  private async UniTask SetLevelData(
    int mainCharaID,
    ItemData frameItemData,
    PetItemData petItemData)
  {
    if (mainCharaID <= 0)
    {
      LogManager.LogError("获取队长信息失败");
    }
    else
    {
      if (Singleton<LevelManager>.instance.levelInterface == null)
      {
        Singleton<LevelManager>.instance.EnterFirstCityLevel();
        await UniTask.WaitUntil((Func<bool>) (() => Singleton<LevelManager>.instance.levelBeginRes != null));
      }
      Singleton<LevelManager>.instance.SetCharacterSquad(new Dictionary<int, ItemData>()
      {
        {
          1,
          frameItemData
        }
      });
      if (petItemData != null)
        Singleton<LevelManager>.instance.SetLevelPet(petItemData);
      Singleton<LevelManager>.instance.mainCharaID = mainCharaID;
      Singleton<LevelManager>.instance.support1CharaID = 0;
      Singleton<LevelManager>.instance.support2CharaID = 0;
      Singleton<MapManager>.instance.InitialMapData();
    }
  }

  private async UniTaskVoid StartLoad()
  {
    ProcedureCityPreLoad procedureCityPreLoad = this;
    Application.backgroundLoadingPriority = ThreadPriority.High;
    await ResourceManager.HideAllEntities();
    procedureCityPreLoad.PreAddGroup();
    GameGlobalManager.LoadTask = (OnPreLoadBase) new GameCityPreLoad();
    GameGlobalManager.LoadTask.SetLoadLimit(126);
    int num = await GameGlobalManager.LoadTask.Load() ? 1 : 0;
    PreloadCoordinator.Instance.EndScopeAndApplyTransition();
    await UniTask.WaitUntil((Func<bool>) (() => !GameEntry.Scene.SceneIsUnloading("Assets/Scenes/NewMainScene.unity")));
    await ResourceManager.AsyncRelease();
    procedureCityPreLoad.LoadEnd();
  }

  private void LoadEnd()
  {
    EntityExtension.Set3DEntityGroupExpire(float.MaxValue, float.MaxValue);
    (this).ChangeState<ProcedureCity>(this.m_ProcedureOwner);
  }
}
