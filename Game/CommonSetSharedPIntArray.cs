// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPIntArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CommonSetSharedPIntArray : CommonComponentBase
{
  public CommonSetSharedPInt[] Array;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (this.Array == null)
      return;
    foreach (CommonSetSharedPInt commonSetSharedPint in this.Array)
      commonSetSharedPint?.OnEnter(context);
  }

  public override bool OnEnter() => true;

  public override void OnRuntimeExit(int uid)
  {
    base.OnRuntimeExit(uid);
    if (this.Array == null)
      return;
    foreach (CommonComponentBase commonComponentBase in this.Array)
      commonComponentBase.OnRuntimeExit(uid);
  }

  public override bool OnExit() => true;
}
