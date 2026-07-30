// Decompiled with JetBrains decompiler
// Type: PlayerTitleUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class PlayerTitleUGUI
{
  private CharacterUnit m_PlayerUnit;
  private CharacterObject m_beObject;
  private Transform _parent;
  private GameObject _gameObject;
  private Transform _transform;
  private Animator _titleAnimator;
  private Image _imgTitle;
  private Animator _commonAnimator;
  private CanvasGroup _canvasGroup;
  private bool _isMy;
  private bool _isTown;
  private int _type;
  private float _time;
  private static Dictionary<int, PlayerExpressionUGUI.RuntimeAnimatorData> AnimatorControllers = new Dictionary<int, PlayerExpressionUGUI.RuntimeAnimatorData>();
  public static int DefaultTitleID;
  private GameSettingManager.GameSettingFieldObserver observer;
  private bool isShowTitle;
  private bool _isSelfUnit;
  private bool needPlay;
  private bool isFirst;

  public PlayerTitleUGUI(
    Transform parent,
    CharacterUnit mPlayerUnit,
    CharacterObject mbeObject,
    bool isTown)
  {
    PlayerTitleUGUI playerTitleUgui = this;
    this._isMy = !mPlayerUnit.IsNetworkedPlayer();
    this._parent = parent;
    this._isTown = isTown;
    this._commonAnimator = parent.GetComponent<Animator>();
    this._transform = parent.Find("PlayerTitle");
    this._gameObject = this._transform.gameObject;
    this.m_PlayerUnit = mPlayerUnit;
    this.m_beObject = mbeObject;
    this._titleAnimator = this._transform.GetComponent<Animator>();
    this._imgTitle = this._transform.GetComponent<Image>();
    this._canvasGroup = this._transform.GetComponent<CanvasGroup>();
    this.SetActive(false);
    this._isSelfUnit = mPlayerUnit is SelfUnit;
    this.isFirst = true;
    if (this._isSelfUnit)
    {
      this.isShowTitle = false;
      this.needPlay = false;
      this.observer = Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 9, (Action<object>) (value =>
      {
        bool isShowTitle = playerTitleUgui.isShowTitle;
        playerTitleUgui.isShowTitle = !(bool) value;
        if (isTown)
        {
          playerTitleUgui.SetActive(playerTitleUgui.isShowTitle);
          if (isShowTitle || !playerTitleUgui.isShowTitle)
            return;
          playerTitleUgui.needPlay = true;
        }
        else if (playerTitleUgui.isFirst && !isShowTitle && playerTitleUgui.isShowTitle)
        {
          playerTitleUgui.SetActive(playerTitleUgui.isShowTitle);
          playerTitleUgui.needPlay = true;
        }
        else
          playerTitleUgui.SetActive(false);
      }));
    }
    else
    {
      this.isShowTitle = true;
      this.needPlay = this._isTown || !RoomManagerDemo.IsInMultiplayerGameOrWaiting();
    }
    this.RegisterEvent();
  }

  public void OnDestroy()
  {
    this.observer?.Release();
    this.observer = (GameSettingManager.GameSettingFieldObserver) null;
    this.UnregisterEvent();
    this.RemoveAssetRes();
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_PlayerUnit, "PlayerTitleChangeInfo", new Action(this.NeedPlay));
    Opsive.Shared.Events.EventHandler.RegisterEvent("GameStart", new Action(this.NeedPlay));
  }

  private void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_PlayerUnit, "PlayerTitleChangeInfo", new Action(this.NeedPlay));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("GameStart", new Action(this.NeedPlay));
  }

  public void UpdateValid()
  {
    if (this.needPlay)
    {
      if (!this.ShowTitle())
        this.SetActive(false);
      this.isFirst = false;
      this.needPlay = false;
    }
    if (this._isTown || (double) this._time <= 0.0 || this._type == 3)
      return;
    this._time -= Time.deltaTime;
    if ((double) this._time > 0.0)
      return;
    this._type = this._type != 0 ? (this._type != 2 ? 3 : 1) : 2;
    this.PlayerCommonAnim();
  }

  private float GetScale()
  {
    float[] expressionShowSettings = GameConfigUtilities.ExpressionShowSettings;
    float distanceValid = this.GetDistanceValid();
    float num1 = expressionShowSettings[0];
    float num2 = expressionShowSettings[1];
    float num3 = expressionShowSettings[2];
    float scale = 1f;
    if ((double) distanceValid >= (double) num1)
      scale = num3;
    else if ((double) distanceValid > 3.0)
    {
      float num4 = (float) (((double) num1 - (double) distanceValid) / ((double) num1 - (double) num2));
      scale = num3 + num4 * (1f - num3);
    }
    return scale;
  }

  private float GetDistanceValid()
  {
    return (UnityEngine.Object) this.m_PlayerUnit.beObject == (UnityEngine.Object) null || Singleton<CharacterManager>.instance.Character == null || Singleton<CharacterManager>.instance.Character.Invalid() ? 0.0f : Mathf.Abs(Vector3.Distance(this.m_PlayerUnit.beObject.transform.position, Singleton<CharacterManager>.instance.Character.beObject.gameObject.transform.position));
  }

  public void SetShowAlpha(float alpha, float scale = 1f)
  {
    if ((double) alpha != 0.0)
    {
      this.SetScale(scale);
      this._gameObject.CustomActive(true);
    }
    else
      this._gameObject.CustomActive(false);
  }

  public void SetScale(float scale = 1f) => this._transform.localScale = Vector3.one * scale;

  private bool ShowTitle()
  {
    if (!this.isShowTitle || (UnityEngine.Object) this.m_beObject == (UnityEngine.Object) null || !this.m_beObject.Visible)
      return false;
    int key;
    if (this._isMy)
    {
      key = GameEntry.Lua.GetPlayerTitleIconID();
    }
    else
    {
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this.m_PlayerUnit);
      if (itemDataByCharacter == null)
        return false;
      key = itemDataByCharacter.TitleID;
    }
    if (key == 0)
    {
      if (PlayerTitleUGUI.DefaultTitleID == 0)
      {
        List<HeadSht> list = Singleton<ExcelDataLoader>.instance.GetList<HeadSht>();
        int index = 0;
        for (int count = list.Count; index < count; ++index)
        {
          if (list[index].Default == 1)
          {
            PlayerTitleUGUI.DefaultTitleID = list[index].ID;
            break;
          }
        }
      }
      key = PlayerTitleUGUI.DefaultTitleID;
    }
    HeadSht headSht = Singleton<ExcelDataLoader>.instance.Get<HeadSht>(key);
    int animResID = headSht.AnimatorResource;
    if (animResID != 0)
    {
      PlayerExpressionUGUI.RuntimeAnimatorData runtimeAnimatorData1;
      if (PlayerTitleUGUI.AnimatorControllers.TryGetValue(animResID, out runtimeAnimatorData1))
      {
        PlayerTitleUGUI.AnimatorControllers[animResID] = runtimeAnimatorData1;
        this._titleAnimator.runtimeAnimatorController = runtimeAnimatorData1.Controller;
      }
      else
      {
        string resPath;
        if (!this.TryGetAssetResPath(animResID, out resPath))
        {
          LogManager.LogError($"获取动态表情资源路径失败，ResID={animResID}，Path={resPath}@wyy");
          return false;
        }
        ResourceManager.LoadAsset<RuntimeAnimatorController>(resPath, (CallBack<RuntimeAnimatorController>) (asset =>
        {
          PlayerExpressionUGUI.RuntimeAnimatorData runtimeAnimatorData2 = new PlayerExpressionUGUI.RuntimeAnimatorData()
          {
            Controller = asset
          };
          PlayerTitleUGUI.AnimatorControllers.TryAdd(animResID, runtimeAnimatorData2);
          this._titleAnimator.runtimeAnimatorController = asset;
        }), (CallBack) (() => LogManager.LogError($"动态表情资源加载AnimatorController失败，ResID={animResID}，Path={resPath}@wyy")));
      }
      this._titleAnimator.enabled = true;
    }
    else
    {
      this._imgTitle.SetSprite(Singleton<ExcelDataLoader>.instance.Get<ItemSht>(headSht.CharIcon).Icon);
      this._titleAnimator.enabled = false;
    }
    this._gameObject.CustomActive(true);
    if (headSht.Default == 1)
      this._commonAnimator.Play("PlayerTitleOpen");
    else
      this._commonAnimator.Play("PlayerTitleOpen");
    this._type = !this._isTown ? (headSht.Default == 1 ? 3 : 0) : (headSht.Default == 1 ? 3 : 2);
    this.PlayerCommonAnim();
    return true;
  }

  private bool TryGetAssetResPath(int resID, out string assetResPath)
  {
    assetResPath = string.Empty;
    if (resID <= 0)
      return false;
    assetResPath = AssetPathUtility.GetAnimatorControllerFullPath(resID);
    return !string.IsNullOrEmpty(assetResPath);
  }

  private void PlayerCommonAnim()
  {
    switch (this._type)
    {
      case 0:
        this._commonAnimator.Play("PlayerTitleOpen");
        this._time = 0.5f;
        break;
      case 1:
        this._commonAnimator.Play("PlayerTitleClose");
        this._time = 0.5f;
        break;
      case 2:
        this._commonAnimator.Play("PlayerTitleIdle");
        this._time = 3f;
        break;
      case 3:
        this._commonAnimator.Play("PlayerTitleIdle2");
        this.SetActive(false);
        break;
    }
  }

  private void RemoveAssetRes()
  {
    if ((bool) (UnityEngine.Object) this._titleAnimator)
      this._titleAnimator.enabled = false;
    Image imgTitle = this._imgTitle;
    if (imgTitle != null)
      imgTitle.ReleaseImgSprite();
    if (!this._isMy)
      return;
    for (int index = PlayerTitleUGUI.AnimatorControllers.Count - 1; index >= 0; --index)
    {
      RuntimeAnimatorController controller = PlayerTitleUGUI.AnimatorControllers.ElementAt<KeyValuePair<int, PlayerExpressionUGUI.RuntimeAnimatorData>>(index).Value.Controller;
      if ((bool) (UnityEngine.Object) controller)
        ResourceManager.UnloadAsset((object) controller);
    }
    PlayerTitleUGUI.AnimatorControllers.Clear();
  }

  private void NeedPlay() => this.needPlay = true;

  private void SetActive(bool active)
  {
    this._gameObject.CustomActive(active);
    if (!(bool) (UnityEngine.Object) this._titleAnimator)
      return;
    this._titleAnimator.gameObject.CustomActive(active);
  }
}
