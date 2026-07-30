// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.ActionTagBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public abstract class ActionTagBase : IActionTag, IReference
{
  protected StepActionSht _stepActionSht;
  protected Action _TagEventFinish;

  public virtual void Init(StepActionSht sht, Action TagEventFinish)
  {
    this._stepActionSht = sht;
    this._TagEventFinish = TagEventFinish;
    this.InitCondition();
    this.Register();
  }

  public void Clear() => this.UnRegister();

  protected abstract void InitCondition();

  protected abstract void Register();

  protected abstract void UnRegister();
}
