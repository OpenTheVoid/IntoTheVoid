// Decompiled with JetBrains decompiler
// Type: AlliedPetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class AlliedPetComponent : IAlliedComponent
{
  private PetUnit petUnit;
  private BeObject petObject;
  private bool hadInit;

  public void Init(AlliedUnit alliedUnit)
  {
    if (this.hadInit)
      return;
    this.petUnit = (PetUnit) alliedUnit;
    this.petObject = (BeObject) this.petUnit?.beObject;
  }

  public void LoadEntity()
  {
    this.petUnit.beObject.transform.localScale = Vector3.one * this.petUnit.Scale;
    UniRx.Async.UniTaskExtensions.Forget(Singleton<CharacterManager>.instance.ChangePetAppearanceArray(this.petUnit.beObject.transform, this.petUnit.PetID, this.petUnit.OtherPetAppearanceSht.Select<PetAppearanceSht, int>((Func<PetAppearanceSht, int>) (x => x.ID)).ToList<int>(), new Action<List<Transform>>(this.PetAppearanceLoadCallBack)));
    UniRx.Async.UniTaskExtensions.Forget(Singleton<CharacterManager>.instance.SetPetLightEffect(this.petUnit.beObject.transform, this.petUnit.Light, new Action<Transform>(this.PetLightLoadCallBack)));
  }

  private void PetAppearanceLoadCallBack(List<Transform> transforms)
  {
    PetUnit petUnit = this.petUnit;
    bool flag = petUnit == null || petUnit.Invalid();
    if (!LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) transforms) & flag)
    {
      foreach (Transform transform in transforms)
        Singleton<CharacterManager>.instance.RecycleSinglePetAppearance(transform);
      transforms.Clear();
    }
    else
    {
      if (flag)
        return;
      Singleton<CharacterManager>.instance.SetPetColor(this.petUnit.beObject.transform, this.petUnit.ColorIndex, this.petUnit.Light);
    }
  }

  private void PetLightLoadCallBack(Transform transforms)
  {
    if (!(bool) (UnityEngine.Object) transforms)
      return;
    PetUnit petUnit = this.petUnit;
    if ((petUnit != null ? (petUnit.Invalid() ? 1 : 0) : 1) == 0)
      return;
    Singleton<CharacterManager>.instance.RecycleLightObj(transforms);
  }

  public void RecycleEntity()
  {
    BeObject beObject1;
    if (!(bool) (UnityEngine.Object) this.petObject)
    {
      PetUnit petUnit = this.petUnit;
      beObject1 = petUnit != null ? (BeObject) petUnit.beObject : (BeObject) null;
    }
    else
      beObject1 = this.petObject;
    BeObject beObject2 = beObject1;
    if (!(bool) (UnityEngine.Object) beObject2)
      return;
    Singleton<CharacterManager>.instance.RecycleShowPetAppearance(beObject2.transform);
  }

  public void Dispose()
  {
    this.RecycleEntity();
    this.petUnit = (PetUnit) null;
    this.hadInit = false;
  }
}
