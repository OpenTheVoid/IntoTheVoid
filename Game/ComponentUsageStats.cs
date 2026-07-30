// Decompiled with JetBrains decompiler
// Type: ComponentUsageStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class ComponentUsageStats : Singleton<ComponentUsageStats>
{
  private Dictionary<string, int> _componentUsage = new Dictionary<string, int>();

  public Dictionary<string, int> ComponentUsage => this._componentUsage;

  public void LogComponentUsage(IComponent com)
  {
  }
}
