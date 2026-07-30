// Decompiled with JetBrains decompiler
// Type: ItemColliectionEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class ItemColliectionEntityComponent : EntityComponentBase
{
  public SharedPInt prefab1;
  public SharedPInt prefab2;
  public SharedPInt id;
  public SharedPBool canCollection;

  public override void OnAwake(int uid)
  {
    this.prefab1?.SafeSetReferenceID(uid);
    this.prefab2?.SafeSetReferenceID(uid);
    this.id?.SafeSetReferenceID(uid);
    this.canCollection?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ItemColliectionEntityComponent colliectionEntityComponent = ReferencePool.Acquire<ItemColliectionEntityComponent>();
    colliectionEntityComponent.prefab1 = this.prefab1?.Copy();
    colliectionEntityComponent.prefab2 = this.prefab2?.Copy();
    colliectionEntityComponent.id = this.id?.Copy();
    colliectionEntityComponent.canCollection = this.canCollection?.Copy();
    return (IComponent) colliectionEntityComponent;
  }

  public override void Clear()
  {
    SharedPInt prefab1 = this.prefab1;
    if (prefab1 != null)
      ((IReference) prefab1).Release();
    SharedPInt prefab2 = this.prefab2;
    if (prefab2 != null)
      ((IReference) prefab2).Release();
    SharedPInt id = this.id;
    if (id != null)
      ((IReference) id).Release();
    SharedPBool canCollection = this.canCollection;
    if (canCollection == null)
      return;
    ((IReference) canCollection).Release();
  }

  public override bool OnEnter()
  {
    int itemId = this.m_Entity.itemID;
    this.canCollection.Value = false;
    if (itemId > 0)
    {
      ItemCollectionSht itemCollectionSht = Singleton<ExcelDataLoader>.instance.Get<ItemCollectionSht>(itemId);
      if (itemCollectionSht != null)
      {
        this.prefab1.Value = itemCollectionSht.Prefab1;
        this.prefab2.Value = itemCollectionSht.Prefab2;
        this.id.Value = itemId;
        this.canCollection.Value = true;
      }
    }
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
