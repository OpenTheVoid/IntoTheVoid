// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MiniMapIconGroupBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public abstract class MiniMapIconGroupBase
{
  protected Dictionary<int, IconObject> iconDic;
  public Transform root;
  public Transform iconContent;
  public float maxWidth;
  public float maxHeight;
  protected Vector3 _cachedCharacterPos;
  protected float _monsterRadarRange;
  protected float _dropsRadarRange;

  public virtual void Init() => this.iconDic = new Dictionary<int, IconObject>();

  public virtual void UnInit()
  {
    if (this.iconDic == null)
      return;
    foreach (KeyValuePair<int, IconObject> keyValuePair in this.iconDic)
    {
      int num;
      IconObject iconObject;
      keyValuePair.Deconstruct(out num, out iconObject);
      IconObject reference = iconObject;
      if (reference != null)
        ((IReference) reference).Release();
    }
    this.iconDic.Clear();
    this.iconDic = (Dictionary<int, IconObject>) null;
  }

  public virtual void Clean()
  {
    if (this.iconDic == null)
      return;
    foreach (KeyValuePair<int, IconObject> keyValuePair in this.iconDic)
    {
      int num;
      IconObject iconObject;
      keyValuePair.Deconstruct(out num, out iconObject);
      IconObject reference = iconObject;
      if (reference != null)
        ((IReference) reference).Release();
    }
    this.iconDic.Clear();
  }

  public void ResetSize()
  {
    if (this.iconDic == null)
      return;
    foreach (KeyValuePair<int, IconObject> keyValuePair in this.iconDic)
    {
      int num;
      IconObject iconObject;
      keyValuePair.Deconstruct(out num, out iconObject);
      iconObject?.ResetSize();
    }
  }

  public abstract int UpdateIcons(float scale, int count, Vector2 yRange);

  protected abstract bool ShowCond(BeUnit beUnit, Vector2 yRange);

  protected bool CacheCharacter()
  {
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    if (character == null || character.Invalid() || (Object) character.beObject == (Object) null)
      return false;
    this._cachedCharacterPos = character.beObject.transform.position;
    this._monsterRadarRange = character.GetAttrValue(AttributeType.MonsterRadarRange, AttributeStateType.Final, false);
    this._dropsRadarRange = character.GetAttrValue(AttributeType.DropsRadarRange, AttributeStateType.Final, false);
    return true;
  }
}
