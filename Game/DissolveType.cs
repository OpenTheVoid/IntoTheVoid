// Decompiled with JetBrains decompiler
// Type: DissolveType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class DissolveType : MaterialValueTypeBase
{
  public List<int> dissolveIndex;
  public bool dissolveInv;
  public float delayTime;
  private DissolveScript dissolveBase;

  public override void Play(BeObject beObject, string propertyName)
  {
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    this.dissolveBase = beObject.dissolveScript;
    if (!(bool) (UnityEngine.Object) this.dissolveBase)
    {
      LogManager.LogError($"@泽昌 {beObject.name}没有挂载溶解脚本，无法溶解");
    }
    else
    {
      DissolveInteractionType state = this.dissolveInv ? DissolveInteractionType.Inverse : DissolveInteractionType.Noise;
      float timeScale = beObject.beUnit.TimeScale;
      if ((double) timeScale <= 0.0)
        timeScale = 1f;
      if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.dissolveIndex))
        this.dissolveBase.StartDissolve(state, timeScale: timeScale);
      else if ((double) this.delayTime > 0.0)
        Timing.CallDelayed(this.delayTime / 1000f, (Action) (() => this.StartDissolve(state, timeScale)));
      else
        this.StartDissolve(state, timeScale);
    }
  }

  private void StartDissolve(DissolveInteractionType state, float timeScale)
  {
    foreach (int index in this.dissolveIndex)
      this.dissolveBase.StartDissolve(state, index: index, timeScale: timeScale);
  }
}
