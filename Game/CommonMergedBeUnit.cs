// Decompiled with JetBrains decompiler
// Type: CommonMergedBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonMergedBeUnit : CommonComponentBase
{
  public CommonMergedBeUnit.IBeUnitGroup[] FromArray;
  public SharedPBeUnitList ToList;

  public override void OnAwake(int uid)
  {
    CommonMergedBeUnit.IBeUnitGroup[] fromArray = this.FromArray;
    if (fromArray != null)
      fromArray.SafeSetReferenceID(uid);
    this.ToList?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonMergedBeUnit commonMergedBeUnit = ReferencePool.Acquire<CommonMergedBeUnit>();
    CommonMergedBeUnit.IBeUnitGroup[] fromArray = this.FromArray;
    commonMergedBeUnit.FromArray = fromArray != null ? fromArray.Copy() : (CommonMergedBeUnit.IBeUnitGroup[]) null;
    commonMergedBeUnit.ToList = this.ToList?.Copy();
    return (IComponent) commonMergedBeUnit;
  }

  public override void Clear()
  {
    CommonMergedBeUnit.IBeUnitGroup[] fromArray = this.FromArray;
    if (fromArray != null)
      fromArray.Release();
    SharedPBeUnitList toList = this.ToList;
    if (toList == null)
      return;
    ((IReference) toList).Release();
  }

  public override bool OnEnter()
  {
    if (this.FromArray == null)
    {
      LogManager.LogError("FromArray == null");
      return false;
    }
    if (this.ToList == null)
    {
      LogManager.LogError("ToList == null");
      return false;
    }
    this.ToList?.SetValue(this.FromArray.ToList());
    return true;
  }

  public override bool OnExit() => true;

  public interface IBeUnitGroup : 
    IDynamicParams<CommonMergedBeUnit.IBeUnitGroup>,
    IDynamicReference,
    IDynamicCopy<CommonMergedBeUnit.IBeUnitGroup>,
    IReference,
    IDynamicEditorInit
  {
    List<BeUnit> GetBeUnit();
  }

  public class SingleBeUnit : 
    CommonMergedBeUnit.IBeUnitGroup,
    IDynamicParams<CommonMergedBeUnit.IBeUnitGroup>,
    IDynamicReference,
    IDynamicCopy<CommonMergedBeUnit.IBeUnitGroup>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnit BeUnit;

    public void SafeSetReferenceID(int uid) => this.BeUnit?.SafeSetReferenceID(uid);

    public CommonMergedBeUnit.IBeUnitGroup Copy()
    {
      CommonMergedBeUnit.SingleBeUnit singleBeUnit = ReferencePool.Acquire<CommonMergedBeUnit.SingleBeUnit>();
      singleBeUnit.BeUnit = this.BeUnit?.Copy();
      return (CommonMergedBeUnit.IBeUnitGroup) singleBeUnit;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit == null)
        return;
      ((IReference) beUnit).Release();
    }

    public List<BeUnit> GetBeUnit()
    {
      return new List<BeUnit>() { this.BeUnit.Value };
    }

    public void EditorInit()
    {
    }
  }

  public class BeUnitList : 
    CommonMergedBeUnit.IBeUnitGroup,
    IDynamicParams<CommonMergedBeUnit.IBeUnitGroup>,
    IDynamicReference,
    IDynamicCopy<CommonMergedBeUnit.IBeUnitGroup>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnitList BeUnits;

    public void SafeSetReferenceID(int uid) => this.BeUnits?.SafeSetReferenceID(uid);

    public CommonMergedBeUnit.IBeUnitGroup Copy()
    {
      CommonMergedBeUnit.BeUnitList beUnitList = ReferencePool.Acquire<CommonMergedBeUnit.BeUnitList>();
      beUnitList.BeUnits = this.BeUnits?.Copy();
      return (CommonMergedBeUnit.IBeUnitGroup) beUnitList;
    }

    public void Clear()
    {
      SharedPBeUnitList beUnits = this.BeUnits;
      if (beUnits == null)
        return;
      ((IReference) beUnits).Release();
    }

    public List<BeUnit> GetBeUnit() => this.BeUnits.Value;
    public void EditorInit()
    {
    }
  }
}
