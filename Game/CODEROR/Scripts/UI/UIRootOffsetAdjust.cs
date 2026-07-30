// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.UI.UIRootOffsetAdjust
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.UI;

public class UIRootOffsetAdjust : MonoBehaviour
{
  public int offset;
  public RectTransform recttrans;

  public async void Foo()
  {
    await UniTask.WaitUntil((Func<bool>) (() => (UnityEngine.Object) Singleton<GameSettingManager>.instance.settingAsset != (UnityEngine.Object) null));
    this.offset = Singleton<GameSettingManager>.instance.GetGamePlaySettingUIRootOffset();
    this.TryAdjust();
  }

  public void TryAdjust()
  {
    if ((Application.isMobilePlatform ? 1 : (Application.isEditor ? 1 : 0)) == 0 || (UnityEngine.Object) this.recttrans == (UnityEngine.Object) null)
      return;
    Vector2 offsetMax = this.recttrans.offsetMax;
    Vector2 offsetMin = this.recttrans.offsetMin;
    Vector2 anchorMax = this.recttrans.anchorMax;
    Vector2 anchorMin = this.recttrans.anchorMin;
    int num1 = 0;
    int num2 = 200;
    int num3 = (double) anchorMax.x != 1.0 || (double) anchorMax.y != 1.0 || (double) anchorMin.x != 0.0 ? 0 : ((double) anchorMin.y == 0.0 ? 1 : 0);
    bool flag1 = (double) offsetMax.x == 0.0 && (double) offsetMin.x == 0.0 && (double) offsetMax.y == 0.0 && (double) offsetMin.y == 0.0;
    bool flag2 = (double) offsetMax.x == -(double) offsetMin.x && (double) offsetMax.x <= (double) -num1 && (double) offsetMax.x >= (double) -num2 && (double) offsetMin.x >= (double) num1 && (double) offsetMin.x <= (double) num2 && (double) offsetMax.y == 0.0 && (double) offsetMin.y == 0.0;
    if ((num3 == 0 ? 0 : (flag1 | flag2 ? 1 : 0)) == 0)
    {
      Debug.LogError((object) "界面anchor和offset设置不适用于做边界偏移，请检查");
    }
    else
    {
      this.recttrans.offsetMax = new Vector2((float) -this.offset, 0.0f);
      this.recttrans.offsetMin = new Vector2((float) this.offset, 0.0f);
    }
  }

  public void OnSettingChange(object[] paras)
  {
    if ((SettingGmaPlayType) paras[0] != SettingGmaPlayType.UIRootOffset)
      return;
    this.offset = (int) paras[1];
    this.TryAdjust();
  }

  public void Awake()
  {
    this.recttrans = this.GetComponent<RectTransform>();
    GlobalEvent.AddEvent((Enum) GameSettingTag.GamePlay, new EventHandle(this.OnSettingChange));
    this.Foo();
  }
}
