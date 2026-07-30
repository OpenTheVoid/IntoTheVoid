// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueMapUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.UI.SystemUI;
using DG.Tweening;
using DG.Tweening.Core;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.UI;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace MyInk;

public class DialogueMapUI : DialogueBaseUI
{
  private static readonly int Active = Animator.StringToHash(nameof (Active));
  private static readonly int EndDialogue = Animator.StringToHash(nameof (EndDialogue));
  private static readonly int CloseWindow = Animator.StringToHash(nameof (CloseWindow));
  private const string ChatGroupPath = "Assets/ABResources/UI/Windows/InkDialogueWindow/NodeChatGroup.prefab";
  private const string NodeDialoguePath = "Assets/ABResources/UI/Windows/InkDialogueWindow/NodeDialogue_Up.prefab";
  private const int DroneNodeId = 100;
  private const float EndDialogueDelay = 0.5f;
  [Header("UI")]
  [SerializeField]
  private Transform dialogueRoot;
  [Header("电话UI")]
  [SerializeField]
  private Transform phoneDialogue;
  [SerializeField]
  private TextDisplay phoneText;
  [SerializeField]
  private Image phoneIcon;
  private int _curUpIndex;
  private int _curRightIndex;
  private TextDisplay _nodeText;
  private Dictionary<int, int> _npcNodeDic;
  private Dictionary<int, Transform> _nodeChatDic;
  private List<uint> _serIDList;
  private bool _mIsPhone;
  private int _mDroneIndex;
  private List<Image> _mImageList;
  private Tween _tween;
  private MapLevelManager _mapLevelManager;
  private Camera _mapCamera;
  private LevelGroupProcessing _levelGroupProcessing;
  private Animator _animator;
  private Transform _windowCommonPanel;
  private Transform _levelWindow;
  private Slider _levelSlider;
  private int _guideHeadIcon;
  private string[] _idSplitTags;
  private string _recordContent;
  private Action _recordAction;
  private bool _isFocusNode;
  private bool _isWaiting;
  private Transform _curNodeDialogue;
  private int _droneOnNode;
  private string[] _emoSplitTag;

  public override void EnterDialogue()
  {
    base.EnterDialogue();
    this.InitData();
  }

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("Mask_ChangeGuideHeadIcon", new Action<int>(this.SetIcon));
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("Mask_ChangeGuideHeadIcon", new Action<int>(this.SetIcon));
  }

  public void InitData()
  {
    this._isWaiting = false;
    this._curUpIndex = 0;
    this._curRightIndex = 0;
    this._mDroneIndex = 0;
    this._droneOnNode = UILevelManager.OriginNodeID;
    this._npcNodeDic = new Dictionary<int, int>();
    this._nodeChatDic = new Dictionary<int, Transform>();
    this._serIDList = new List<uint>();
    this._mImageList = new List<Image>();
    this._curNodeDialogue = (Transform) null;
    this.InitCompData();
    this.InitUIData();
  }

  private void InitCompData() => this._animator = this.transform.GetComponent<Animator>();

  private void InitUIData()
  {
    this._windowCommonPanel = GameEntry.Lua.GetWindowCommonPanel();
    if ((bool) (UnityEngine.Object) this._windowCommonPanel)
      this._windowCommonPanel.gameObject.UIActiveByCg(false);
    this._levelWindow = GameEntry.Lua.GetWindowByID(LuaWindowConfig.LevelWindow);
    if (!(bool) (UnityEngine.Object) this._levelWindow)
      return;
    this._levelSlider = this._levelWindow.Find("root/ScaleSlider").GetComponent<Slider>();
    if ((bool) (UnityEngine.Object) this._levelSlider)
      this._levelSlider.value = 1f;
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    if ((bool) (UnityEngine.Object) currentMapEntity)
    {
      this._mapLevelManager = currentMapEntity.transform.GetComponent<MapLevelManager>();
      this._mapLevelManager.DontDragMapOverUI();
      this._mapCamera = this._mapLevelManager.mapCamera;
      this._levelGroupProcessing = currentMapEntity.transform.GetComponent<LevelGroupProcessing>();
    }
    this.SetFocusSlider();
  }

  private void SetFocusSlider()
  {
    if (!(bool) (UnityEngine.Object) this._mapCamera)
      return;
    int num1 = GameConfigUtilities.CityMapView[0];
    int num2 = GameConfigUtilities.CityMapView[1];
    int num3 = GameConfigUtilities.CityMapCarmeraRotationX[0];
    int num4 = GameConfigUtilities.CityMapCarmeraRotationX[1];
    float num5 = GameConfigUtilities.CityMapCarmeraY[0];
    float num6 = GameConfigUtilities.CityMapCarmeraY[1];
    int num7 = num2 - (num2 - num1);
    if (!(bool) (UnityEngine.Object) this._mapCamera)
      return;
    this._mapCamera.fieldOfView = (float) num7;
    int x = num4 - (num4 - num3);
    float num8 = num6 - (float) (((double) num6 - (double) num5) * 1.0);
    Vector3 position = this._mapCamera.transform.position;
    this._mapCamera.transform.localRotation = Quaternion.Euler((float) x, 0.0f, 0.0f);
    this._mapCamera.transform.localPosition = new Vector3(position.x, num8 + 200f, position.z);
  }

  private void SetLockState(bool state)
  {
    if (!(bool) (UnityEngine.Object) this.continueButton)
      return;
    this.continueButton.interactable = !state;
  }

  private static void EndAllDialoguesInGroup(Transform chatGroup)
  {
    Animator[] animArr = chatGroup.GetComponentsInChildren<Animator>();
    for (int index = 0; index < animArr.Length; ++index)
      animArr[index].SetTrigger(DialogueMapUI.EndDialogue);
    Timing.CallDelayed(0.5f, (Action) (() =>
    {
      for (int index = 0; index < animArr.Length; ++index)
        animArr[index].gameObject.CustomActive(false);
    }));
  }

  private static void EndDialogueForNpcInGroup(Transform chatGroup, int npcID, bool renameToZero)
  {
    for (int index = 0; index < chatGroup.childCount; ++index)
    {
      Transform tempNode = chatGroup.GetChild(index);
      if (!(tempNode.name != npcID.ToString()))
      {
        if (renameToZero)
          tempNode.name = "0";
        tempNode.GetComponent<Animator>().SetTrigger(DialogueMapUI.EndDialogue);
        Timing.CallDelayed(0.5f, (Action) (() =>
        {
          tempNode.gameObject.CustomActive(false);
          tempNode.SetAsLastSibling();
        }));
      }
    }
  }

  private static void EndFirstDialogueAndReorder(Transform chatGroup, Action onEndCb = null)
  {
    Transform temp = chatGroup.GetChild(0);
    temp.GetComponent<Animator>().SetTrigger(DialogueMapUI.EndDialogue);
    Timing.CallDelayed(0.5f, (Action) (() =>
    {
      temp.gameObject.CustomActive(false);
      temp.SetAsLastSibling();
      Action action = onEndCb;
      if (action == null)
        return;
      action();
    }));
  }

  private void DeactivateNonMatchingAnimators(int npcID, int existIndex)
  {
    foreach (KeyValuePair<int, Transform> keyValuePair in this._nodeChatDic)
    {
      Animator[] componentsInChildren = keyValuePair.Value.GetComponentsInChildren<Animator>();
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        Animator animator = componentsInChildren[index];
        if (animator.transform.name != npcID.ToString())
          animator.SetBool(DialogueMapUI.Active, false);
        else if (index == existIndex)
          animator.SetBool(DialogueMapUI.Active, false);
      }
    }
  }

  private void LoadDialogueAsset(
    Transform parent,
    int npcID,
    NpcSht npcSht,
    int nodeID,
    bool trackAsset,
    bool endFirstAfter)
  {
    this._isWaiting = true;
    this.SetLockState(true);
    int num = (int) Singleton<UIResManager>.instance.LoadAssets("Assets/ABResources/UI/Windows/InkDialogueWindow/NodeDialogue_Up.prefab", (Action<uint, GameObject>) ((a, obj) =>
    {
      if (trackAsset)
        this._serIDList.Add(a);
      if (!(bool) (UnityEngine.Object) obj)
        return;
      obj.name = npcID.ToString();
      this.SetCurDialogue(obj.transform, npcSht, nodeID);
      this._isWaiting = false;
      this.SetDialogueTyperText(this._recordContent, this._recordAction);
      this.SetTextEmo((string) null, this._emoSplitTag);
      if (endFirstAfter)
      {
        obj.UIActiveByCg(false);
        DialogueMapUI.EndFirstDialogueAndReorder(parent, (Action) (() =>
        {
          obj.UIActiveByCg(true);
          this.SetLockState(false);
        }));
      }
      else
        this.SetLockState(false);
    }), parent.gameObject, true);
  }

  private void SetIcon(int headIcon) => this._guideHeadIcon = headIcon;

  public override void SetCharacterIDTag(string[] splitTag) => this._idSplitTags = splitTag;

  protected override void SetDialogueTyperText(string content, Action callBack)
  {
    if (this._mIsPhone)
    {
      if ((bool) (UnityEngine.Object) this.phoneText)
      {
        this.phoneText.Play(content, callBack);
      }
      else
      {
        if (callBack == null)
          return;
        callBack();
      }
    }
    else if (!this._isWaiting)
    {
      if ((bool) (UnityEngine.Object) this._nodeText)
      {
        this._nodeText.Play(content, callBack);
      }
      else
      {
        if (callBack == null)
          return;
        callBack();
      }
    }
    else
    {
      this._recordContent = content;
      this._recordAction = callBack;
    }
  }

  public void SetFocusNode(string tagKey, string[] splitTag)
  {
    this._isFocusNode = true;
    NodeSht nodeSht = Singleton<ExcelDataLoader>.instance.Get<NodeSht>(int.Parse(splitTag[1].Trim()));
    Transform transform;
    if (nodeSht == null || (UnityEngine.Object) this._levelGroupProcessing == (UnityEngine.Object) null || !this._levelGroupProcessing.GetMapLevelFollowTarget().TryGetValue("Node" + nodeSht.NodeNumber.ToString(), out transform) || (UnityEngine.Object) this._mapLevelManager == (UnityEngine.Object) null)
      return;
    this._mapLevelManager.SetMapCameraFocus(transform.position, new Vector3(0.0f, 200f, 0.0f));
  }

  public void SetFocusDrone()
  {
    this._isFocusNode = false;
    CommonEntityObject droneEntityObj = UILevelManager.DroneEntityObj;
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    if (!(bool) (UnityEngine.Object) droneEntityObj || !(bool) (UnityEngine.Object) currentMapEntity || !(bool) (UnityEngine.Object) this._mapLevelManager)
      return;
    this._mapLevelManager.SetMapCameraFocus(droneEntityObj.transform.position, new Vector3(0.0f, 200f, 0.0f));
  }

  public void SetPhoneDialogue()
  {
    this._mDroneIndex = 0;
    this._mIsPhone = true;
    this.phoneDialogue.gameObject.UIActiveByCg(true);
    string s;
    MonoSingleton<DialogueManager>.Instance.GetVariableState(this._idSplitTags[1].Trim(), out s);
    int num = int.Parse(s);
    NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(num);
    if ((bool) (UnityEngine.Object) this.phoneIcon)
    {
      this.phoneIcon.ReleaseImgSprite();
      this.phoneIcon.SetSprite(npcSht.Icon);
    }
    int key;
    Transform chatGroup;
    if (!this._npcNodeDic.TryGetValue(num, out key) || !this._nodeChatDic.TryGetValue(key, out chatGroup))
      return;
    DialogueMapUI.EndDialogueForNpcInGroup(chatGroup, num, true);
  }

  public void SetNodeDialogue(string tagKey, string[] splitTag)
  {
    this._isWaiting = false;
    this._mDroneIndex = 0;
    this._mIsPhone = false;
    this.phoneDialogue.gameObject.UIActiveByCg(false);
    int nodeID = int.Parse(splitTag[1].Trim());
    string s;
    MonoSingleton<DialogueManager>.Instance.GetVariableState(this._idSplitTags[1].Trim(), out s);
    int npcID = int.Parse(s);
    NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(npcID);
    Transform chatGroup1;
    if (nodeID == this._droneOnNode && this._nodeChatDic.TryGetValue(100, out chatGroup1))
      DialogueMapUI.EndAllDialoguesInGroup(chatGroup1);
    bool flag = false;
    int existIndex = -1;
    Transform nodeDialogue = (Transform) null;
    Transform transform;
    if (this._nodeChatDic.TryGetValue(nodeID, out transform))
    {
      flag = transform.childCount >= 3;
      for (int index = 0; index < transform.childCount; ++index)
      {
        if (transform.GetChild(index).name == npcID.ToString())
          existIndex = index;
      }
    }
    this.DeactivateNonMatchingAnimators(npcID, existIndex);
    if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
    {
      if (flag && transform.childCount == 4)
      {
        nodeDialogue = transform.GetChild(transform.childCount - 1);
        DialogueMapUI.EndFirstDialogueAndReorder(transform);
      }
      else if (flag && transform.childCount < 4)
        this.LoadDialogueAsset(transform, npcID, npcSht, nodeID, true, true);
      else if (!flag)
        this.LoadDialogueAsset(transform, npcID, npcSht, nodeID, true, false);
    }
    else
    {
      this._isWaiting = true;
      this.SetLockState(true);
      int num1 = (int) Singleton<UIResManager>.instance.LoadAssets("Assets/ABResources/UI/Windows/InkDialogueWindow/NodeChatGroup.prefab", (Action<uint, GameObject>) ((a, charObj) =>
      {
        this._serIDList.Add(a);
        charObj.name = nodeID.ToString();
        this._nodeChatDic[nodeID] = charObj.transform;
        int num2 = (int) Singleton<UIResManager>.instance.LoadAssets("Assets/ABResources/UI/Windows/InkDialogueWindow/NodeDialogue_Up.prefab", (Action<uint, GameObject>) ((b, nodeObj) =>
        {
          this._serIDList.Add(b);
          nodeObj.name = npcID.ToString();
          this.SetCurDialogue(nodeObj.transform, npcSht, nodeID);
          this._isWaiting = false;
          this.SetDialogueTyperText(this._recordContent, this._recordAction);
          this.SetTextEmo((string) null, this._emoSplitTag);
          this.SetLockState(false);
        }), charObj, true);
      }), this.dialogueRoot.gameObject, true);
    }
    int key;
    Transform chatGroup2;
    if (this._npcNodeDic.TryGetValue(npcID, out key) && key != nodeID && this._nodeChatDic.TryGetValue(key, out chatGroup2))
      DialogueMapUI.EndDialogueForNpcInGroup(chatGroup2, npcID, false);
    this._npcNodeDic[npcID] = nodeID;
    if (!(bool) (UnityEngine.Object) nodeDialogue)
      return;
    this.SetCurDialogue(nodeDialogue, npcSht, nodeID);
  }

  private void SetCurDialogue(Transform nodeDialogue, NpcSht npcSht, int nodeID)
  {
    if (!(bool) (UnityEngine.Object) nodeDialogue)
      return;
    this._curNodeDialogue = nodeDialogue;
    TextDisplay component1 = nodeDialogue.Find("Content/CornerGroup/TextBG/Text").GetComponent<TextDisplay>();
    Image component2 = nodeDialogue.Find("Content/CornerGroup/HeadBG/HeadIconMask/HeadIcon").GetComponent<Image>();
    Animator component3 = nodeDialogue.GetComponent<Animator>();
    this._nodeText = component1;
    if ((bool) (UnityEngine.Object) component2)
    {
      int resID = this._guideHeadIcon != 0 ? this._guideHeadIcon : npcSht.Icon;
      component2.ReleaseImgSprite();
      component2.SetSprite(resID);
      this._mImageList.Add(component2);
    }
    if ((bool) (UnityEngine.Object) component3)
      component3.SetBool(DialogueMapUI.Active, true);
    nodeDialogue.gameObject.CustomActive(true);
    if (!(bool) (UnityEngine.Object) this._mapLevelManager || !(bool) (UnityEngine.Object) this._levelGroupProcessing)
      return;
    AppendedLevelItem component4 = nodeDialogue.parent.GetComponent<AppendedLevelItem>();
    if (nodeID == 100)
    {
      CommonEntityObject droneEntityObj = UILevelManager.DroneEntityObj;
      if (!(bool) (UnityEngine.Object) droneEntityObj)
        return;
      Camera mapCamera = this._mapLevelManager.mapCamera;
      Camera uiCamera = Singleton<UICameraManager>.instance.uiCamera;
      Vector3 screenPoint = mapCamera.WorldToScreenPoint(droneEntityObj.transform.position);
      if ((bool) (UnityEngine.Object) uiCamera)
      {
        Vector3 worldPoint = uiCamera.ScreenToWorldPoint(screenPoint) with
        {
          z = 0.0f
        };
        nodeDialogue.parent.position = worldPoint;
      }
      component4.SetTargetParent(droneEntityObj.transform);
      component4.SetMapCamera(mapCamera);
    }
    else
    {
      NodeSht nodeSht = Singleton<ExcelDataLoader>.instance.Get<NodeSht>(nodeID);
      if (nodeSht == null)
        return;
      Transform trans;
      if (this._levelGroupProcessing.GetMapLevelFollowTarget().TryGetValue("Node" + nodeSht.NodeNumber.ToString(), out trans))
        component4.SetTargetParent(trans);
      component4.SetMapCamera(this._mapLevelManager.mapCamera);
    }
  }

  public void SetDroneDialogue(string tagKey, string[] splitTag)
  {
    this._mDroneIndex = 0;
    this._mIsPhone = false;
    this.phoneDialogue.gameObject.UIActiveByCg(false);
    Transform chatGroup1;
    if (this._nodeChatDic.TryGetValue(this._droneOnNode, out chatGroup1))
      DialogueMapUI.EndAllDialoguesInGroup(chatGroup1);
    string s;
    MonoSingleton<DialogueManager>.Instance.GetVariableState(this._idSplitTags[1].Trim(), out s);
    int npcID = int.Parse(s);
    NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(npcID);
    bool flag = false;
    int existIndex = -1;
    Transform nodeDialogue = (Transform) null;
    Transform transform;
    if (this._nodeChatDic.TryGetValue(100, out transform))
    {
      flag = transform.childCount >= 3;
      for (int index = 0; index < transform.childCount; ++index)
      {
        if (transform.GetChild(index).name == npcID.ToString())
          existIndex = index;
      }
    }
    this.DeactivateNonMatchingAnimators(npcID, existIndex);
    if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
    {
      if (flag && transform.childCount == 4)
      {
        nodeDialogue = transform.GetChild(transform.childCount - 1);
        DialogueMapUI.EndFirstDialogueAndReorder(transform);
      }
      else if (flag && transform.childCount < 4)
        this.LoadDialogueAsset(transform, npcID, npcSht, 100, false, true);
      else if (!flag)
        this.LoadDialogueAsset(transform, npcID, npcSht, 100, false, false);
    }
    else
    {
      this._isWaiting = true;
      this.SetLockState(true);
      int num1 = (int) Singleton<UIResManager>.instance.LoadAssets("Assets/ABResources/UI/Windows/InkDialogueWindow/NodeChatGroup.prefab", (Action<uint, GameObject>) ((a1, charObj) =>
      {
        charObj.name = 100.ToString();
        this._nodeChatDic[100] = charObj.transform;
        int num2 = (int) Singleton<UIResManager>.instance.LoadAssets("Assets/ABResources/UI/Windows/InkDialogueWindow/NodeDialogue_Up.prefab", (Action<uint, GameObject>) ((a2, nodeObj) =>
        {
          nodeObj.name = npcID.ToString();
          this.SetCurDialogue(nodeObj.transform, npcSht, 100);
          this._isWaiting = false;
          this.SetDialogueTyperText(this._recordContent, this._recordAction);
          this.SetTextEmo((string) null, this._emoSplitTag);
          this.SetLockState(false);
        }), charObj, true);
      }), this.dialogueRoot.gameObject, true);
    }
    int key;
    Transform chatGroup2;
    if (this._npcNodeDic.TryGetValue(npcID, out key) && key != 100 && this._nodeChatDic.TryGetValue(key, out chatGroup2))
      DialogueMapUI.EndDialogueForNpcInGroup(chatGroup2, npcID, false);
    this._npcNodeDic[npcID] = 100;
    if (!(bool) (UnityEngine.Object) nodeDialogue)
      return;
    this.SetCurDialogue(nodeDialogue, npcSht, 100);
  }

  public override void SetDroneMoveTo(string tagKey, string[] splitTag)
  {
    int key = int.Parse(splitTag[1].Trim());
    this._droneOnNode = key;
    Transform chatGroup;
    if (this._nodeChatDic.TryGetValue(key, out chatGroup))
      DialogueMapUI.EndAllDialoguesInGroup(chatGroup);
    CommonEntityObject droneEntity = UILevelManager.DroneEntityObj;
    if (!(bool) (UnityEngine.Object) droneEntity || !(bool) (UnityEngine.Object) this._levelGroupProcessing)
      return;
    droneEntity.Visible = true;
    NodeSht nodeSht = Singleton<ExcelDataLoader>.instance.Get<NodeSht>(key);
    Transform transform;
    if (nodeSht == null || !this._levelGroupProcessing.GetMapLevelFollowTarget().TryGetValue("Node" + nodeSht.NodeNumber.ToString(), out transform))
      return;
    if (this._tween != null && TweenExtensions.IsActive(this._tween))
      TweenExtensions.Kill(this._tween);
    int[] droneLowMiniPosition = GameConfigUtilities.MapDroneLow_Mini_Position;
    this._tween = (Tween) DOTween.To((DOGetter<Vector3>) (() => droneEntity.transform.localPosition), (DOSetter<Vector3>) (x => droneEntity.transform.localPosition = x), transform.localPosition + new Vector3((float) droneLowMiniPosition[0], (float) droneLowMiniPosition[1], (float) droneLowMiniPosition[2]), 1f);
    if (this._isFocusNode || !(bool) (UnityEngine.Object) this._mapLevelManager)
      return;
    this._mapLevelManager.SetMapCameraFocus(transform.position, new Vector3(0.0f, 200f, 0.0f));
  }

  public void SetDroneAppear(string tagKey, string[] splitTag)
  {
    int key = int.Parse(splitTag[1].Trim());
    BaseObject currentMapEntity = UILevelManager.GetCurrentMapEntity();
    CommonEntityObject droneEntityObj = UILevelManager.DroneEntityObj;
    if (!(bool) (UnityEngine.Object) droneEntityObj || !(bool) (UnityEngine.Object) currentMapEntity)
      return;
    droneEntityObj.Visible = true;
    LevelGroupProcessing component = currentMapEntity.transform.GetComponent<LevelGroupProcessing>();
    NodeSht nodeSht = Singleton<ExcelDataLoader>.instance.Get<NodeSht>(key);
    Transform transform;
    if (nodeSht == null || !component.GetMapLevelFollowTarget().TryGetValue("Node" + nodeSht.NodeNumber.ToString(), out transform))
      return;
    droneEntityObj.transform.position = transform.position;
  }

  public void SetDroneLeave()
  {
    CommonEntityObject droneEntityObj = UILevelManager.DroneEntityObj;
    if (!(bool) (UnityEngine.Object) droneEntityObj)
      return;
    droneEntityObj.Visible = false;
  }

  public void SetTextEmo(string tagKey, string[] splitTag)
  {
    if (this._isWaiting)
    {
      this._emoSplitTag = splitTag;
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this._curNodeDialogue || this._isWaiting || splitTag == null)
        return;
      string name = splitTag[1].Trim();
      Animator animator = !this._mIsPhone ? this._curNodeDialogue.GetComponent<Animator>() : this.phoneDialogue.GetComponent<Animator>();
      if ((UnityEngine.Object) animator == (UnityEngine.Object) null)
        return;
      foreach (AnimatorControllerParameter parameter in animator.parameters)
      {
        if (parameter.name == name)
          animator.SetTrigger(name);
      }
      this._emoSplitTag = (string[]) null;
    }
  }

  public override void ExitDialogue()
  {
    this.PlayExitAnim();
    this.ResetDoTween();
    this.ResetUI();
    Timing.CallDelayed(0.5f, (Action) (() =>
    {
      if (this._serIDList != null)
      {
        foreach (uint serId in this._serIDList)
          Singleton<UIResManager>.instance.ReleaseAsset(serId);
        this._serIDList.Clear();
        this._serIDList = (List<uint>) null;
      }
      if ((bool) (UnityEngine.Object) this.phoneIcon)
        this.phoneIcon.ReleaseImgSprite();
      this._nodeChatDic?.Clear();
      this._npcNodeDic?.Clear();
      this._curNodeDialogue = (Transform) null;
      if (this._mImageList != null && this._mImageList.Count > 0)
      {
        foreach (Image mImage in this._mImageList)
          mImage.ReleaseImgSprite();
      }
      base.ExitDialogue();
    }));
  }

  private void PlayExitAnim()
  {
    if ((bool) (UnityEngine.Object) this._animator)
      this._animator.SetTrigger(DialogueMapUI.CloseWindow);
    if (this._nodeChatDic != null && this._nodeChatDic.Count > 0)
    {
      foreach (KeyValuePair<int, Transform> keyValuePair in this._nodeChatDic)
      {
        foreach (Animator componentsInChild in keyValuePair.Value.GetComponentsInChildren<Animator>())
          componentsInChild.SetTrigger(DialogueMapUI.EndDialogue);
      }
    }
    if (!(bool) (UnityEngine.Object) this.phoneDialogue)
      return;
    Animator component = this.phoneDialogue.GetComponent<Animator>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.SetTrigger(DialogueMapUI.EndDialogue);
  }

  private void ResetDoTween()
  {
    if (this._tween != null && TweenExtensions.IsActive(this._tween))
      TweenExtensions.Kill(this._tween);
    this._tween = (Tween) null;
  }

  private void ResetUI()
  {
    if ((bool) (UnityEngine.Object) this._windowCommonPanel)
      this._windowCommonPanel.gameObject.UIActiveByCg(true);
    if (!(bool) (UnityEngine.Object) this._levelSlider)
      return;
    this._levelSlider.enabled = true;
  }
}
