// Decompiled with JetBrains decompiler
// Type: IEffectAnim
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public interface IEffectAnim
{
  int uid { get; set; }

  void Play(EffectObject obj, bool completeRevert, Action callBack);

  void Stop();
}
