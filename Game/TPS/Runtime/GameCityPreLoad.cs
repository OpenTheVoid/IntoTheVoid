// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameCityPreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.PreLoad;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPS.RunTime.Level;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime;

public class GameCityPreLoad : OnPreLoadBase
{
  private Queue<(string, int)> _needLoadUIEntity;
  private Queue<string> luaScripts;

  public GameCityPreLoad()
  {
    // ISSUE: method pointer
    this.StartLoadEvent = (GameFrameworkAction<float>) Delegate.Combine((Delegate) this.StartLoadEvent, (Delegate) new GameFrameworkAction<float>(this.UIStartLoad));
    // ISSUE: method pointer
    this.LoadingEvent = (GameFrameworkAction<float>) Delegate.Combine((Delegate) this.LoadingEvent, (Delegate) new GameFrameworkAction<float>(this.UILoading));
    this.StartLoadEvent.Invoke(0.0f);
  }

  protected override void StartLoad()
  {
    base.StartLoad();
    PreloadCoordinator.Instance.BeginScope(Singleton<LevelManager>.instance.levelID.ToString());
    this.AsyncCollect();
  }

  protected async void AsyncCollect()
  {
    GameCityPreLoad gameCityPreLoad = this;
    int num = await UniTask.DelayFrame(0);
    gameCityPreLoad.CollectCharacterAsset();
    gameCityPreLoad.CollectCutScene();
    DynamicParamsPool.InitPoolBase();
    if (PreloadCoordinator.Instance.GetTotal() != 0)
      return;
    gameCityPreLoad._loadState = (PreLoadState) 4;
  }

  private void CollectCutScene()
  {
    int startCutScene = LevelParameterData.GetStartCutScene();
    if (startCutScene == 0)
      return;
    this.CollectCommonEntity(startCutScene, 1, "CommonEntity");
  }

  private void CollectCharacterAsset()
  {
    int[] numArray = new int[1]
    {
      Singleton<LevelManager>.instance.GetBattleMainCharacterID()
    };
    foreach (int excelID in numArray)
    {
      if (excelID > 0)
        this.LoadCharacterScript((CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<SelfUnit>(excelID));
    }
  }

  private void LoadCharacterScript(CharacterUnit beUnit)
  {
    int excelId = beUnit.ExcelID;
    FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter;
    if (beUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
      characterType = FriendCampUnitType.MechaCharacter;
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) beUnit);
    if (itemDataByCharacter != null)
    {
      int seqId = itemDataByCharacter.SeqID;
    }
    Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(itemDataByCharacter, out int _, out int _, out int _, out int _, out int _, characterType);
  }

  protected override void CollectCommonEntity(int id, int count = 1, string groupName = "CommonEntity")
  {
    base.CollectCommonEntity(id, count, groupName);
  }
}
