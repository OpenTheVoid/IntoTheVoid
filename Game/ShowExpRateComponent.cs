// Decompiled with JetBrains decompiler
// Type: ShowExpRateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.Lua;
using TPS.RunTime;

#nullable disable
public class ShowExpRateComponent : EntityComponentBase
{
  public SharedPBool IsShow;

  public override void EditorInit() => this.IsShow = SharedPBool.Acquire();

  public override void OnAwake(int uid) => this.IsShow?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    ShowExpRateComponent expRateComponent = ReferencePool.Acquire<ShowExpRateComponent>();
    expRateComponent.IsShow = this.IsShow?.Copy();
    return (IComponent) expRateComponent;
  }

  public override void Clear()
  {
    SharedPBool isShow = this.IsShow;
    if (isShow == null)
      return;
    ((IReference) isShow).Release();
  }

  public override bool OnEnter()
  {
    if (this.IsShow == null)
      return false;
    LuaCSharpBridgeUtil.DispatchShowExpRateEvent(this.IsShow.GetValue());
    return true;
  }

  public override bool OnExit() => true;
}
