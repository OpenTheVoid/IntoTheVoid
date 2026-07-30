// Decompiled with JetBrains decompiler
// Type: CurrencyUITool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Text))]
public class CurrencyUITool : MonoBehaviour
{
  [SerializeField]
  private TPSData.Currency currencType;
  [SerializeField]
  private ushort changeCount;
  [SerializeField]
  private float spaceTime;
  private Text coinText;
  private CoroutineHandle handle;

  private void Start()
  {
    this.coinText = this.GetComponent<Text>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int>("CurrencyChange", new Action<int, int, int>(this.CurrencyChange));
  }

  private void CurrencyChange(int currency, int lastNum, int NowNum)
  {
    if ((TPSData.Currency) currency != this.currencType)
      return;
    if (this.handle.IsValid)
      Timing.KillCoroutines(this.handle);
    Timing.RunCoroutine(this.ShowCoinAni(lastNum, NowNum));
  }

  private IEnumerator<float> ShowCoinAni(int lastNum, int NowNum)
  {
    float lastCoin = (float) lastNum;
    if (!string.IsNullOrEmpty(this.coinText.text))
    {
      try
      {
        lastCoin = (float) Convert.ToInt32(this.coinText.text);
      }
      catch (Exception ex)
      {
        LogManager.LogError(ex.Message);
      }
    }
    float onceAddCount = (float) (1.0 / (double) this.changeCount * ((double) NowNum - (double) lastCoin));
    int i = 0;
    yield return 0.0f;
    while (i < (int) this.changeCount)
    {
      ++i;
      lastCoin += onceAddCount;
      this.coinText.text = ((int) lastCoin).ToString();
      double num = (double) Timing.WaitForSeconds(this.spaceTime);
    }
    this.coinText.text = NowNum.ToString();
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int>("CurrencyChange", new Action<int, int, int>(this.CurrencyChange));
  }
}
