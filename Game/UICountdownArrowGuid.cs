// Decompiled with JetBrains decompiler
// Type: UICountdownArrowGuid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TMPro;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class UICountdownArrowGuid : IUIArrowGuidExt
{
  private EntityUnit entity;
  private TextMeshProUGUI tmp;

  public UICountdownArrowGuid(EntityUnit entity) => this.entity = entity;

  public void Init(Transform parent)
  {
    this.tmp = parent.Find("Target/Target/Countdown").GetComponent<TextMeshProUGUI>();
    GameObject gameObject = parent.Find("CountdownBg").gameObject;
    this.tmp.gameObject.SetActive(true);
    gameObject.SetActive(true);
  }

  private void CDToString(float ms)
  {
    if ((double) ms > 0.0)
    {
      int num = (int) ((double) ms / 1000.0);
      this.tmp.text = GameFramework.Utility.Text.Format<int, int>("{0:D2}:{1:D2}", num / 60, num % 60);
    }
    else
      this.tmp.text = "00:00";
  }

  public void Tick() => this.CDToString(this.entity.CurDurationTimer);

  public void OnDestroy()
  {
  }
}
