// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Event.EnterActiveGameObjectsTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Event;

public class EnterActiveGameObjectsTrigger : MonoBehaviour
{
  [SerializeField]
  private List<GameObject> _gameObjects;
  private bool _hasTriggered;

  public void OnTriggerEnter(Collider other)
  {
    if (this._hasTriggered || this._gameObjects == null)
      return;
    HurtBox component = other.GetComponent<HurtBox>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null || !(component.TryGetOwnerBeObject()?.beUnit is CharacterUnit))
      return;
    foreach (GameObject gameObject in this._gameObjects.Where<GameObject>((Func<GameObject, bool>) (go => (bool) (UnityEngine.Object) go)))
      gameObject.SetActive(true);
  }
}
