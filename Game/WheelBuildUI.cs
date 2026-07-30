// Decompiled with JetBrains decompiler
// Type: WheelBuildUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class WheelBuildUI : MonoBehaviour
{
  private Animator _animator;
  private TextMeshProUGUI _buildTipsText;
  private const string hintColor_Enable = "FFFFFF";
  private const string hintColor_DisEnable = "d34141";
  private const string hintText_Enable = "当前位置可建造";
  private const string hintText_Dis = "当前位置不可建造";

  private void Awake()
  {
    this.transform.Find("root/BuildButton").GetComponent<Button>().onClick.AddListener(new UnityAction(this.ClickBuildEvent));
    this.transform.Find("root/CancelButton").GetComponent<Button>().onClick.AddListener(new UnityAction(this.ClickCancelEvent));
    this.transform.Find("root/RotateButton").GetComponent<Button>().onClick.AddListener(new UnityAction(this.ClickRotateEvent));
    this._buildTipsText = this.transform.Find("root/BuildTips/BG/TipsText").GetComponent<TextMeshProUGUI>();
    this._animator = this.transform.Find("root").GetComponent<Animator>();
    GameObject gameObject1 = this.transform.Find("root/BuildButton/KeyboardMap").gameObject;
    GameObject gameObject2 = this.transform.Find("root/CancelButton/KeyboardMap").gameObject;
    bool isPcPlatform = Singleton<WheelManager2>.instance.GetIsPCPlatform();
    gameObject1.CustomActive(isPcPlatform);
    int num = isPcPlatform ? 1 : 0;
    gameObject2.CustomActive(num != 0);
  }

  private void OnEnable()
  {
    this.RefreshUI();
    this.Register();
  }

  private void OnDisable() => this.UnRegister();

  private void Register()
  {
    GlobalEvent.AddEvent("TowerBuildArea", new EventHandle(this.RefreshTips));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BuildStateType>("TowerBuildStateChange", new Action<BuildStateType>(this.RefreshTips2));
  }

  private void RefreshTips(object[] args) => this.SetTips();

  private void RefreshTips2(BuildStateType stateType) => this.SetTips();

  private void UnRegister()
  {
    GlobalEvent.RemoveEvent("TowerBuildArea", new EventHandle(this.RefreshTips));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BuildStateType>("TowerBuildStateChange", new Action<BuildStateType>(this.RefreshTips2));
  }

  private void ClickBuildEvent() => Singleton<WheelManager2>.instance.gridSelector.TpsPlaceObject();

  private void ClickCancelEvent()
  {
    Singleton<WheelManager2>.instance.gridSelector.ReturnAlreadyPlacedObjectOrDeselect();
  }

  private void ClickRotateEvent() => Singleton<WheelManager2>.instance.gridSelector.RotatePreview();

  private void RefreshUI()
  {
    this._animator.SetTrigger(Singleton<WheelManager2>.instance.GetIsPCPlatform() ? "IsPC" : "IsMobile");
    this.SetTips();
  }

  private void SetTips()
  {
    switch (Singleton<WheelManager2>.instance.buildStateType)
    {
      case BuildStateType.CanBuild:
        this._buildTipsText.text = "当前位置可建造";
        this._buildTipsText.color = LuaCSharpBridgeUtil.TryParseHtmlString("FFFFFF");
        break;
      case BuildStateType.disBuild:
        this._buildTipsText.text = "当前位置不可建造";
        this._buildTipsText.color = LuaCSharpBridgeUtil.TryParseHtmlString("d34141");
        break;
    }
  }
}
