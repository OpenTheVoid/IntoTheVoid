// Decompiled with JetBrains decompiler
// Type: MEC.MECExtensionMethods1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace MEC;

public static class MECExtensionMethods1
{
  public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine)
  {
    return Timing.RunCoroutine(coroutine);
  }

  public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, string tag)
  {
    return Timing.RunCoroutine(coroutine, tag);
  }

  public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment)
  {
    return Timing.RunCoroutine(coroutine, segment);
  }

  public static CoroutineHandle RunCoroutine(
    this IEnumerator<float> coroutine,
    Segment segment,
    string tag)
  {
    return Timing.RunCoroutine(coroutine, segment, tag);
  }
}
