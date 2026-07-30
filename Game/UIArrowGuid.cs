// Decompiled with JetBrains decompiler
// Type: UIArrowGuid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using System;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UIArrowGuid
{
  public Transform transform;
  private CommonEntityData entityData;
  private Transform _childTransform;
  private Transform _target;
  private Image _childImage;
  private CanvasGroup _canvasGroup;
  private Vector3 _prePos = Vector3.zero;
  private Vector3 _offset;
  private Vector3 ForceSetPos;
  private float ForceSetPosLerpSpeed;
  public Action UpdateFunc;
  private List<IUIArrowGuidExt> arrowExt;
  private TextMeshProUGUI _distance;
  private Camera m_Cam;
  private Transform icon_Arrow;
  private bool _show;

  public bool IsObjValid() => !((UnityEngine.Object) this.transform == (UnityEngine.Object) null);

  public void Init(
    Transform parent,
    string path,
    Transform target,
    Vector3 offset,
    List<IUIArrowGuidExt> arrowDisplayExts)
  {
    this.m_Cam = Singleton<CameraManager>.instance.MainCamera;
    this._target = target;
    this._offset = offset;
    this.entityData = EntityExtension.ShowCommonEntity(path, (TPSFramework.CreateBeObjectSuccessCallback) (arrow =>
    {
      this.transform = arrow.transform;
      this.transform.SetParent(parent);
      this.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
      this._childTransform = this.transform.Find("Target");
      if ((UnityEngine.Object) this._childTransform != (UnityEngine.Object) null)
      {
        this.icon_Arrow = this._childTransform.Find("Arrow");
        this._childImage = this._childTransform.Find("Target").GetComponent<Image>();
      }
      this.transform.Find("Target/Target/Countdown")?.gameObject.SetActive(false);
      this.SetGuid(arrowDisplayExts);
      this.StartArrow();
      this.ShowOrHideArrow(true);
    }));
  }

  public void UpdateDistance(string distance)
  {
    if ((UnityEngine.Object) this._distance == (UnityEngine.Object) null)
    {
      Transform transform = this.Arrows.transform.Find("Distance/Text");
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
        this._distance = GameObjectExtensions.GetCachedComponent<TextMeshProUGUI>(transform.gameObject);
      if (!((UnityEngine.Object) this._distance != (UnityEngine.Object) null))
        return;
      this._distance.text = "";
    }
    else
    {
      if ((UnityEngine.Object) this._distance == (UnityEngine.Object) null || !(this._distance.text != distance))
        return;
      this._distance.text = distance;
    }
  }

  public GameObject Arrows => !this.IsObjValid() ? (GameObject) null : this.transform.gameObject;

  private void StartArrow()
  {
    Singleton<UIGuidManager>.instance.nonOverlappingObjects.RegisterObj(this, new Action(this.SetGuid));
  }

  private void SetGuid(List<IUIArrowGuidExt> arrowGuidExits)
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, Vector2, float>((object) this, "PlayerEnterOccupyArea", new Action<bool, Vector2, float>(this.OnPlayerEnterOccupyArea));
    if (arrowGuidExits != null)
    {
      foreach (IUIArrowGuidExt arrowGuidExit in arrowGuidExits)
        arrowGuidExit.Init(this.transform);
    }
    this.arrowExt = arrowGuidExits;
  }

  public HideArrowReason _hideReason { private set; get; }

  private void ShowOrHideArrow(bool show) => this._show = show;

  public void ShowOrHideWithAnim(bool show, HideArrowReason reason = null)
  {
    if (show)
    {
      this._show = true;
      this._hideReason = (HideArrowReason) null;
    }
    else
    {
      this._show = false;
      this._hideReason = reason;
    }
  }

  private Vector3 ellipseCenter
  {
    get => new Vector3((float) Screen.width / 2f, (float) Screen.height / 2f, 0.0f);
  }

  public void SetAlpha(float value)
  {
    if (!((UnityEngine.Object) this._childImage != (UnityEngine.Object) null))
      return;
    this._childImage.color = new Color(this._childImage.color.r, this._childImage.color.g, this._childImage.color.b, value);
  }

  public void SetActive(bool isShow)
  {
    if (!(bool) (UnityEngine.Object) this.Arrows)
      return;
    ((bool) (UnityEngine.Object) this._canvasGroup ? this._canvasGroup : (this._canvasGroup = this.Arrows.SafeAddComponent<CanvasGroup>())).alpha = isShow ? 1f : 0.0f;
  }

  private void SetGuid()
  {
    if ((UnityEngine.Object) this.transform == (UnityEngine.Object) null)
      return;
    if (!this._show)
    {
      this.transform.gameObject.CustomActive(false);
    }
    else
    {
      Action updateFunc = this.UpdateFunc;
      if (updateFunc != null)
        updateFunc();
      if (this.arrowExt != null)
      {
        foreach (IUIArrowGuidExt uiArrowGuidExt in this.arrowExt)
          uiArrowGuidExt.Tick();
      }
      if (!(bool) (UnityEngine.Object) this._target || !(bool) (UnityEngine.Object) this.m_Cam || !(bool) (UnityEngine.Object) this._target.transform)
        return;
      this.ShowOrHideArrow(this._target.gameObject.activeSelf);
      Vector3 zero = Vector3.zero;
      Vector3 vector3_1 = !(this.ForceSetPos != Vector3.zero) ? this.m_Cam.WorldToScreenPoint(this._target.transform.position + this._offset) : this.ForceSetPos;
      if ((double) Vector3.Distance(this._prePos, vector3_1) < 0.20000000298023224)
        return;
      if ((double) this.ForceSetPosLerpSpeed > 0.0)
        vector3_1 = Vector3.Lerp(this._prePos, vector3_1, this.ForceSetPosLerpSpeed * Time.deltaTime);
      if (vector3_1.IsNaN())
        return;
      this._prePos = vector3_1;
      if (this.IsInEllipse(vector3_1))
      {
        this.transform.position = Singleton<UICameraManager>.instance.uiCamera.ScreenToWorldPoint(vector3_1) with
        {
          z = 0.0f
        };
        this.icon_Arrow.gameObject.CustomActive(false);
      }
      else
      {
        this.icon_Arrow.gameObject.CustomActive(true);
        this.transform.gameObject.CustomActive(true);
        if ((double) vector3_1.z < 0.0)
          vector3_1 = new Vector3((float) Screen.width - vector3_1.x, (float) (1.5 * (double) Screen.height - 2.0 * (double) vector3_1.y), vector3_1.z);
        Vector3 vector3_2 = new Vector3((float) Screen.width / 2f, (float) Screen.height / 2f, 0.0f);
        Vector3 vector3_3 = vector3_1 - vector3_2;
        this._childTransform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(vector3_3.y, vector3_3.x) * 57.29578f);
        Vector2 ellipseAb = this.GetEllipseAB();
        float num = (double) vector3_3.x == 0.0 ? 0.0f : vector3_3.y / vector3_3.x;
        float x = ellipseAb.x * ellipseAb.y / Mathf.Sqrt((float) ((double) num * (double) num * (double) ellipseAb.x * (double) ellipseAb.x + (double) ellipseAb.y * (double) ellipseAb.y));
        if ((double) vector3_1.x < (double) Screen.width / 2.0)
          x *= -1f;
        this.transform.position = Singleton<UICameraManager>.instance.uiCamera.ScreenToWorldPoint(vector3_2 + new Vector3(x, num * x, 0.0f)) with
        {
          z = 0.0f
        };
      }
    }
  }

  private bool IsInEllipse(Vector3 position)
  {
    if ((double) position.z < 0.0)
      return false;
    Vector2 ellipseAb = this.GetEllipseAB();
    position -= this.ellipseCenter;
    return (double) position.x * (double) position.x / ((double) ellipseAb.x * (double) ellipseAb.x) + (double) position.y * (double) position.y / ((double) ellipseAb.y * (double) ellipseAb.y) <= 1.0;
  }

  private Vector2 GetEllipseAB()
  {
    float[] restrictedAreaScale = GameConfigUtilities.UIRestrictedAreaScale;
    if (restrictedAreaScale.Length < 2)
    {
      LogManager.LogError("@策划 GameConfigUtilities.UIRestrictedAreaScale 配置错误，请检查");
      return Vector2.one;
    }
    float x = (float) ((double) Screen.width * (double) restrictedAreaScale[0] / 2.0);
    float y = (float) ((double) Screen.height * (double) restrictedAreaScale[1] / 2.0);
    if ((double) x != 0.0 && (double) y != 0.0)
      return new Vector2(x, y);
    LogManager.LogError("@策划 GameConfigUtilities.UIRestrictedAreaScale 配置错误，两个值不能为0");
    return Vector2.one;
  }

  private bool IsInScreen(Vector3 position)
  {
    return 0.0 < (double) position.x && (double) position.x < (double) Screen.width && (double) position.y > 0.0 && (double) position.y < (double) Screen.height && (double) position.z > 0.0;
  }

  private Vector3 GetNode(Vector3 pos, Vector3 startPos, float v)
  {
    pos = new Vector3(pos.x, pos.y, 0.0f);
    Vector3 vector3 = (pos - startPos) * (Mathf.Abs(startPos.x - v) / Mathf.Abs(pos.x - startPos.x));
    return startPos + vector3;
  }

  private Vector3 GetNode2(Vector3 pos, Vector3 startPos, float v)
  {
    pos = new Vector3(pos.x, pos.y, 0.0f);
    Vector3 vector3 = (pos - startPos) * (Mathf.Abs(startPos.y - v) / Mathf.Abs(pos.y - startPos.y));
    return startPos + vector3;
  }

  private void OnPlayerEnterOccupyArea(bool enter, Vector2 offset, float lerpSpeed)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    if (enter)
    {
      this.ForceSetPosLerpSpeed = lerpSpeed;
      this.ForceSetPos = new Vector3((float) Screen.width / 2f, (float) Screen.height / 2f, 0.0f) + new Vector3(offset.x, offset.y, 0.0f);
    }
    else
      this.ForceSetPos = Vector3.zero;
  }

  public void Exit()
  {
    Singleton<UIGuidManager>.instance.nonOverlappingObjects.UnRegisterObj(this);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, Vector2, float>((object) this, "PlayerEnterOccupyArea", new Action<bool, Vector2, float>(this.OnPlayerEnterOccupyArea));
    if (this.arrowExt != null)
    {
      foreach (IUIArrowGuidExt uiArrowGuidExt in this.arrowExt)
        uiArrowGuidExt?.OnDestroy();
      this.arrowExt = (List<IUIArrowGuidExt>) null;
    }
    this.SetAlpha(1f);
    this.SetActive(true);
    if (this.entityData == null)
      return;
    EntityExtension.HideEntityWithLoading(this.entityData.Id);
    this.entityData = (CommonEntityData) null;
  }
}
