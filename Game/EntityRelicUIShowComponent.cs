// Decompiled with JetBrains decompiler
// Type: EntityRelicUIShowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
public class EntityRelicUIShowComponent : EntityComponentBase
{
  private bool addEvent;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<EntityRelicUIShowComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.addEvent = false;
    if (this.m_Entity == null || (UnityEngine.Object) this.m_Entity.beObject == (UnityEngine.Object) null)
    {
      LogManager.LogError("Entity ==null,无法获取relic数据 ");
      return false;
    }
    if (Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData)
    {
      BuildItemData itemData;
      bool entityRelic = battleModeData.poolData.GetEntityRelic(this.m_Entity.UID, out itemData);
      if (itemData.itemID > 0 & entityRelic)
        this.ShowRelic(itemData.itemID);
    }
    else
    {
      int itemID;
      bool entityRelicItem = Singleton<LevelManager>.instance.GetEntityRelicItem(this.m_Entity.UID, out itemID);
      if (itemID > 0 & entityRelicItem)
        this.ShowRelic(itemID);
    }
    return true;
  }

  private void ShowRelic(int itemID)
  {
    if (Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID) == null)
      return;
    GlobalEvent.DispatchEvent("UIShowRelic", (object) itemID);
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, nameof (OnCharacterExit), new Action<CharacterObject>(this.OnCharacterExit));
    GlobalEvent.DispatchEvent("UIHideRelic");
  }

  public override bool OnExit()
  {
    this.addEvent = false;
    return true;
  }
}
