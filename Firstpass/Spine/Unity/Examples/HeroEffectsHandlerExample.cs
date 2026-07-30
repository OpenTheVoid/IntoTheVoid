// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.HeroEffectsHandlerExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Spine.Unity.Examples;

public class HeroEffectsHandlerExample : MonoBehaviour
{
  public BasicPlatformerController eventSource;
  public UnityEvent OnJump;
  public UnityEvent OnLand;
  public UnityEvent OnHardLand;

  public void Awake()
  {
    if ((Object) this.eventSource == (Object) null)
      return;
    this.eventSource.OnLand += new UnityAction(this.OnLand.Invoke);
    this.eventSource.OnJump += new UnityAction(this.OnJump.Invoke);
    this.eventSource.OnHardLand += new UnityAction(this.OnHardLand.Invoke);
  }
}
