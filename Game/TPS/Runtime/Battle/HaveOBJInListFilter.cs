// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HaveOBJInListFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class HaveOBJInListFilter : IGameObjectPredict
{
  public SharedPGameObject beGameObject;

  protected override bool _invoke(GameObject obj)
  {
    return !((Object) obj == (Object) null) && (Object) this.beGameObject.Value == (Object) obj;
  }

  public override void SafeSetReferenceID(int uid) => this.beGameObject?.SafeSetReferenceID(uid);

  public override IGameObjectPredict Copy()
  {
    HaveOBJInListFilter haveObjInListFilter = ReferencePool.Acquire<HaveOBJInListFilter>();
    haveObjInListFilter.m_Reverse = this.m_Reverse;
    haveObjInListFilter.beGameObject = this.beGameObject?.Copy();
    return (IGameObjectPredict) haveObjInListFilter;
  }

  public override void Clear()
  {
    SharedPGameObject beGameObject = this.beGameObject;
    if (beGameObject == null)
      return;
    ((IReference) beGameObject).Release();
  }
}
