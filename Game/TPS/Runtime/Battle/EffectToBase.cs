// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectToBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class EffectToBase : IDynamicReference, IDynamicCopy<EffectToBase>, IReference
{
  public abstract void SafeSetReferenceID(int uid);

  public abstract EffectToBase Copy();

  public abstract void Clear();

  public abstract void Init(Transform child);

  public abstract void UnInit();

  public abstract void Invoke(float value);
}
