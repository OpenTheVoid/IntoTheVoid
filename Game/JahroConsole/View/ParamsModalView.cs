// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ParamsModalView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using JahroConsole.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ParamsModalView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
  public RectTransform ModalViewTransform;
  public Text TitleText;
  public Text DescriptionText;
  public Button CloseButton;
  public Button SubmitButton;
  public Toggle FavoritesToggle;
  public ScrollRect DynamicScrollContent;
  public RectTransform ParamsContentHolder;
  public GameObject StringParamPrefab;
  public GameObject IntParamPrefab;
  public GameObject BoolParamPrefab;
  public GameObject FloatParamPrefab;
  public GameObject DoubleParamPrefab;
  public GameObject ArrayParamPrefab;
  public GameObject Vector3ParamPrefab;
  public GameObject Vector2ParamPrefab;
  public GameObject EnumParamPrefab;
  private List<BaseVisualParam> _visualParams = new List<BaseVisualParam>();
  private RectTransform _parentRect;
  private LayoutElement _dynamicContentHolderLayout;
  private float _keyboardHeightPlace;
  private bool _subscribed;

  internal ConsoleCommandEntry CurrentCommandEntry { get; private set; }

  public ConsoleVisualCommand CurrentVisualCommand { get; private set; }

  private void Awake()
  {
    this._dynamicContentHolderLayout = this.DynamicScrollContent.GetComponent<LayoutElement>();
    this.CloseButton.onClick.AddListener(new UnityAction(this.OnCloseClick));
    this.SubmitButton.onClick.AddListener(new UnityAction(this.OnSubmitClick));
    this.FavoritesToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnFavoritesStateChanged));
  }

  private void Start() => this.gameObject.CustomActive(false);

  public void Open(
    ConsoleVisualCommand visualCommand,
    ConsoleMainWindow mainWindow,
    RectTransform parentRect)
  {
    this._parentRect = parentRect;
    this.CurrentVisualCommand = visualCommand;
    this.CurrentCommandEntry = visualCommand.CommandEntry;
    this.TitleText.text = visualCommand.CommandEntry.Name;
    if (string.IsNullOrEmpty(visualCommand.CommandEntry.Description))
    {
      this.DescriptionText.gameObject.CustomActive(false);
    }
    else
    {
      this.DescriptionText.gameObject.CustomActive(true);
      this.DescriptionText.text = visualCommand.CommandEntry.Description;
    }
    this.DynamicScrollContent.verticalScrollbar.value = 1f;
    this.gameObject.CustomActive(true);
    if (!this._subscribed)
      mainWindow.OnWindowSizeChanged += new Action(this.OnMainWindowSizeChanged);
    this._subscribed = true;
    this.InitParams(visualCommand.CommandEntry);
    this.FavoritesToggle.isOn = visualCommand.CommandEntry.Favorite;
    this.SetPosition(this._parentRect);
  }

  private void LateUpdate()
  {
    InputField componentInChildren = this.GetComponentInChildren<InputField>();
    if (this.IsOpen() && (UnityEngine.Object) componentInChildren != (UnityEngine.Object) null && componentInChildren.isFocused)
    {
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(this.ModalViewTransform, new Vector2(0.0f, KeyboardTracker.GetSoftKeyboardHeight() * (float) Screen.height), (Camera) null, out localPoint);
      float num = Mathf.Max(0.0f, localPoint.y - this.ModalViewTransform.rect.min.y);
      if ((double) num == 0.0)
        return;
      this._keyboardHeightPlace = num;
      this.SetPosition(this._parentRect);
    }
    else
      this._keyboardHeightPlace = 0.0f;
  }

  public void UpdateDynamicContentHolder()
  {
    float a = 0.0f;
    for (int index = 0; index < this.DynamicScrollContent.content.childCount; ++index)
    {
      LayoutElement component = this.DynamicScrollContent.content.GetChild(index).GetComponent<LayoutElement>();
      a += component.preferredHeight + 5f;
    }
    this._dynamicContentHolderLayout.preferredHeight = Mathf.Min(a, 155f);
  }

  public bool IsOpen() => this.gameObject.activeSelf;

  public void Close()
  {
    this.Clear();
    this.gameObject.CustomActive(false);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!((UnityEngine.Object) eventData.pointerPressRaycast.gameObject == (UnityEngine.Object) this.gameObject))
      return;
    this.Close();
  }

  private void OnCloseClick() => this.Close();

  private void OnSubmitClick()
  {
    ConsoleCommandsRegistry.InvokeCommand(this.CurrentCommandEntry, this.CollectResults());
    this.Close();
  }

  private void OnFavoritesStateChanged(bool isOn) => this.CurrentCommandEntry.SetFavorite(isOn);

  private void OnMainWindowSizeChanged() => this.Close();

  private void InitParams(ConsoleCommandEntry commandEntry)
  {
    ParameterInfo[] parameters = commandEntry.MethodInfo.GetParameters();
    if (parameters == null || parameters.Length == 0)
    {
      this.DynamicScrollContent.gameObject.CustomActive(false);
    }
    else
    {
      int index = 0;
      foreach (ParameterInfo parameterInfo in parameters)
      {
        BaseVisualParam visualParam = VisualParamFactory.CreateVisualParam(this, parameterInfo.ParameterType);
        if ((UnityEngine.Object) visualParam != (UnityEngine.Object) null)
        {
          object defaultValue = (object) null;
          if (commandEntry.LatestParams != null && commandEntry.LatestParams.Length != 0)
            defaultValue = commandEntry.LatestParams[index];
          visualParam.Init(parameterInfo.Name, defaultValue);
          this._visualParams.Add(visualParam);
        }
        else
          Jahro.LogError(string.Format(MessagesResource.LogCommandUnsupportedParamters, (object) parameterInfo.Name, (object) parameterInfo.ParameterType));
        ++index;
      }
      this.DynamicScrollContent.gameObject.CustomActive(true);
      this.UpdateDynamicContentHolder();
    }
  }

  private object[] CollectResults()
  {
    string str = "";
    object[] objArray = new object[this._visualParams.Count];
    for (int index = 0; index < this._visualParams.Count; ++index)
    {
      objArray[index] = this._visualParams[index].GetResult();
      str += objArray[index].ToString();
    }
    return objArray;
  }

  private void Clear()
  {
    foreach (BaseVisualParam visualParam in this._visualParams)
    {
      visualParam.OnClear();
      UnityEngine.Object.Destroy((UnityEngine.Object) visualParam.gameObject);
    }
    this._visualParams.Clear();
  }

  private void SetPosition(RectTransform parentRect)
  {
    RectTransform component = this.CurrentVisualCommand.GetComponent<RectTransform>();
    this.ModalViewTransform.position = component.position;
    Vector2 vector2_1 = Vector2.left * component.rect.width / 2f;
    Vector2 vector2_2 = Vector2.up * component.rect.height / 2f;
    Vector2 vector2_3 = new Vector2(0.0f, 1f);
    this.ModalViewTransform.pivot = vector2_3;
    this.ModalViewTransform.anchoredPosition += vector2_1 + vector2_2;
    vector2_2.y = this._keyboardHeightPlace;
    Vector2 vector2_4 = Vector2.Scale(parentRect.rect.size, (Vector2) parentRect.lossyScale);
    Vector2 vector2_5 = Vector2.Scale(this.ModalViewTransform.rect.size, (Vector2) this.ModalViewTransform.lossyScale);
    if ((double) this.ModalViewTransform.position.x + (double) vector2_5.x > (double) vector2_4.x)
    {
      vector2_3.x = 1f;
      this.ModalViewTransform.pivot = vector2_3;
      this.ModalViewTransform.anchoredPosition += Vector2.right * component.rect.width;
    }
    if ((double) vector2_4.x < (double) vector2_5.x * 2.0)
    {
      vector2_3.x = 0.5f;
      this.ModalViewTransform.pivot = vector2_3;
      this.ModalViewTransform.position = (Vector3) new Vector2(parentRect.position.x + vector2_4.x / 2f, component.position.y);
      this.ModalViewTransform.anchoredPosition += Vector2.up * component.rect.height / 2f;
    }
    if ((double) this.ModalViewTransform.position.y - 200.0 < (double) parentRect.position.y - (double) vector2_4.y)
    {
      vector2_3.y = 0.0f;
      vector2_2 += Vector2.down * component.rect.height;
    }
    this.ModalViewTransform.pivot = vector2_3;
    this.ModalViewTransform.anchoredPosition += Vector2.up * vector2_2;
  }
}
