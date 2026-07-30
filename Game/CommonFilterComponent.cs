// Decompiled with JetBrains decompiler
// Type: CommonFilterComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonFilterComponent : CommonComponentBase
{
  public CommonFilterComponent.IFitterInterface FitterFunc;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonFilterComponent));

  public override void OnAwake(int uid) => this.FitterFunc?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonFilterComponent commonFilterComponent = ReferencePool.Acquire<CommonFilterComponent>();
    commonFilterComponent.FitterFunc = this.FitterFunc?.Copy();
    return (IComponent) commonFilterComponent;
  }

  public override void Clear()
  {
    CommonFilterComponent.IFitterInterface fitterFunc = this.FitterFunc;
    if (fitterFunc == null)
      return;
    ((IReference) fitterFunc).Release();
  }

  public override bool OnEnter()
  {
    using (CommonFilterComponent.s_PreparePerfMarker.Auto())
      this.FitterFunc?.Fitter();
    return base.OnEnter();
  }

  public interface IFitterInterface : 
    IDynamicParams<CommonFilterComponent.IFitterInterface>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IFitterInterface>,
    IReference,
    IDynamicEditorInit
  {
    void Fitter();
  }

  public interface IBeUnitSort : 
    IDynamicParams<CommonFilterComponent.IBeUnitSort>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IBeUnitSort>,
    IReference,
    IDynamicEditorInit,
    IComparer<BeUnit>
  {
  }

  public class BeUnitSortFitter : 
    CommonFilterComponent.IFitterInterface,
    IDynamicParams<CommonFilterComponent.IFitterInterface>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IFitterInterface>,
    IReference,
    IDynamicEditorInit
  {
    public ICommonBeUnitList input;
    public IBeUnitPredict[] m_Filters;
    public CommonFilterComponent.IOutParams R_Out;
    public CommonFilterComponent.IBeUnitSort SortFunc;
    public SharedPInt LimitCount;
    public SharedPBool hasFilterUnit;

    public void Fitter()
    {
      List<BeUnit> list = IPool<BeUnit>.Get();
      ICommonBeUnitList input = this.input;
      if ((input != null ? (input.Invoke(ref list) ? 1 : 0) : 0) != 0)
      {
        List<BeUnit> beUnitList = IPool<BeUnit>.Get();
        if (list != null)
          list.Filter(this.m_Filters, beUnitList);
        if (beUnitList != null)
        {
          if (this.SortFunc != null)
            beUnitList.Sort((IComparer<BeUnit>) this.SortFunc);
          if (this.LimitCount != null)
          {
            List<BeUnit> beUnits = IPool<BeUnit>.Get();
            int num = math.min(this.LimitCount.Value, beUnitList.Count);
            for (int index = 0; index < num; ++index)
              beUnits.Add(beUnitList[index]);
            this.hasFilterUnit?.SetValue(!LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) beUnits));
            this.R_Out?.SetValue(beUnits);
            if (!(this.R_Out is CommonFilterComponent.OutBeUnitList))
              IPool<BeUnit>.Release(beUnitList);
          }
          else
          {
            this.hasFilterUnit?.SetValue(!LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) beUnitList));
            this.R_Out?.SetValue(beUnitList);
            if (!(this.R_Out is CommonFilterComponent.OutBeUnitList))
              IPool<BeUnit>.Release(beUnitList);
          }
        }
      }
      IPool<BeUnit>.Release(list);
    }

    public void SafeSetReferenceID(int uid)
    {
      this.input?.SafeSetReferenceID(uid);
      IBeUnitPredict[] filters = this.m_Filters;
      if (filters != null)
        filters.SafeSetReferenceID(uid);
      this.R_Out?.SafeSetReferenceID(uid);
      this.hasFilterUnit?.SafeSetReferenceID(uid);
      this.SortFunc?.SafeSetReferenceID(uid);
      this.LimitCount?.SafeSetReferenceID(uid);
    }

    public CommonFilterComponent.IFitterInterface Copy()
    {
      CommonFilterComponent.BeUnitSortFitter beUnitSortFitter = ReferencePool.Acquire<CommonFilterComponent.BeUnitSortFitter>();
      beUnitSortFitter.input = this.input?.Copy();
      IBeUnitPredict[] filters = this.m_Filters;
      beUnitSortFitter.m_Filters = filters != null ? filters.Copy() : (IBeUnitPredict[]) null;
      beUnitSortFitter.R_Out = this.R_Out?.Copy();
      beUnitSortFitter.hasFilterUnit = this.hasFilterUnit?.Copy();
      beUnitSortFitter.SortFunc = this.SortFunc?.Copy();
      beUnitSortFitter.LimitCount = this.LimitCount?.Copy();
      return (CommonFilterComponent.IFitterInterface) beUnitSortFitter;
    }

    public void Clear()
    {
      ICommonBeUnitList input = this.input;
      if (input != null)
        ((IReference) input).Release();
      IBeUnitPredict[] filters = this.m_Filters;
      if (filters != null)
        filters.Release();
      CommonFilterComponent.IOutParams rOut = this.R_Out;
      if (rOut != null)
        ((IReference) rOut).Release();
      SharedPBool hasFilterUnit = this.hasFilterUnit;
      if (hasFilterUnit != null)
        ((IReference) hasFilterUnit).Release();
      CommonFilterComponent.IBeUnitSort sortFunc = this.SortFunc;
      if (sortFunc != null)
        ((IReference) sortFunc).Release();
      SharedPInt limitCount = this.LimitCount;
      if (limitCount == null)
        return;
      ((IReference) limitCount).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class BeUnitFitter : 
    CommonFilterComponent.IFitterInterface,
    IDynamicParams<CommonFilterComponent.IFitterInterface>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IFitterInterface>,
    IReference,
    IDynamicEditorInit
  {
    public ICommonBeUnitList input;
    public IBeUnitPredict[] m_Filters;
    public CommonFilterComponent.IOutParams R_Out;
    public SharedPBool hasFilterUnit;

    public void Fitter()
    {
      this.hasFilterUnit?.SetValue(false);
      List<BeUnit> list = IPool<BeUnit>.Get();
      ICommonBeUnitList input = this.input;
      if ((input != null ? (input.Invoke(ref list) ? 1 : 0) : 0) != 0)
      {
        List<BeUnit> beUnitList = IPool<BeUnit>.Get();
        if (list != null)
          list.Filter(this.m_Filters, beUnitList);
        bool flag = !LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) beUnitList);
        this.hasFilterUnit?.SetValue(flag);
        if (flag)
        {
          this.R_Out?.SetValue(beUnitList);
          if (!(this.R_Out is CommonFilterComponent.OutBeUnitList))
            IPool<BeUnit>.Release(beUnitList);
        }
        else
        {
          this.R_Out?.SetValue(beUnitList);
          IPool<BeUnit>.Release(beUnitList);
        }
      }
      else
      {
        this.hasFilterUnit?.SetValue(false);
        this.R_Out?.SetValue(list);
      }
      IPool<BeUnit>.Release(list);
    }

    public void SafeSetReferenceID(int uid)
    {
      this.input?.SafeSetReferenceID(uid);
      IBeUnitPredict[] filters = this.m_Filters;
      if (filters != null)
        filters.SafeSetReferenceID(uid);
      this.R_Out?.SafeSetReferenceID(uid);
      this.hasFilterUnit?.SafeSetReferenceID(uid);
    }

    public CommonFilterComponent.IFitterInterface Copy()
    {
      CommonFilterComponent.BeUnitFitter beUnitFitter = ReferencePool.Acquire<CommonFilterComponent.BeUnitFitter>();
      beUnitFitter.input = this.input?.Copy();
      IBeUnitPredict[] filters = this.m_Filters;
      beUnitFitter.m_Filters = filters != null ? filters.Copy() : (IBeUnitPredict[]) null;
      beUnitFitter.R_Out = this.R_Out?.Copy();
      beUnitFitter.hasFilterUnit = this.hasFilterUnit?.Copy();
      return (CommonFilterComponent.IFitterInterface) beUnitFitter;
    }

    public void Clear()
    {
      ICommonBeUnitList input = this.input;
      if (input != null)
        ((IReference) input).Release();
      IBeUnitPredict[] filters = this.m_Filters;
      if (filters != null)
        filters.Release();
      CommonFilterComponent.IOutParams rOut = this.R_Out;
      if (rOut != null)
        ((IReference) rOut).Release();
      SharedPBool hasFilterUnit = this.hasFilterUnit;
      if (hasFilterUnit == null)
        return;
      ((IReference) hasFilterUnit).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class GameObjectFitter : 
    CommonFilterComponent.IFitterInterface,
    IDynamicParams<CommonFilterComponent.IFitterInterface>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IFitterInterface>,
    IReference,
    IDynamicEditorInit
  {
    public ICommonGameObjectList input;
    public IGameObjectPredict[] m_Filters;
    public CommonFilterComponent.IOutParams R_Out;
    public SharedPBool hasFilterUnit;

    public void Fitter()
    {
      List<GameObject> list = IPool<GameObject>.Get();
      ICommonGameObjectList input = this.input;
      if ((input != null ? (input.Invoke(ref list) ? 1 : 0) : 0) != 0)
      {
        List<GameObject> gameObjectList = IPool<GameObject>.Get();
        list.Filter(this.m_Filters, gameObjectList);
        this.hasFilterUnit?.SetValue(!LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) gameObjectList));
        this.R_Out?.SetValue(gameObjectList);
      }
      else
      {
        this.hasFilterUnit?.SetValue(false);
        this.R_Out?.SetValue(list);
      }
      IPool<GameObject>.Release(list);
    }

    public void SafeSetReferenceID(int uid)
    {
      this.input?.SafeSetReferenceID(uid);
      IGameObjectPredict[] filters = this.m_Filters;
      if (filters != null)
        filters.SafeSetReferenceID(uid);
      this.R_Out?.SafeSetReferenceID(uid);
      this.hasFilterUnit?.SafeSetReferenceID(uid);
    }

    public CommonFilterComponent.IFitterInterface Copy()
    {
      CommonFilterComponent.GameObjectFitter gameObjectFitter = ReferencePool.Acquire<CommonFilterComponent.GameObjectFitter>();
      gameObjectFitter.input = this.input?.Copy();
      IGameObjectPredict[] filters = this.m_Filters;
      gameObjectFitter.m_Filters = filters != null ? filters.Copy() : (IGameObjectPredict[]) null;
      gameObjectFitter.R_Out = this.R_Out?.Copy();
      gameObjectFitter.hasFilterUnit = this.hasFilterUnit?.Copy();
      return (CommonFilterComponent.IFitterInterface) gameObjectFitter;
    }

    public void Clear()
    {
      ICommonGameObjectList input = this.input;
      if (input != null)
        ((IReference) input).Release();
      IGameObjectPredict[] filters = this.m_Filters;
      if (filters != null)
        filters.Release();
      CommonFilterComponent.IOutParams rOut = this.R_Out;
      if (rOut != null)
        ((IReference) rOut).Release();
      SharedPBool hasFilterUnit = this.hasFilterUnit;
      if (hasFilterUnit == null)
        return;
      ((IReference) hasFilterUnit).Release();
    }

    public void EditorInit()
    {
    }
  }

  public interface IOutParams : 
    IDynamicParams<CommonFilterComponent.IOutParams>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IOutParams>,
    IReference,
    IDynamicEditorInit
  {
    void SetValue(List<BeUnit> beUnits);

    void SetValue(List<GameObject> gameObjects);
  }

  public class OutBeUnit : 
    CommonFilterComponent.IOutParams,
    IDynamicParams<CommonFilterComponent.IOutParams>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IOutParams>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnit R_Return;

    public void SafeSetReferenceID(int uid) => this.R_Return?.SafeSetReferenceID(uid);

    public CommonFilterComponent.IOutParams Copy()
    {
      CommonFilterComponent.OutBeUnit outBeUnit = ReferencePool.Acquire<CommonFilterComponent.OutBeUnit>();
      outBeUnit.R_Return = this.R_Return?.Copy();
      return (CommonFilterComponent.IOutParams) outBeUnit;
    }

    public void Clear()
    {
      SharedPBeUnit rReturn = this.R_Return;
      if (rReturn == null)
        return;
      ((IReference) rReturn).Release();
    }

    public void SetValue(List<BeUnit> beUnits)
    {
      if (beUnits == null || beUnits.Count == 0)
        this.R_Return?.SetValue((BeUnit) null);
      else
        this.R_Return?.SetValue(beUnits[0]);
    }

    public void SetValue(List<GameObject> gameObjects)
    {
      if (gameObjects == null || gameObjects.Count == 0)
        this.R_Return?.SetValue((BeUnit) null);
      else
        this.R_Return?.SetValue(gameObjects[0].TryGetBeUnit());
    }

    public void EditorInit()
    {
    }
  }

  public class OutBeUnitList : 
    CommonFilterComponent.IOutParams,
    IDynamicParams<CommonFilterComponent.IOutParams>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IOutParams>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnitList R_Return;

    public void SafeSetReferenceID(int uid) => this.R_Return?.SafeSetReferenceID(uid);

    public CommonFilterComponent.IOutParams Copy()
    {
      CommonFilterComponent.OutBeUnitList outBeUnitList = ReferencePool.Acquire<CommonFilterComponent.OutBeUnitList>();
      outBeUnitList.R_Return = this.R_Return?.Copy();
      return (CommonFilterComponent.IOutParams) outBeUnitList;
    }

    public void Clear()
    {
      SharedPBeUnitList rReturn = this.R_Return;
      if (rReturn == null)
        return;
      ((IReference) rReturn).Release();
    }

    public void SetValue(List<BeUnit> beUnits)
    {
      if (beUnits == null || beUnits.Count == 0)
        this.R_Return?.SetValue((List<BeUnit>) null);
      else
        this.R_Return?.SetValue(beUnits);
    }

    public void SetValue(List<GameObject> gameObjects)
    {
      if (gameObjects == null || gameObjects.Count == 0)
      {
        this.R_Return?.SetValue((List<BeUnit>) null);
      }
      else
      {
        List<BeUnit> beUnitList = new List<BeUnit>();
        foreach (GameObject gameObject in gameObjects)
        {
          BeUnit beUnit = gameObject.TryGetBeUnit();
          if (beUnit != null)
            beUnitList.Add(beUnit);
        }
        this.R_Return?.SetValue(beUnitList);
      }
    }

    public void EditorInit()
    {
    }
  }

  public class OutGameObject : 
    CommonFilterComponent.IOutParams,
    IDynamicParams<CommonFilterComponent.IOutParams>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IOutParams>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPGameObject R_Return;

    public void SafeSetReferenceID(int uid) => this.R_Return?.SafeSetReferenceID(uid);

    public CommonFilterComponent.IOutParams Copy()
    {
      CommonFilterComponent.OutGameObject outGameObject = ReferencePool.Acquire<CommonFilterComponent.OutGameObject>();
      outGameObject.R_Return = this.R_Return?.Copy();
      return (CommonFilterComponent.IOutParams) outGameObject;
    }

    public void Clear()
    {
      SharedPGameObject rReturn = this.R_Return;
      if (rReturn == null)
        return;
      ((IReference) rReturn).Release();
    }

    public void SetValue(List<BeUnit> beUnits)
    {
      if (beUnits == null || beUnits.Count == 0)
      {
        this.R_Return?.SetValue((GameObject) null);
      }
      else
      {
        BeUnit beUnit = beUnits[0];
        if (beUnit == null)
          this.R_Return?.SetValue((GameObject) null);
        else
          this.R_Return?.SetValue(beUnit.beObject.gameObject);
      }
    }

    public void SetValue(List<GameObject> gameObjects)
    {
      if (gameObjects == null || gameObjects.Count == 0)
        this.R_Return?.SetValue((GameObject) null);
      else
        this.R_Return?.SetValue(gameObjects[0]);
    }

    public void EditorInit()
    {
    }
  }

  public class OutGameObjectList : 
    CommonFilterComponent.IOutParams,
    IDynamicParams<CommonFilterComponent.IOutParams>,
    IDynamicReference,
    IDynamicCopy<CommonFilterComponent.IOutParams>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPGameObjectList R_Return;

    public void SafeSetReferenceID(int uid) => this.R_Return?.SafeSetReferenceID(uid);

    public CommonFilterComponent.IOutParams Copy()
    {
      CommonFilterComponent.OutGameObjectList outGameObjectList = ReferencePool.Acquire<CommonFilterComponent.OutGameObjectList>();
      outGameObjectList.R_Return = this.R_Return?.Copy();
      return (CommonFilterComponent.IOutParams) outGameObjectList;
    }

    public void Clear()
    {
      SharedPGameObjectList rReturn = this.R_Return;
      if (rReturn == null)
        return;
      ((IReference) rReturn).Release();
    }

    public void SetValue(List<BeUnit> beUnits)
    {
      if (beUnits == null || beUnits.Count == 0)
      {
        this.R_Return?.SetValue((List<GameObject>) null);
      }
      else
      {
        List<GameObject> gameObjectList = new List<GameObject>();
        foreach (BeUnit beUnit in beUnits)
        {
          if (beUnit != null && !((Object) beUnit.beObject == (Object) null))
          {
            GameObject gameObject = beUnit.beObject.gameObject;
            gameObjectList.Add(gameObject);
          }
        }
        this.R_Return?.SetValue(gameObjectList);
      }
    }

    public void SetValue(List<GameObject> gameObjects)
    {
      if (gameObjects == null || gameObjects.Count == 0)
        this.R_Return?.SetValue((List<GameObject>) null);
      else
        this.R_Return?.SetValue(gameObjects);
    }

    public void EditorInit()
    {
    }
  }
}
