// Decompiled with JetBrains decompiler
// Type: DropEntityBuildRelicComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
public class DropEntityBuildRelicComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<DropEntityBuildRelicComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null || (Object) this.m_Entity.beObject == (Object) null)
    {
      LogManager.LogError("Entity ==null,无法获取relic数据 ");
      return false;
    }
    return Singleton<MapManager>.instance.GetBattleModeData() is RogueMode battleModeData && battleModeData.poolData.SelectEntityRelic(this.m_Entity.UID, out BuildItemData _);
  }

  public override bool OnExit() => true;
}
