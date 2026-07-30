// Decompiled with JetBrains decompiler
// Type: CreateInteractButtonComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CreateInteractButtonComponent : EntityComponentBase
{
  public ICreateInteractButton[] CreateInteractButton;

  public override void OnAwake(int uid)
  {
    ICreateInteractButton[] createInteractButton = this.CreateInteractButton;
    if (createInteractButton == null)
      return;
    createInteractButton.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CreateInteractButtonComponent interactButtonComponent = ReferencePool.Acquire<CreateInteractButtonComponent>();
    ICreateInteractButton[] createInteractButton = this.CreateInteractButton;
    interactButtonComponent.CreateInteractButton = createInteractButton != null ? createInteractButton.Copy() : (ICreateInteractButton[]) null;
    return (IComponent) interactButtonComponent;
  }

  public override void Clear()
  {
    ICreateInteractButton[] createInteractButton = this.CreateInteractButton;
    if (createInteractButton == null)
      return;
    createInteractButton.Release();
  }

  public override bool OnEnter()
  {
    if (this.CreateInteractButton == null)
      return false;
    for (int index = 0; index < this.CreateInteractButton.Length; ++index)
      this.CreateInteractButton[index]?.Invoke(this.m_Entity, index + 1);
    return true;
  }

  public override bool OnExit() => true;
}
