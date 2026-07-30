// Decompiled with JetBrains decompiler
// Type: CommonSharedPFloatArrayCal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using Unity.Profiling;

#nullable disable
public class CommonSharedPFloatArrayCal : CommonComponentBase
{
  public CommonSharedPFloatCalComponent[] CommonSharedPFloatCalComponentArray;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonSharedPFloatArrayCal));

  public override void EditorInit()
  {
    this.CommonSharedPFloatCalComponentArray = new CommonSharedPFloatCalComponent[0];
  }

  public override void OnAwake(int uid)
  {
    if (this.CommonSharedPFloatCalComponentArray == null)
      return;
    foreach (CommonSharedPFloatCalComponent pfloatCalComponent in this.CommonSharedPFloatCalComponentArray)
    {
      pfloatCalComponent.UID = uid;
      pfloatCalComponent.OwnerExcelID = this.OwnerExcelID;
      pfloatCalComponent.Type = this.Type;
      pfloatCalComponent.OnAwake(uid);
    }
  }

  public override IComponent Copy()
  {
    CommonSharedPFloatArrayCal sharedPfloatArrayCal = ReferencePool.Acquire<CommonSharedPFloatArrayCal>();
    if (this.CommonSharedPFloatCalComponentArray != null)
    {
      sharedPfloatArrayCal.CommonSharedPFloatCalComponentArray = new CommonSharedPFloatCalComponent[this.CommonSharedPFloatCalComponentArray.Length];
      for (int index = 0; index < this.CommonSharedPFloatCalComponentArray.Length; ++index)
        sharedPfloatArrayCal.CommonSharedPFloatCalComponentArray[index] = (CommonSharedPFloatCalComponent) this.CommonSharedPFloatCalComponentArray[index]?.Copy();
    }
    return (IComponent) sharedPfloatArrayCal;
  }

  public override void Clear()
  {
    if (this.CommonSharedPFloatCalComponentArray == null)
      return;
    foreach (CommonSharedPFloatCalComponent pfloatCalComponent in this.CommonSharedPFloatCalComponentArray)
      pfloatCalComponent?.Clear();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    using (CommonSharedPFloatArrayCal.s_PreparePerfMarker.Auto())
    {
      if (this.CommonSharedPFloatCalComponentArray == null)
        return;
      for (int index = 0; index < this.CommonSharedPFloatCalComponentArray.Length; ++index)
        this.CommonSharedPFloatCalComponentArray[index]?.OnEnter(context);
    }
  }

  public override bool OnEnter()
  {
    using (CommonSharedPFloatArrayCal.s_PreparePerfMarker.Auto())
    {
      if (this.CommonSharedPFloatCalComponentArray != null)
      {
        for (int index = 0; index < this.CommonSharedPFloatCalComponentArray.Length; ++index)
          this.CommonSharedPFloatCalComponentArray[index]?.OnEnter();
      }
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.CommonSharedPFloatCalComponentArray != null)
    {
      for (int index = 0; index < this.CommonSharedPFloatCalComponentArray.Length; ++index)
        this.CommonSharedPFloatCalComponentArray[index]?.OnExit();
    }
    return true;
  }
}
