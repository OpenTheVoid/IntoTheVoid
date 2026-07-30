// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.LogicOrShowCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class LogicOrShowCond : ShowCond
{
  public ShowCond[] Cond;

  public override void SafeSetReferenceID(int uid)
  {
    ShowCond[] cond = this.Cond;
    if (cond == null)
      return;
    cond.SafeSetReferenceID(uid);
  }

  public override ShowCond Copy()
  {
    LogicOrShowCond logicOrShowCond = ReferencePool.Acquire<LogicOrShowCond>();
    logicOrShowCond.Reverse = this.Reverse;
    ShowCond[] cond = this.Cond;
    logicOrShowCond.Cond = cond != null ? cond.Copy() : (ShowCond[]) null;
    return (ShowCond) logicOrShowCond;
  }

  protected override bool _invoke() => this.Cond == null || this.Cond._invokeOR();

  public override void Clear()
  {
    ShowCond[] cond = this.Cond;
    if (cond == null)
      return;
    cond.Release();
  }
}
