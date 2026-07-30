// Decompiled with JetBrains decompiler
// Type: CommonReturnNumFromArrayComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonReturnNumFromArrayComponent : CommonComponentBase
{
  public IGetNumFromArray func;

  public override void OnAwake(int uid) => this.func?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonReturnNumFromArrayComponent fromArrayComponent = ReferencePool.Acquire<CommonReturnNumFromArrayComponent>();
    fromArrayComponent.func = this.func?.Copy();
    return (IComponent) fromArrayComponent;
  }

  public override void Clear()
  {
    IGetNumFromArray func = this.func;
    if (func == null)
      return;
    ((IReference) func).Release();
  }

  public override bool OnEnter()
  {
    this.func?.Invoke();
    return true;
  }

  public override bool OnExit() => true;
}
