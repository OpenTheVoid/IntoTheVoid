// Decompiled with JetBrains decompiler
// Type: InteractionInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class InteractionInfoComponent : EntityComponentBase
{
  public SharedPBool Show;
  public SharedPBool IsExtraShow;
  public InteractionInfoFlag Flag;

  public override void EditorInit()
  {
    this.Show = SharedPBool.Acquire(true);
    this.IsExtraShow = SharedPBool.Acquire(true);
  }

  public override void OnAwake(int uid)
  {
    this.Show?.SafeSetReferenceID(uid);
    this.IsExtraShow?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    InteractionInfoComponent interactionInfoComponent = ReferencePool.Acquire<InteractionInfoComponent>();
    interactionInfoComponent.Show = this.Show?.Copy();
    interactionInfoComponent.IsExtraShow = this.IsExtraShow?.Copy();
    interactionInfoComponent.Flag = this.Flag;
    return (IComponent) interactionInfoComponent;
  }

  public override void Clear()
  {
    SharedPBool show = this.Show;
    if (show != null)
      ((IReference) show).Release();
    SharedPBool isExtraShow = this.IsExtraShow;
    if (isExtraShow == null)
      return;
    ((IReference) isExtraShow).Release();
  }

  public override bool OnEnter()
  {
    InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
    if (linkInteractiveUnit == null || this.Show == null)
      return false;
    bool flag = this.Show.GetValue();
    bool? nullable = this.IsExtraShow?.GetValue();
    GlobalEvent.DispatchEvent("InteractionInfo", (object) linkInteractiveUnit, (object) flag, (object) nullable, (object) this.Flag);
    return true;
  }

  public override bool OnExit() => true;
}
