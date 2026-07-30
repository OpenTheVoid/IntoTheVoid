// Decompiled with JetBrains decompiler
// Type: CommonRandomNumberComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using Unity.Profiling;

#nullable disable
public class CommonRandomNumberComponent : CommonComponentBase
{
  public CommonRandomNumberComponent.NumberType m_NumberType;
  public SharedPFloat m_Max;
  public SharedPFloat m_Min;
  public SharedPInt R_RnadInt;
  public SharedPFloat R_RandFloat;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonRandomNumberComponent));

  public override void EditorInit()
  {
    this.m_Max = SharedPFloat.Acquire();
    this.m_Min = SharedPFloat.Acquire();
    this.R_RnadInt = SharedPInt.Acquire();
    this.R_RandFloat = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_Max?.SafeSetReferenceID(uid);
    this.m_Min?.SafeSetReferenceID(uid);
    this.R_RnadInt?.SafeSetReferenceID(uid);
    this.R_RandFloat?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRandomNumberComponent randomNumberComponent = ReferencePool.Acquire<CommonRandomNumberComponent>();
    randomNumberComponent.m_NumberType = this.m_NumberType;
    randomNumberComponent.m_Max = this.m_Max?.Copy();
    randomNumberComponent.m_Min = this.m_Min?.Copy();
    randomNumberComponent.R_RnadInt = this.R_RnadInt?.Copy();
    randomNumberComponent.R_RandFloat = this.R_RandFloat?.Copy();
    return (IComponent) randomNumberComponent;
  }

  public override void Clear()
  {
    SharedPFloat max = this.m_Max;
    if (max != null)
      ((IReference) max).Release();
    SharedPFloat min = this.m_Min;
    if (min != null)
      ((IReference) min).Release();
    SharedPInt rRnadInt = this.R_RnadInt;
    if (rRnadInt != null)
      ((IReference) rRnadInt).Release();
    SharedPFloat rRandFloat = this.R_RandFloat;
    if (rRandFloat == null)
      return;
    ((IReference) rRandFloat).Release();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    using (CommonRandomNumberComponent.s_PreparePerfMarker.Auto())
    {
      int uid = context.UID;
      switch (this.m_NumberType)
      {
        case CommonRandomNumberComponent.NumberType.整数:
          int num1 = UnityEngine.Random.Range((int) this.m_Min.GetValue(uid), (int) this.m_Max.GetValue(uid));
          this.R_RnadInt?.SetValue(uid, num1);
          break;
        case CommonRandomNumberComponent.NumberType.浮点数:
          float num2 = UnityEngine.Random.Range(this.m_Min.GetValue(uid), this.m_Max.GetValue(uid));
          this.R_RandFloat?.SetValue(uid, num2);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  public override bool OnEnter()
  {
    using (CommonRandomNumberComponent.s_PreparePerfMarker.Auto())
    {
      switch (this.m_NumberType)
      {
        case CommonRandomNumberComponent.NumberType.整数:
          int num1 = UnityEngine.Random.Range((int) this.m_Min.Value, (int) this.m_Max.Value);
          SharedPInt rRnadInt = this.R_RnadInt;
          if (rRnadInt != null)
          {
            rRnadInt.SetValue(num1);
            break;
          }
          break;
        case CommonRandomNumberComponent.NumberType.浮点数:
          float num2 = UnityEngine.Random.Range(this.m_Min.Value, this.m_Max.Value);
          SharedPFloat rRandFloat = this.R_RandFloat;
          if (rRandFloat != null)
          {
            rRandFloat.SetValue(num2);
            break;
          }
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
    return base.OnEnter();
  }

  public enum NumberType : byte
  {
    整数,
    浮点数,
  }
}
