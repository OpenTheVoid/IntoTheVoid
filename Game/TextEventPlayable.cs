// Decompiled with JetBrains decompiler
// Type: TextEventPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class TextEventPlayable : PlayableAsset
{
  [SerializeField]
  private TextMeshProUGUI text;
  [Multiline(3)]
  public string content;

  public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
  {
    ScriptPlayable<TextEventBehaviour> playable = ScriptPlayable<TextEventBehaviour>.Create(graph);
    TextEventBehaviour behaviour = playable.GetBehaviour();
    Transform transform = owner.transform.parent.Find("UI/Canvas/Panel");
    if ((bool) (Object) transform)
      behaviour.Text = transform.GetComponentInChildren<TextMeshProUGUI>();
    behaviour.Content = this.content;
    return (Playable) playable;
  }
}
