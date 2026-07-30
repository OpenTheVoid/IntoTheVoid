// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class SharedPInt : SharedParams<int>
{
  public LinkId link;
  private int m_linkValueCache;

  public static SharedPInt Acquire() => ReferencePool.Acquire<SharedPInt>();

  public static SharedPInt EditorAcquire(int value)
  {
    SharedPInt sharedPint = new SharedPInt();
    sharedPint.Value = value;
    return sharedPint;
  }

  public static SharedPInt Acquire(int value)
  {
    SharedPInt sharedPint = ReferencePool.Acquire<SharedPInt>();
    sharedPint.SetValue(value);
    return sharedPint;
  }

  public static void Release(SharedPInt param)
  {
    if (param == null)
      return;
    ((IReference) param).Release();
  }

  public SharedPInt Copy()
  {
    SharedPInt sharedPint = this.CopyToParam<SharedPInt>(SharedPInt.Acquire());
    sharedPint.link = this.link;
    sharedPint.m_linkValueCache = this.m_linkValueCache;
    return sharedPint;
  }

  public override SharedParams<int> CopySelf()
  {
    SharedPInt sharedPint = this.CopyToParam<SharedPInt>(SharedPInt.Acquire());
    sharedPint.link = this.link;
    sharedPint.m_linkValueCache = this.m_linkValueCache;
    return (SharedParams<int>) sharedPint;
  }

  public override int GetValue()
  {
    if (this.PamType == SharedPamType.Excel && this.m_linkValueCache == 0)
    {
      LinkId link = this.link;
      this.m_linkValueCache = link != null ? link.Value : 0;
      this.mValue = this.m_linkValueCache;
    }
    return base.GetValue();
  }
}
