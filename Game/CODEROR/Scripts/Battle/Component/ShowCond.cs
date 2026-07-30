// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ShowCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class ShowCond : IDynamicReference, IDynamicCopy<ShowCond>, IReference
{
  public bool Reverse;
  protected BeUnit m_BeUnit;

  public abstract void SafeSetReferenceID(int uid);

  public abstract ShowCond Copy();

  public abstract void Clear();

  public virtual void Init(BeUnit beUnit) => this.m_BeUnit = beUnit;

  public bool Invoke() => !this.Reverse ? this._invoke() : !this._invoke();

  protected abstract bool _invoke();
}
