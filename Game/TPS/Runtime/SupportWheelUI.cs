// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SupportWheelUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.Lua;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SupportWheelUI : MonoBehaviour
{
  private Camera uiCamera;
  private GameObject root;
  private Transform selectMark;
  private RectTransform rect_mouseIcon;
  private RectTransform rect_CheckArea;
  private WheelItem[] items;
  private int lastItem;
  private bool curActive;
  private Vector2 lastMousePos;
  private bool isPC;
  private Dictionary<int, float> fingerStamp;
  private int curFingerId;
  private Vector2 startMousePos;

  public void Awake()
  {
    ItemData[] supportWheel = Singleton<LevelManager>.instance.supportWheel;
    if (supportWheel == null)
    {
      this.gameObject.CustomActive(false);
    }
    else
    {
      this.root = this.transform.Find("Root")?.gameObject;
      if ((UnityEngine.Object) this.root == (UnityEngine.Object) null)
      {
        LogManager.LogError("CF2-Opsive-UCC-Rig: Wheel缺少子物体Root");
      }
      else
      {
        this.uiCamera = Singleton<UICameraManager>.instance.uiCamera;
        this.InitItems(supportWheel);
        this.selectMark = this.root.transform.Find("InsideWheel/SelectMark");
        this.rect_mouseIcon = this.root.transform.Find("InsideWheel/MouseIcon").GetComponent<RectTransform>();
        this.rect_CheckArea = this.root.transform.Find("InsideWheel/icon").GetComponent<RectTransform>();
        this.root.CustomActive(false);
        this.curActive = false;
        this.isPC = LuaCSharpBridgeUtil.LuaGetPlatformIsPC();
        this.fingerStamp = new Dictionary<int, float>();
        this.RegisterEvent();
      }
    }
  }

  public void OnDestroy()
  {
    this.UnRegisterEvent();
    this.UnInitItems();
    this.uiCamera = (Camera) null;
    this.root = (GameObject) null;
    this.selectMark = (Transform) null;
    this.rect_mouseIcon = (RectTransform) null;
    this.fingerStamp?.Clear();
    this.fingerStamp = (Dictionary<int, float>) null;
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<SupportWheelEventType>("SupportWheelEvent", new Action<SupportWheelEventType>(this.Invoke));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SupportWheelEventType>("SupportWheelEvent", new Action<SupportWheelEventType>(this.Invoke));
  }

  private void Update()
  {
    if (this.items == null)
      return;
    Vector2 screenPoint = Vector2.zero;
    if (this.curActive)
    {
      Vector2 vector2_1 = new Vector2((float) Screen.width / 2f, (float) Screen.height / 2f);
      if (this.isPC)
      {
        screenPoint = (Vector2) Input.mousePosition;
      }
      else
      {
        Touch touch;
        if (this.TryGetTouch(out touch))
        {
          Vector2 vector2_2 = new Vector2(touch.position.x, touch.position.y);
          screenPoint = vector2_1 + vector2_2 - this.startMousePos;
        }
        if ((bool) (UnityEngine.Object) this.rect_mouseIcon)
        {
          Vector2 vector2_3 = screenPoint - vector2_1;
          this.rect_mouseIcon.anchoredPosition = (double) vector2_3.sqrMagnitude <= 1369.0 ? vector2_3 : vector2_3.normalized * 37f;
        }
      }
      bool flag1 = (double) (this.lastMousePos - screenPoint).sqrMagnitude > 0.0099999997764825821;
      bool flag2 = false;
      if (flag1)
      {
        this.lastItem = -1;
        this.lastMousePos = screenPoint;
        flag2 = RectTransformUtility.RectangleContainsScreenPoint(this.rect_CheckArea, screenPoint, this.uiCamera);
        if ((bool) (UnityEngine.Object) this.selectMark)
        {
          this.selectMark.gameObject.CustomActive(!flag2);
          if (!flag2)
            this.selectMark.localEulerAngles = new Vector3(0.0f, 0.0f, Vector2.SignedAngle(Vector2.right, screenPoint - vector2_1));
        }
      }
      int num1 = int.MaxValue;
      int num2 = int.MaxValue;
      for (int index = 0; index < this.items.Length; ++index)
      {
        WheelItem wheelItem = this.items[index];
        if (wheelItem != null)
        {
          if (!wheelItem.Invalid())
          {
            wheelItem.UpdateLogic();
            int curCd = wheelItem.GetCurCd();
            if (curCd < num1)
            {
              num1 = curCd;
              num2 = wheelItem.GetMaxCd();
            }
            wheelItem.UpdateUI();
          }
          if (flag1)
          {
            bool active = !flag2 && RectTransformUtility.RectangleContainsScreenPoint(wheelItem.highLightRect, screenPoint, this.uiCamera);
            wheelItem.HighLight(active);
            if (active)
              this.lastItem = index;
          }
        }
      }
      if (num1 == int.MaxValue)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillConfig.CustomKeyboardType, int, int>("CustomButtonUICd", SkillConfig.CustomKeyboardType.SupportWheel, num1, num2);
    }
    else
    {
      if (!this.isPC)
        this.UpdateFinger();
      int num3 = int.MaxValue;
      int num4 = int.MaxValue;
      for (int index = 0; index < this.items.Length; ++index)
      {
        WheelItem wheelItem = this.items[index];
        if (wheelItem != null && !wheelItem.Invalid())
        {
          wheelItem.UpdateLogic();
          int curCd = wheelItem.GetCurCd();
          if (curCd < num3)
          {
            num3 = curCd;
            num4 = wheelItem.GetMaxCd();
          }
        }
      }
      if (num3 == int.MaxValue)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillConfig.CustomKeyboardType, int, int>("CustomButtonUICd", SkillConfig.CustomKeyboardType.SupportWheel, num3, num4);
    }
  }

  private void InitItems(ItemData[] supportWheel)
  {
    Transform transform = this.root.transform.Find("WheelImage_Action");
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
    {
      LogManager.LogError("CF2-Opsive-UCC-Rig: Wheel/Root缺少子物体WheelImage_Action");
    }
    else
    {
      this.items = new WheelItem[4];
      int battlefieldAidSlot = GameEntry.Lua.GetBattlefieldAidSlot();
      for (int index = 0; index < this.items.Length; ++index)
      {
        Transform child = transform.GetChild(index);
        if (!((UnityEngine.Object) child == (UnityEngine.Object) null))
        {
          ItemData itemData = supportWheel[index];
          WheelItem wheelItem = new WheelItem();
          wheelItem.Init(child, itemData);
          if (index >= battlefieldAidSlot)
            wheelItem.Lock();
          this.items[index] = wheelItem;
        }
      }
    }
  }

  private void UnInitItems()
  {
    if (this.items == null)
      return;
    for (int index = 0; index < this.items.Length; ++index)
      this.items[index]?.UnInit();
  }

  private void Invoke(SupportWheelEventType type)
  {
    switch (type)
    {
      case SupportWheelEventType.StartSkill:
        if (!this.isPC)
        {
          this.UpdateFinger();
          float num1 = float.MaxValue;
          this.curFingerId = -1;
          foreach (KeyValuePair<int, float> keyValuePair in this.fingerStamp)
          {
            int num2;
            float num3;
            keyValuePair.Deconstruct(out num2, out num3);
            int num4 = num2;
            float num5 = Time.time - num3;
            if ((double) num5 < (double) num1 && (double) num5 <= 0.10000000149011612)
            {
              num1 = num5;
              this.curFingerId = num4;
            }
          }
        }
        this.SetActive(true);
        break;
      case SupportWheelEventType.StopSkill:
        if (!this.curActive)
          break;
        if (this.lastItem >= 0)
          this.items[this.lastItem]?.Select();
        this.SetActive(false);
        break;
      case SupportWheelEventType.CloseOnly:
        this.SetActive(false);
        break;
      case SupportWheelEventType.Select1:
        this.items[0]?.Select();
        break;
      case SupportWheelEventType.Select2:
        this.items[1]?.Select();
        break;
      case SupportWheelEventType.Select3:
        this.items[2]?.Select();
        break;
      case SupportWheelEventType.Select4:
        this.items[3]?.Select();
        break;
      default:
        LogManager.LogError($"[SupportWheelUI] 未实现事件类型{type}");
        break;
    }
  }

  private void SetActive(bool active)
  {
    if (this.curActive == active)
      return;
    this.curActive = active;
    this.root.CustomActive(active);
    this.SetBlockChara(active);
    CursorManager.SetCursor(active, CursorFlag.SupportWheel);
    if (!active)
      return;
    if (this.isPC)
    {
      this.startMousePos = (Vector2) Input.mousePosition;
    }
    else
    {
      Touch touch1;
      if (this.TryGetTouch(out touch1))
        this.startMousePos = new Vector2(touch1.position.x, touch1.position.y);
      else if (Input.touchCount > 0)
      {
        Touch touch2 = Input.GetTouch(0);
        this.startMousePos = new Vector2(touch2.position.x, touch2.position.y);
      }
    }
    this.Update();
  }

  private void SetBlockChara(bool block)
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null)
      return;
    if (block)
    {
      character.AddState(StateFlag.BlockSkill);
      character.AddState(StateFlag.BlockInputCamera);
    }
    else
    {
      character.RemoveState(StateFlag.BlockSkill);
      character.RemoveState(StateFlag.BlockInputCamera);
    }
  }

  private bool TryGetTouch(out Touch touch)
  {
    for (int index = 0; index < Input.touchCount; ++index)
    {
      Touch touch1 = Input.GetTouch(index);
      if (touch1.fingerId == this.curFingerId)
      {
        touch = touch1;
        return true;
      }
    }
    touch = new Touch();
    return false;
  }

  private void UpdateFinger()
  {
    if (this.fingerStamp == null)
      return;
    int touchCount = Input.touchCount;
    HashSet<int> intSet = new HashSet<int>();
    for (int index = 0; index < touchCount; ++index)
      intSet.Add(Input.GetTouch(index).fingerId);
    List<int> intList = new List<int>();
    foreach (int key in this.fingerStamp.Keys)
    {
      if (!intSet.Contains(key))
        intList.Add(key);
    }
    foreach (int key in intList)
      this.fingerStamp.Remove(key);
    for (int index = 0; index < touchCount; ++index)
    {
      int fingerId = Input.GetTouch(index).fingerId;
      if (!this.fingerStamp.ContainsKey(fingerId))
        this.fingerStamp.Add(fingerId, Time.time);
    }
  }
}
