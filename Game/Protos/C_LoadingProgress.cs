// Decompiled with JetBrains decompiler
// Type: Protos.C_LoadingProgress
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_LoadingProgress : 
  IMessage<C_LoadingProgress>,
  IMessage,
  IEquatable<C_LoadingProgress>,
  IDeepCloneable<C_LoadingProgress>
{
  private static readonly MessageParser<C_LoadingProgress> _parser = new MessageParser<C_LoadingProgress>((Func<C_LoadingProgress>) (() => new C_LoadingProgress()));
  private UnknownFieldSet _unknownFields;
  public const int ProgressFieldNumber = 1;
  private int progress_;

  [DebuggerNonUserCode]
  public static MessageParser<C_LoadingProgress> Parser => C_LoadingProgress._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[70];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_LoadingProgress.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_LoadingProgress()
  {
  }

  [DebuggerNonUserCode]
  public C_LoadingProgress(C_LoadingProgress other)
    : this()
  {
    this.progress_ = other.progress_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_LoadingProgress Clone() => new C_LoadingProgress(this);

  [DebuggerNonUserCode]
  public int Progress
  {
    get => this.progress_;
    set => this.progress_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_LoadingProgress);

  [DebuggerNonUserCode]
  public bool Equals(C_LoadingProgress other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Progress == other.Progress && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Progress != 0)
      hashCode ^= this.Progress.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Progress != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Progress);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Progress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Progress);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_LoadingProgress other)
  {
    if (other == null)
      return;
    if (other.Progress != 0)
      this.Progress = other.Progress;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Progress = input.ReadInt32();
    }
  }
}
