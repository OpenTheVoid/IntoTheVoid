// Decompiled with JetBrains decompiler
// Type: Exploder.FragmentDeactivation
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Exploder;

[Serializable]
public class FragmentDeactivation
{
  public DeactivateOptions DeactivateOptions;
  public float DeactivateTimeout = 10f;
  public FadeoutOptions FadeoutOptions;

  public FragmentDeactivation Clone()
  {
    return new FragmentDeactivation()
    {
      DeactivateOptions = this.DeactivateOptions,
      DeactivateTimeout = this.DeactivateTimeout,
      FadeoutOptions = this.FadeoutOptions
    };
  }
}
