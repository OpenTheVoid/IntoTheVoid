// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_MultClipCombat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class AnimGraph_MultClipCombat : AnimGraphState
{
  public ClipNode[] clipArray;

  public override string[] GetAnimClipPaths()
  {
    return ((IEnumerable<ClipNode>) this.clipArray).Select<ClipNode, string>((Func<ClipNode, string>) (x => x.clipName)).ToArray<string>();
  }

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new Instance(creatorInstance, monitor, playableGraph, this);
  }
}
