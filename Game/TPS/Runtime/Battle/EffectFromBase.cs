// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectFromBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class EffectFromBase : IDynamicReference, IDynamicCopy<EffectFromBase>, IReference
{
  protected float oldValue;

  public abstract void SafeSetReferenceID(int uid);

  public abstract EffectFromBase Copy();

  public abstract void Clear();

  public virtual void Init(CharacterUnit characterUnit) => this.oldValue = -1f;

  public abstract void UnInit();

  public abstract bool Invoke(out float value);
}
