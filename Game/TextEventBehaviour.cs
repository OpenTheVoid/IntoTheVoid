// Decompiled with JetBrains decompiler
// Type: TextEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class TextEventBehaviour : PlayableBehaviour
{
  public TextMeshProUGUI Text;
  public string Content;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if ((Object) this.Text == (Object) null || string.IsNullOrEmpty(this.Content))
      return;
    this.Text.text = this.Content;
  }

  public override void OnBehaviourPause(Playable playable, FrameData info)
  {
    if ((Object) this.Text == (Object) null)
      return;
    this.Text.text = string.Empty;
  }
}
