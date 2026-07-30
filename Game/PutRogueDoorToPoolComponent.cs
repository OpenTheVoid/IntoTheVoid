// Decompiled with JetBrains decompiler
// Type: PutRogueDoorToPoolComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class PutRogueDoorToPoolComponent : EntityComponentBase
{
  private bool hadInit;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<PutRogueDoorToPoolComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.hadInit)
      return false;
    this.hadInit = true;
    if (!(Singleton<MapManager>.instance.activeRoom is RogueRoom activeRoom))
      return false;
    activeRoom.PutDoorLoopItem2Pool(this.m_Entity.UID);
    return true;
  }

  public override bool OnExit()
  {
    this.hadInit = false;
    return true;
  }
}
