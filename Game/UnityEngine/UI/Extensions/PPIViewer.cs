// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.PPIViewer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Text))]
[AddComponentMenu("UI/Extensions/PPIViewer")]
public class PPIViewer : MonoBehaviour
{
  private Text label;

  private void Awake() => this.label = this.GetComponent<Text>();

  private void Start()
  {
    if (!((Object) this.label != (Object) null))
      return;
    this.label.text = "PPI: " + Screen.dpi.ToString();
  }
}
