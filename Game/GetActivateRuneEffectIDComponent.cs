// Decompiled with JetBrains decompiler
// Type: GetActivateRuneEffectIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;

#nullable disable
public class GetActivateRuneEffectIDComponent : EntityComponentBase
{
  public SharedPInt R_effectID;

  public override void OnAwake(int uid) => this.R_effectID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetActivateRuneEffectIDComponent effectIdComponent = ReferencePool.Acquire<GetActivateRuneEffectIDComponent>();
    effectIdComponent.R_effectID = this.R_effectID?.Copy();
    return (IComponent) effectIdComponent;
  }

  public override void Clear()
  {
    SharedPInt rEffectId = this.R_effectID;
    if (rEffectId == null)
      return;
    ((IReference) rEffectId).Release();
  }

  public override bool OnEnter()
  {
    EventParams.RuneTypeCacheData runeTypeCacheData;
    if (!this.m_Entity.TryGetSubEventArg<EventParams.RuneTypeCacheData>(EntitySubTriggerEventType.OnRuneActivate, out runeTypeCacheData))
    {
      LogManager.LogError($"@策划 获取{(Enum) EntitySubTriggerEventType.OnRuneActivate}参数失败，请检查配置");
      return false;
    }
    RuneType runeType = runeTypeCacheData.RuneType;
    if (this.m_Entity.OriginalCreator is InteractiveUnit originalCreator)
    {
      if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) originalCreator, "GameEventRunBox") is GameEventRuneBox specifyGameEvents))
      {
        LogManager.LogError($"entity={this.m_EntityObj.name} ，interUnit={originalCreator.beObject.name}没有GameEventRunBox");
        return false;
      }
      this.R_effectID?.SetValue(specifyGameEvents.GetDefaultEffectIDByRunType(runeType));
    }
    return true;
  }

  public override bool OnExit() => true;
}
