// Decompiled with JetBrains decompiler
// Type: HotUpdate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class HotUpdate : MonoBehaviour
{
  private Text progressText;
  private Image progressImg;

  private void Start()
  {
    Singleton<ScreenAdapterTools>.GetInstance();
    this.progressText = this.transform.Find("root/ProgressNum").GetComponent<Text>();
    this.progressImg = this.transform.Find("root/SliderImg").GetComponent<Image>();
    this.StartHotUpdate();
  }

  private void StartHotUpdate()
  {
  }
}
