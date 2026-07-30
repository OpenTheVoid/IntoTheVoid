// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ClipEffectNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPSFramework;

#nullable disable
namespace TPS.RunTime;

public abstract class ClipEffectNode
{
  public int EffectID;

  public abstract EffectData TakeEffect(AnimatorMonitor monitor);
}
