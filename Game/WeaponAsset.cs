// Decompiled with JetBrains decompiler
// Type: WeaponAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Component;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
[Serializable]
public class WeaponAsset : SerializedScriptableObject
{
  [HideInInspector]
  public int id;
  public SingleWeaponAssetInGame gunInGame;
  public float crossHairOrinRadius = 15f;
  public float crossHairMinRadius = 5f;
  public float crossHairMaxRadius = 25f;
  public float aimOrinRadius = 15f;
  public float crossHairOrinRadius2 = 15f;
  public float crossHairMinRadius2 = 5f;
  public float crossHairMaxRadius2 = 25f;
  public float aimOrinRadius2 = 15f;
  public float focusStateRate = 0.7f;
  public float focusStateRecoilRate = 0.7f;
  public int cameraShakeID;
  public AimAssistData aimAssistData;
  public Dictionary<int, int> commonEntityDic;
  public Dictionary<int, int> entityDic;
  public Dictionary<int, int> resDic;
  public int[] surfaceIDArray;
  public Dictionary<int, int> dbuffDic;
  public bool isCreateNew = true;
  public int weaponStateUIID;
  public IEditorControlChildBase[] weaponStateControlArray;
  public IAimAreaType aimAreaType = (IAimAreaType) new AimAreaRayType();
  public ReloadType weaponReloadType;
  public List<ShowWeaponEffectConf> showEffects;
  public bool overrideFocusCamera;
  public FocusCameraWeaponData[] focusCameraWeaponData;
  public bool focusStateNoIK;
  public bool notReloadingVoice;
}
