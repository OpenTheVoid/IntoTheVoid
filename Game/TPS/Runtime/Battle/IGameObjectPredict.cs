// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.IGameObjectPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class IGameObjectPredict : 
  IDynamicCopy<IGameObjectPredict>,
  IReference,
  IDynamicReference
{
  public bool m_Reverse;

  public bool Invoke(GameObject unit) => !this.m_Reverse ? this._invoke(unit) : !this._invoke(unit);

  protected abstract bool _invoke(GameObject unit);

  public abstract void SafeSetReferenceID(int uid);

  public abstract IGameObjectPredict Copy();

  public abstract void Clear();
}
