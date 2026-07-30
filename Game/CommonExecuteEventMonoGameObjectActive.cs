// Decompiled with JetBrains decompiler
// Type: CommonExecuteEventMonoGameObjectActive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class CommonExecuteEventMonoGameObjectActive : CommonComponentBase
{
  public SharedPString Tag;
  public SharedPBool Active;

  public override void OnAwake(int uid)
  {
    this.Tag?.SafeSetReferenceID(uid);
    this.Active?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonExecuteEventMonoGameObjectActive gameObjectActive = ReferencePool.Acquire<CommonExecuteEventMonoGameObjectActive>();
    gameObjectActive.Tag = this.Tag?.Copy();
    gameObjectActive.Active = this.Active?.Copy();
    return (IComponent) gameObjectActive;
  }

  public override void Clear()
  {
    SharedPString tag = this.Tag;
    if (tag != null)
      ((IReference) tag).Release();
    SharedPBool active = this.Active;
    if (active == null)
      return;
    ((IReference) active).Release();
  }

  public override bool OnEnter()
  {
    if (this.Tag == null)
      return false;
    SharedPBool active = this.Active;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<string, bool>("GameObjectActiveEvent", this.Tag.Value, active != null && active.Value);
    return true;
  }

  public override bool OnExit() => true;
}
