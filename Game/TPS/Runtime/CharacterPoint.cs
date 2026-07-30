// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterPoint : BeObjectPoint
{
  public static readonly HashSet<string> HandPointNameHashSet = new HashSet<string>()
  {
    "GunParent1",
    "GunParent2",
    "FakeGunParent1",
    "FakeGunParent2"
  };
  public static readonly Dictionary<string, HandType> ReversedHandPointMapping = new Dictionary<string, HandType>()
  {
    {
      "GunParent1",
      HandType.Gun1
    },
    {
      "GunParent2",
      HandType.Gun2
    },
    {
      "FakeGunParent1",
      HandType.FakeGun1
    },
    {
      "FakeGunParent2",
      HandType.FakeGun2
    }
  };
  public static readonly Dictionary<int, TPSData.PointType> index2PointType = new Dictionary<int, TPSData.PointType>()
  {
    {
      0,
      TPSData.PointType.widgetItem1
    },
    {
      1,
      TPSData.PointType.widgetItem2
    },
    {
      2,
      TPSData.PointType.widgetItem3
    },
    {
      3,
      TPSData.PointType.widgetItem4
    },
    {
      4,
      TPSData.PointType.widgetItem5
    },
    {
      5,
      TPSData.PointType.widgetItem6
    },
    {
      6,
      TPSData.PointType.widgetItem7
    },
    {
      7,
      TPSData.PointType.widgetItem8
    },
    {
      8,
      TPSData.PointType.widgetItem9
    },
    {
      9,
      TPSData.PointType.widgetItem10
    }
  };
  private Dictionary<HandType, GameObject> _handGameObject;

  public override Dictionary<string, TPSData.PointType> PointMappingDic
  {
    get => ModelConfig.ReversedMapping;
  }

  public CharacterPoint(BeObject beObject)
    : base(beObject)
  {
    this._handGameObject = new Dictionary<HandType, GameObject>();
  }

  public override void OnDestroy()
  {
    if (this._handGameObject != null)
    {
      this._handGameObject.Clear();
      this._handGameObject = (Dictionary<HandType, GameObject>) null;
    }
    base.OnDestroy();
  }

  public override void FindPoint()
  {
    this.PointGameObject = new Dictionary<TPSData.PointType, GameObject>();
    Transform transform = this.gameObject.transform.Find("FixedChest");
    if ((Object) transform != (Object) null)
      this.PointGameObject.Add(TPSData.PointType.fixedChest, transform.gameObject);
    foreach (Transform componentsInChild in this.gameObject.transform.GetComponentsInChildren<Transform>())
    {
      string name = componentsInChild.gameObject.name;
      if (CharacterPoint.HandPointNameHashSet.Contains(name))
      {
        HandType key;
        if (CharacterPoint.ReversedHandPointMapping.TryGetValue(name, out key))
        {
          if (!this._handGameObject.ContainsKey(key))
            this._handGameObject.Add(key, componentsInChild.gameObject);
        }
        else
          continue;
      }
      TPSData.PointType key1;
      if (this.PointMappingHash.Contains(name) && this.PointMappingDic.TryGetValue(name, out key1) && !this.PointGameObject.ContainsKey(key1))
        this.PointGameObject.Add(key1, componentsInChild.gameObject);
    }
    GameObject gameObject1;
    if (!((Object) transform == (Object) null) || !this.PointGameObject.TryGetValue(TPSData.PointType.chest, out gameObject1))
      return;
    GameObject gameObject2 = new GameObject();
    gameObject2.name = "FixedChest";
    gameObject2.transform.SetParent(this.transform);
    gameObject2.transform.position = gameObject1.transform.position;
    gameObject2.transform.localRotation = new Quaternion(0.0f, 0.0f, 0.0f, 1f);
    this.PointGameObject.Add(TPSData.PointType.fixedChest, gameObject2);
  }

  public void InitWidgetItems(CharacterAsset _assetConfig)
  {
    if (_assetConfig.WidgetItems == null)
      return;
    for (int key = 0; key < _assetConfig.WidgetItems.Length; ++key)
    {
      WidgetItem widgetItem = _assetConfig.WidgetItems[key];
      TPSData.PointType pointType;
      if (widgetItem != null && CharacterPoint.index2PointType.TryGetValue(key, out pointType))
      {
        Transform transform = this.transform.Find(pointType.ToString());
        if ((Object) transform == (Object) null)
        {
          GameObject gameObject = new GameObject();
          gameObject.transform.SetParent(this.transform);
          gameObject.transform.localPosition = widgetItem.Position;
          gameObject.transform.localEulerAngles = widgetItem.Rotation;
          gameObject.transform.localScale = widgetItem.Scale;
          gameObject.name = pointType.ToString();
          this.SetPointObj(pointType, gameObject);
          this.PointGameObject[pointType] = gameObject;
        }
        else
        {
          transform.transform.localPosition = widgetItem.Position;
          transform.transform.localEulerAngles = widgetItem.Rotation;
          transform.transform.localScale = widgetItem.Scale;
          if (this.PointGameObject.ContainsKey(pointType))
            this.PointGameObject[pointType] = transform.gameObject;
          else
            this.PointGameObject.Add(pointType, transform.gameObject);
        }
      }
    }
  }
}
