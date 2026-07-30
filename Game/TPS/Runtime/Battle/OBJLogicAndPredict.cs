// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OBJLogicAndPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class OBJLogicAndPredict : IGameObjectPredict
{
  public IGameObjectPredict[] m_Filter;

  public override void SafeSetReferenceID(int uid)
  {
    IGameObjectPredict[] filter = this.m_Filter;
    if (filter == null)
      return;
    filter.SafeSetReferenceID(uid);
  }

  protected override bool _invoke(GameObject obj)
  {
    return this.m_Filter == null || this.m_Filter._invoke(obj);
  }

  public override void Clear()
  {
    IGameObjectPredict[] filter = this.m_Filter;
    if (filter == null)
      return;
    filter.Release();
  }

  public override IGameObjectPredict Copy()
  {
    OBJLogicAndPredict objLogicAndPredict = ReferencePool.Acquire<OBJLogicAndPredict>();
    objLogicAndPredict.m_Reverse = this.m_Reverse;
    IGameObjectPredict[] filter = this.m_Filter;
    objLogicAndPredict.m_Filter = filter != null ? filter.Copy() : (IGameObjectPredict[]) null;
    return (IGameObjectPredict) objLogicAndPredict;
  }
}
