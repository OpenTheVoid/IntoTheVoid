// Decompiled with JetBrains decompiler
// Type: CommonCurveRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCurveRandom : CommonComponentBase
{
  public AnimationCurve mControlCurve;
  public SharedPInt Count;
  public IGetRandom GetRandomFunc;

  public override void EditorInit()
  {
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.Count = SharedPInt.Acquire();
    this.GetRandomFunc = (IGetRandom) new RandomFloat();
    this.GetRandomFunc.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.Count?.SafeSetReferenceID(uid);
    this.GetRandomFunc?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCurveRandom commonCurveRandom = ReferencePool.Acquire<CommonCurveRandom>();
    commonCurveRandom.mControlCurve = this.mControlCurve;
    commonCurveRandom.Count = this.Count?.Copy();
    commonCurveRandom.GetRandomFunc = this.GetRandomFunc?.Copy();
    return (IComponent) commonCurveRandom;
  }

  public override void Clear()
  {
    SharedPInt count = this.Count;
    if (count != null)
      ((IReference) count).Release();
    IGetRandom getRandomFunc = this.GetRandomFunc;
    if (getRandomFunc == null)
      return;
    ((IReference) getRandomFunc).Release();
  }

  public override bool OnEnter()
  {
    this.GetRandomFunc?.Random(this.mControlCurve, this.Count.Value);
    return true;
  }

  public override bool OnExit() => true;
}
