// Decompiled with JetBrains decompiler
// Type: CollectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CollectionComponent : EntityComponentBase
{
  public SharedPInt id;

  public override void OnAwake(int uid) => this.id?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CollectionComponent collectionComponent = ReferencePool.Acquire<CollectionComponent>();
    collectionComponent.id = this.id?.Copy();
    return (IComponent) collectionComponent;
  }

  public override void Clear()
  {
    SharedPInt id = this.id;
    if (id == null)
      return;
    ((IReference) id).Release();
  }

  public override bool OnEnter() => base.OnEnter();

  public override bool OnExit() => base.OnExit();
}
