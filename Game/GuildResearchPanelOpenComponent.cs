// Decompiled with JetBrains decompiler
// Type: GuildResearchPanelOpenComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class GuildResearchPanelOpenComponent : EntityComponentBase
{
  public ResearchType researchType;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    GuildResearchPanelOpenComponent panelOpenComponent = ReferencePool.Acquire<GuildResearchPanelOpenComponent>();
    panelOpenComponent.researchType = this.researchType;
    return (IComponent) panelOpenComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OpenGuildResearchWindow();
    return true;
  }

  public override bool OnExit() => true;

  private void OpenGuildResearchWindow()
  {
    ValueTuple<ResearchTag> valueTuple = new ValueTuple<ResearchTag>(((ResearchTag) this.ConvertToResearchTag(this.researchType)));
    GlobalEvent.DispatchEvent("LuaOpenWindow", (object) LuaWindowConfig.GuildResearchWindow, (object) valueTuple);
  }

  private object ConvertToResearchTag(ResearchType type)
  {
    switch (type)
    {
      case ResearchType.Character:
        return (object) ResearchTag.Character;
      case ResearchType.Weapon:
        return (object) ResearchTag.Weapon;
      case ResearchType.Furniture:
        return (object) ResearchTag.Furniture;
      default:
        return (object) ResearchTag.Character;
    }
  }
}
