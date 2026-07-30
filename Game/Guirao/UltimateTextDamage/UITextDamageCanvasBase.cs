// Decompiled with JetBrains decompiler
// Type: Guirao.UltimateTextDamage.UITextDamageCanvasBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace Guirao.UltimateTextDamage;

public abstract class UITextDamageCanvasBase : IUITextDamageCanvas
{
  public static System.Collections.Generic.Dictionary<string, UITextDamageCanvasBase.CanvasType> Dictionary = new System.Collections.Generic.Dictionary<string, UITextDamageCanvasBase.CanvasType>()
  {
    {
      "default",
      UITextDamageCanvasBase.CanvasType.Default
    },
    {
      "recover",
      UITextDamageCanvasBase.CanvasType.Default
    },
    {
      "invincible",
      UITextDamageCanvasBase.CanvasType.Default
    },
    {
      "damage",
      UITextDamageCanvasBase.CanvasType.Default
    },
    {
      "scoreNormal",
      UITextDamageCanvasBase.CanvasType.Default
    },
    {
      "critDamage",
      UITextDamageCanvasBase.CanvasType.Crit
    },
    {
      "critDamage2",
      UITextDamageCanvasBase.CanvasType.Crit
    },
    {
      "critDamage3",
      UITextDamageCanvasBase.CanvasType.Crit
    },
    {
      "scoreCritical",
      UITextDamageCanvasBase.CanvasType.Crit
    },
    {
      "scoreWarning",
      UITextDamageCanvasBase.CanvasType.Crit
    },
    {
      "element1",
      UITextDamageCanvasBase.CanvasType.Dot
    },
    {
      "element2",
      UITextDamageCanvasBase.CanvasType.Dot
    },
    {
      "element3",
      UITextDamageCanvasBase.CanvasType.Dot
    },
    {
      "element4",
      UITextDamageCanvasBase.CanvasType.Dot
    },
    {
      "element5",
      UITextDamageCanvasBase.CanvasType.Dot
    },
    {
      "element7",
      UITextDamageCanvasBase.CanvasType.Dot
    }
  };
  public const string key_default = "default";
  public const string key_recover = "recover";
  public const string key_invincible = "invincible";
  private const string key_damage = "damage";
  private const string key_critDamage = "critDamage";
  private const string key_critDamage2 = "critDamage2";
  private const string key_critDamage3 = "critDamage3";
  private const string key_element1 = "element1";
  private const string key_element2 = "element2";
  private const string key_element3 = "element3";
  private const string key_element4 = "element4";
  private const string key_element5 = "element5";
  private const string key_element7 = "element7";
  public const string key_scoreNormal = "scoreNormal";
  public const string key_scoreCritical = "scoreCritical";
  public const string key_scoreWarning = "scoreWarning";
  private Camera UICamera;
  private System.Collections.Generic.Dictionary<string, TextDamageType> _keyToTextType = new System.Collections.Generic.Dictionary<string, TextDamageType>();
  private System.Collections.Generic.Dictionary<string, Queue<UITextDamage>> _pool;

  protected Canvas Canvas { get; set; }

  private void Init() => this._pool = IDictionaryPool<string, Queue<UITextDamage>>.Get();

  private void Initialize(TextDamageType text, string key)
  {
    this._pool.Add(text.keyType, new Queue<UITextDamage>());
    Queue<UITextDamage> container = this._pool[text.keyType];
    for (int index = 0; index < text.poolCount; ++index)
      this.NewUITextDamage(text, key, container);
    if (!(text.prefab.gameObject.scene == SceneManager.GetActiveScene()))
      return;
    text.prefab.gameObject.SetActive(false);
  }

  private void NewUITextDamage(TextDamageType text, string key, Queue<UITextDamage> container)
  {
    UITextDamage script = this.AllocateOneInstance(text);
    if ((UnityEngine.Object) script == (UnityEngine.Object) null)
      return;
    script.eventOnEnd += (Action<UITextDamage>) (a =>
    {
      container.Enqueue(script);
      UltimateTextDamageManager.GetInstance().Label_eventOnEnd(a);
    });
    key = key.Split('#', StringSplitOptions.None)[0];
    this.AddIcon(key, script);
    container.Enqueue(script);
  }

  private UITextDamage AllocateOneInstance(TextDamageType text)
  {
    if (text == null || (UnityEngine.Object) text.prefab == (UnityEngine.Object) null)
      return (UITextDamage) null;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(text.prefab.gameObject, this.Canvas.transform, true);
    gameObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    gameObject.transform.localScale = Vector3.one;
    UITextDamage component = gameObject.GetComponent<UITextDamage>();
    component.Canvas = this.Canvas;
    component.Cam = this.UICamera;
    gameObject.SetActive(true);
    gameObject.UICustomActive(false);
    return component;
  }

  private void AddIcon(string key, UITextDamage script)
  {
    if ((UnityEngine.Object) script == (UnityEngine.Object) null)
      return;
    Image icon = script.icon;
    if ((UnityEngine.Object) icon == (UnityEngine.Object) null)
      return;
    switch (key)
    {
      case "element1":
        icon.ElementTypeToSprite(ElementFlag.ELMT1);
        break;
      case "element2":
        icon.ElementTypeToSprite(ElementFlag.ELMT2);
        break;
      case "element3":
        icon.ElementTypeToSprite(ElementFlag.ELMT3);
        break;
      case "element4":
        icon.ElementTypeToSprite(ElementFlag.ELMT4);
        break;
      case "element5":
        icon.ElementTypeToSprite(ElementFlag.ELMT5);
        break;
      case "element7":
        icon.ElementTypeToSprite(ElementFlag.ELMT7);
        break;
    }
  }

  public void InitCamera(Camera camera) => this.UICamera = camera;

  public abstract void InitCanvas(Transform parent);

  public void InitTextDamageType(List<TextDamageType> textTypes)
  {
    this.Init();
    int count = textTypes.Count;
    for (int index = 0; index < count; ++index)
    {
      TextDamageType textType = textTypes[index];
      this.Initialize(textType, textType.keyType);
      this._keyToTextType.TryAdd(textType.keyType, textType);
    }
  }

  public UITextDamage ShowUIText(string text, Vector3 targetPos, string key = "default", float size = 1f)
  {
    UITextDamage availableText = this.GetAvailableText(key);
    availableText.Cam = this.UICamera;
    availableText.Show(text, targetPos, size);
    return availableText;
  }

  private UITextDamage GetAvailableText(string keyType)
  {
    Queue<UITextDamage> container;
    if (!this._pool.TryGetValue(keyType, out container))
    {
      Debug.LogError((object) $"Text Damage -> Cannot find keyType {keyType} on  manager ");
      return (UITextDamage) null;
    }
    TextDamageType text;
    if (container.Count == 0 && this._keyToTextType.TryGetValue(keyType, out text))
      this.NewUITextDamage(text, keyType, container);
    UITextDamage availableText = container.Dequeue();
    availableText.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    availableText.gameObject.transform.localScale = Vector3.one;
    return availableText;
  }

  public static string GetDamageTextKey(DamageProcessInfo damageProcessInfo)
  {
    string damageTextKey;
    if (damageProcessInfo.IsDot)
    {
      ElementFlag elementFlag = damageProcessInfo.elementInfo.Elements[0].ElementFlag;
      switch (elementFlag)
      {
        case ElementFlag.ELMT1:
          damageTextKey = "element1";
          break;
        case ElementFlag.ELMT2:
          damageTextKey = "element2";
          break;
        case ElementFlag.ELMT3:
          damageTextKey = "element3";
          break;
        case ElementFlag.ELMT4:
          damageTextKey = "element4";
          break;
        case ElementFlag.ELMT5:
          damageTextKey = "element5";
          break;
        case ElementFlag.ELMT7:
          damageTextKey = "element7";
          break;
        default:
          damageTextKey = "element2";
          LogManager.LogError($"Dot元素跳字：未实现元素类型: {elementFlag}");
          break;
      }
    }
    else
    {
      int critLevel = damageProcessInfo.criticalInfo.critLevel;
      if (critLevel < 3)
      {
        switch (critLevel)
        {
          case 0:
            damageTextKey = "damage";
            break;
          case 1:
            damageTextKey = "critDamage";
            break;
          case 2:
            damageTextKey = "critDamage2";
            break;
          default:
            damageTextKey = "critDamage";
            LogManager.LogError($"伤害跳字：未实现暴击等级: {critLevel}");
            break;
        }
      }
      else
        damageTextKey = "critDamage3";
    }
    return damageTextKey;
  }

  public enum CanvasType
  {
    Default,
    Crit,
    Dot,
  }
}
