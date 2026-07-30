// Decompiled with JetBrains decompiler
// Type: CommonUnitModifierComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonUnitModifierComponent : CommonComponentBase
{
  public SharedPBeUnit m_BeUnit;
  public IUnitModifier m_ModifierInter;

  public override void EditorInit() => this.m_BeUnit = SharedPBeUnit.Acquire();

  public override void OnAwake(int uid)
  {
    this.m_BeUnit?.SafeSetReferenceID(uid);
    this.m_ModifierInter?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonUnitModifierComponent modifierComponent = ReferencePool.Acquire<CommonUnitModifierComponent>();
    modifierComponent.m_BeUnit = this.m_BeUnit?.Copy();
    modifierComponent.m_ModifierInter = this.m_ModifierInter?.Copy();
    return (IComponent) modifierComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.m_BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    IUnitModifier modifierInter = this.m_ModifierInter;
    if (modifierInter == null)
      return;
    ((IReference) modifierInter).Release();
  }

  public override bool OnEnter()
  {
    this.m_ModifierInter?.Modifier(this.m_BeUnit?.Value ?? this.Caster);
    return true;
  }
}
