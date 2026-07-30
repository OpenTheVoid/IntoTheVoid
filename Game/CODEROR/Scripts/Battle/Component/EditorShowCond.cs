// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorShowCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class EditorShowCond
{
  public bool Reverse;
  protected BeUnit m_BeUnit;

  public virtual void Init(BeUnit beUnit) => this.m_BeUnit = beUnit;

  public virtual void UnInit() => this.m_BeUnit = (BeUnit) null;

  public bool Invoke() => !this.Reverse ? this._invoke() : !this._invoke();

  protected abstract bool _invoke();
}
