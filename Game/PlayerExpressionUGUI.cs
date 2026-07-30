// Decompiled with JetBrains decompiler
// Type: PlayerExpressionUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.Utility;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class PlayerExpressionUGUI
{
  private CharacterUnit m_PlayerUnit;
  private CharacterObject m_beObject;
  private Transform _parent;
  private Animator _animator;
  private CanvasGroup _canvasGroup;
  private RectTransform _rect;
  private Image _imgExpression;
  private RectTransform _imgRectTransform;
  private CanvasGroup _imgCanvasGroup;
  private Animator _animExpression;
  private RectTransform _animRectTransform;
  private Action _action;
  private float _time;
  private bool _isTriggerClose;
  private bool _isImageType;
  private int _resID;
  private int _frame = 30;
  private bool _isMy;
  private static Dictionary<int, PlayerExpressionUGUI.RuntimeAnimatorData> AnimatorControllers = new Dictionary<int, PlayerExpressionUGUI.RuntimeAnimatorData>();

  public PlayerExpressionUGUI(
    Transform parent,
    CharacterUnit mPlayerUnit,
    CharacterObject mbeObject,
    Action action = null)
  {
    this._isMy = !mPlayerUnit.IsNetworkedPlayer();
    this._parent = parent;
    Transform transform = parent.Find("PlayerExpression");
    this.m_PlayerUnit = mPlayerUnit;
    this.m_beObject = mbeObject;
    this._animator = transform.GetComponent<Animator>();
    this._canvasGroup = transform.GetComponent<CanvasGroup>();
    this._rect = transform.GetComponent<RectTransform>();
    this._imgExpression = transform.Find("ImgExpression").GetComponent<Image>();
    this._imgRectTransform = this._imgExpression.GetComponent<RectTransform>();
    this._imgCanvasGroup = this._imgExpression.GetComponent<CanvasGroup>();
    this._animExpression = transform.Find("AnimExpression").GetComponent<Animator>();
    this._animRectTransform = this._animExpression.GetComponent<RectTransform>();
    this._action = action;
    this._imgCanvasGroup.alpha = 0.0f;
    this._animExpression.gameObject.CustomActive(false);
    Opsive.Shared.Events.EventHandler.RegisterEvent<WheelExpressionSht>((object) this.m_PlayerUnit, "PlayerExpressionChangeInfo", new Action<WheelExpressionSht>(this.ShowPlayerExpression));
  }

  public void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<WheelExpressionSht>((object) this.m_PlayerUnit, "PlayerExpressionChangeInfo", new Action<WheelExpressionSht>(this.ShowPlayerExpression));
    Image imgExpression = this._imgExpression;
    if (imgExpression != null)
      imgExpression.ReleaseImgSprite();
    this._time = 0.0f;
    this._action = (Action) null;
    if (!this._isMy)
      return;
    for (int index = PlayerExpressionUGUI.AnimatorControllers.Count - 1; index >= 0; --index)
    {
      RuntimeAnimatorController controller = PlayerExpressionUGUI.AnimatorControllers.ElementAt<KeyValuePair<int, PlayerExpressionUGUI.RuntimeAnimatorData>>(index).Value.Controller;
      if ((bool) (UnityEngine.Object) controller)
        ResourceManager.UnloadAsset((object) controller);
    }
    PlayerExpressionUGUI.AnimatorControllers.Clear();
  }

  public void UpdateValid()
  {
    if ((double) this._time > 0.0)
    {
      this._time -= Time.deltaTime;
      if ((double) this._time <= 0.0)
      {
        this.RemoveAssetRes();
        this.SetShowAlpha(0.0f);
      }
      else if (this._isImageType && (double) this._time <= 0.40000000596046448 && !this._isTriggerClose)
      {
        this._isTriggerClose = true;
        this._animator.SetBool("Close", true);
      }
      else if ((bool) (UnityEngine.Object) this.m_beObject && this.m_beObject.Visible)
        this.SetScale(this.GetScale());
    }
    if (!this._isMy)
      return;
    if (this._frame <= 0)
    {
      this._frame = 30;
      if (PlayerExpressionUGUI.AnimatorControllers.Count > 0)
      {
        long serverTime = DateUtility.GetServerTime();
        for (int index = PlayerExpressionUGUI.AnimatorControllers.Count - 1; index >= 0; --index)
        {
          KeyValuePair<int, PlayerExpressionUGUI.RuntimeAnimatorData> keyValuePair = PlayerExpressionUGUI.AnimatorControllers.ElementAt<KeyValuePair<int, PlayerExpressionUGUI.RuntimeAnimatorData>>(index);
          if (keyValuePair.Value.Count <= 0 && keyValuePair.Value.Time <= serverTime)
          {
            RuntimeAnimatorController controller = keyValuePair.Value.Controller;
            if ((bool) (UnityEngine.Object) controller)
              ResourceManager.UnloadAsset((object) controller);
            PlayerExpressionUGUI.AnimatorControllers.Remove(keyValuePair.Key);
          }
        }
      }
    }
    --this._frame;
  }

  private void ShowPlayerExpression(WheelExpressionSht wheelExpressionSht)
  {
    if (this.m_PlayerUnit == null || wheelExpressionSht == null || (UnityEngine.Object) this.m_beObject == (UnityEngine.Object) null)
      return;
    this.ShowExpression(wheelExpressionSht, this.m_beObject.gameObject);
    Action action = this._action;
    if (action == null)
      return;
    action();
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
    this._canvasGroup.alpha = alpha;
    if (this._isImageType)
      this._imgCanvasGroup.alpha = alpha;
    if ((double) alpha == 0.0)
      return;
    this.SetScale(scale);
  }

  public void SetScale(float scale = 1f)
  {
    if (this._isImageType)
      this._imgRectTransform.localScale = Vector3.one * scale;
    else
      this._animRectTransform.localScale = Vector3.one * scale;
  }

  public void ShowExpression(WheelExpressionSht wheelExpressionSht, GameObject target)
  {
    if (wheelExpressionSht == null)
      return;
    this.SetShowAlpha(0.0f);
    if ((double) this._time > 0.0)
      this.RemoveAssetRes();
    Singleton<AudioManager>.GetInstance().PlayVoice(wheelExpressionSht.AudioID, target);
    if (wheelExpressionSht.IsAni == 0)
    {
      this._imgExpression.SetSprite(wheelExpressionSht.LinkID);
      this._time = 3.4f;
      this._isImageType = true;
      this._isTriggerClose = false;
      this._animator.SetBool("Close", false);
      this._animator.enabled = true;
    }
    else
    {
      this._isImageType = false;
      this._rect.localScale = Vector3.one;
      PlayerExpressionUGUI.RuntimeAnimatorData runtimeAnimatorData1;
      if (PlayerExpressionUGUI.AnimatorControllers.TryGetValue(wheelExpressionSht.LinkID, out runtimeAnimatorData1))
      {
        ++runtimeAnimatorData1.Count;
        PlayerExpressionUGUI.AnimatorControllers[wheelExpressionSht.LinkID] = runtimeAnimatorData1;
        this._animExpression.runtimeAnimatorController = runtimeAnimatorData1.Controller;
        this._animExpression.gameObject.CustomActive(true);
        this._time = runtimeAnimatorData1.Controller.animationClips[0].length;
      }
      else
      {
        string resPath;
        if (!this.TryGetAssetResPath(wheelExpressionSht.LinkID, out resPath))
        {
          LogManager.LogError($"获取动态表情资源路径失败，ResID={wheelExpressionSht.LinkID}，Path={resPath}@王玮楠");
          return;
        }
        ResourceManager.LoadAsset<RuntimeAnimatorController>(resPath, (CallBack<RuntimeAnimatorController>) (asset =>
        {
          PlayerExpressionUGUI.RuntimeAnimatorData runtimeAnimatorData2 = new PlayerExpressionUGUI.RuntimeAnimatorData()
          {
            Controller = asset,
            Count = 1,
            Time = 0
          };
          PlayerExpressionUGUI.AnimatorControllers.TryAdd(wheelExpressionSht.LinkID, runtimeAnimatorData2);
          this._animExpression.runtimeAnimatorController = asset;
          this._animExpression.gameObject.CustomActive(true);
          this._time = asset.animationClips[0].length;
        }), (CallBack) (() => LogManager.LogError($"动态表情资源加载AnimatorController失败，ResID={wheelExpressionSht.LinkID}，Path={resPath}@王玮楠")));
      }
    }
    this._resID = wheelExpressionSht.LinkID;
    this.SetShowAlpha(1f, this.GetScale());
  }

  private bool TryGetAssetResPath(int resID, out string assetResPath)
  {
    assetResPath = string.Empty;
    if (resID <= 0)
      return false;
    assetResPath = AssetPathUtility.GetAnimatorControllerFullPath(resID);
    return !string.IsNullOrEmpty(assetResPath);
  }

  private void RemoveAssetRes()
  {
    this._animator.enabled = false;
    this._animExpression.gameObject.CustomActive(false);
    this._time = 0.0f;
    PlayerExpressionUGUI.RuntimeAnimatorData runtimeAnimatorData;
    if (this._isImageType || !PlayerExpressionUGUI.AnimatorControllers.TryGetValue(this._resID, out runtimeAnimatorData) || runtimeAnimatorData.Count == 0)
      return;
    --runtimeAnimatorData.Count;
    if (runtimeAnimatorData.Count <= 0)
      runtimeAnimatorData.Time = DateUtility.GetServerTime() + 30L;
    PlayerExpressionUGUI.AnimatorControllers[this._resID] = runtimeAnimatorData;
  }

  public struct RuntimeAnimatorData
  {
    public RuntimeAnimatorController Controller;
    public int Count;
    public long Time;
  }
}
