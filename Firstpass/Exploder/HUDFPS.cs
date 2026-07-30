// Decompiled with JetBrains decompiler
// Type: Exploder.HUDFPS
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Exploder;

public class HUDFPS : MonoBehaviour
{
  public float updateInterval = 0.5f;
  private float accum;
  private int frames;
  private float timeleft;
  private Text text;

  private void Start()
  {
    this.text = this.GetComponent<Text>();
    if (!(bool) (Object) this.text)
    {
      Debug.Log((object) "UtilityFramesPerSecond needs a Text component!");
      this.enabled = false;
    }
    else
      this.timeleft = this.updateInterval;
  }

  private void Update()
  {
    this.timeleft -= Time.deltaTime;
    this.accum += Time.timeScale / Time.deltaTime;
    ++this.frames;
    if ((double) this.timeleft > 0.0)
      return;
    float num = this.accum / (float) this.frames;
    this.text.text = $"{num:F2} FPS";
    if ((double) num < 30.0)
      this.text.material.color = Color.yellow;
    else if ((double) num < 10.0)
      this.text.material.color = Color.red;
    else
      this.text.material.color = Color.black;
    this.timeleft = this.updateInterval;
    this.accum = 0.0f;
    this.frames = 0;
  }
}
