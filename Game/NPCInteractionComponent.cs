// Decompiled with JetBrains decompiler
// Type: NPCInteractionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class NPCInteractionComponent : EntityComponentBase
{
  public INpcModifier m_ModifierInter;

  public override void EditorInit() => this.m_ModifierInter?.EditorInit();

  public override void OnAwake(int uid) => this.m_ModifierInter?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    NPCInteractionComponent interactionComponent = ReferencePool.Acquire<NPCInteractionComponent>();
    interactionComponent.m_ModifierInter = this.m_ModifierInter?.Copy();
    return (IComponent) interactionComponent;
  }

  public override void Clear()
  {
    INpcModifier modifierInter = this.m_ModifierInter;
    if (modifierInter == null)
      return;
    ((IReference) modifierInter).Release();
  }

  public override bool OnEnter()
  {
    this.m_ModifierInter?.Modifier(this.m_Entity.OriginalCreator);
    return true;
  }

  public override bool OnExit() => true;
}
