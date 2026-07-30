// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ProcChainMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ProcChainMask : IEquatable<ProcChainMask>
{
  [SerializeField]
  public ushort mask;
  private static readonly StringBuilder sharedStringBuilder = new StringBuilder();

  public void AddProc(ProcType procType)
  {
    this.mask |= (ushort) (1U << (int) (procType & (ProcType) 31 /*0x1F*/));
  }

  public void RemoveProc(ProcType procType)
  {
    this.mask &= (ushort) ~(ushort) (1U << (int) (procType & (ProcType) 31 /*0x1F*/));
  }

  public bool HasProc(ProcType procType)
  {
    return ((uint) this.mask & 1U << (int) (procType & (ProcType) 31 /*0x1F*/)) > 0U;
  }

  private static bool StaticCheck() => true;

  public bool Equals(ProcChainMask other) => (int) this.mask == (int) other.mask;

  public override bool Equals(object obj)
  {
    return obj != null && obj is ProcChainMask && this.Equals((ProcChainMask) obj);
  }

  public override int GetHashCode() => this.mask.GetHashCode();

  public override string ToString()
  {
    this.AppendToStringBuilder(ProcChainMask.sharedStringBuilder);
    string str = ProcChainMask.sharedStringBuilder.ToString();
    ProcChainMask.sharedStringBuilder.Clear();
    return str;
  }

  public void AppendToStringBuilder(StringBuilder stringBuilder)
  {
    stringBuilder.Append("(");
    bool flag = false;
    for (ProcType procType = ProcType.Behemoth; procType < ProcType.Count; ++procType)
    {
      if (this.HasProc(procType))
      {
        if (flag)
          stringBuilder.Append("|");
        stringBuilder.Append(procType.ToString());
        flag = true;
      }
    }
    stringBuilder.Append(")");
  }
}
