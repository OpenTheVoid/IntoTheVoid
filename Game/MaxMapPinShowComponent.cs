// Decompiled with JetBrains decompiler
// Type: MaxMapPinShowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class MaxMapPinShowComponent : EntityComponentBase
{
  public SharedPBool IsShow;

  public override void OnAwake(int uid) => this.IsShow?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    MaxMapPinShowComponent pinShowComponent = ReferencePool.Acquire<MaxMapPinShowComponent>();
    pinShowComponent.IsShow = this.IsShow?.Copy();
    return (IComponent) pinShowComponent;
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
    if ((bool) (Object) this.m_EntityObj)
    {
      EntityObject mEntityObj = this.m_EntityObj;
      SharedPBool isShow = this.IsShow;
      int num = isShow != null ? (isShow.Value ? 1 : 0) : 1;
      mEntityObj.showInMaxMap = num != 0;
    }
    return true;
  }

  public override bool OnExit() => true;
}
