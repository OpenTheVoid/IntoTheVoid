// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraphState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public abstract class AnimGraphState
{
  public abstract string[] GetAnimClipPaths();

  public abstract IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph);
}
