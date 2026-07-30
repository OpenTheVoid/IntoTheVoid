// Decompiled with JetBrains decompiler
// Type: Exploder.Postprocess
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

internal abstract class Postprocess(Core Core) : ExploderTask(Core)
{
  public override void Init()
  {
    base.Init();
    this.core.poolIdx = 0;
    if (!(bool) (Object) this.core.audioSource)
      return;
    this.core.audioSource.Play();
  }
}
