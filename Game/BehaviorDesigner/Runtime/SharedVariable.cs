// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedVariable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

public abstract class SharedVariable
{
  [SerializeField]
  private bool mIsShared;
  [SerializeField]
  private bool mIsGlobal;
  [SerializeField]
  private bool mIsDynamic;
  [SerializeField]
  private string mName;
  [SerializeField]
  private string mPropertyMapping;
  [SerializeField]
  private GameObject mPropertyMappingOwner;
  [SerializeField]
  private bool mNetworkSync;
  private Behavior mOwner;

  public bool IsShared
  {
    get => this.mIsShared;
    set => this.mIsShared = value;
  }

  public bool IsGlobal
  {
    get => this.mIsGlobal;
    set => this.mIsGlobal = value;
  }

  public bool IsDynamic
  {
    get => this.mIsDynamic;
    set => this.mIsDynamic = value;
  }

  public string Name
  {
    get => this.mName;
    set => this.mName = value;
  }

  public string PropertyMapping
  {
    get => this.mPropertyMapping;
    set => this.mPropertyMapping = value;
  }

  public GameObject PropertyMappingOwner
  {
    get => this.mPropertyMappingOwner;
    set => this.mPropertyMappingOwner = value;
  }

  public bool NetworkSync
  {
    get => RoomManagerDemo.IsInRoom;
    set => this.mNetworkSync = value;
  }

  public Behavior Owner
  {
    get => this.mOwner;
    set => this.mOwner = value;
  }

  public bool IsNone => this.mIsShared && string.IsNullOrEmpty(this.mName);

  public void ValueChanged()
  {
    if (!RoomManagerDemo.IsInRoom || this.mIsGlobal || !((Object) this.mOwner != (Object) null))
      return;
    this.mOwner.DirtyVariable(this);
  }

  public virtual void InitializePropertyMapping(BehaviorSource behaviorSource)
  {
  }

  public abstract object GetValue();

  public abstract void SetValue(object value);
}
