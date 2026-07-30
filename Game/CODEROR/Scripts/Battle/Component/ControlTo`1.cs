// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlTo`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class ControlTo<T> : IDynamicReference, IDynamicCopy<ControlTo<T>>, IReference
{
  public abstract void SafeSetReferenceID(int uid);

  public abstract ControlTo<T> Copy();

  public abstract void Clear();

  public abstract void Init(Transform child);

  public abstract void UnInit();

  public abstract void Invoke(T value);
}
