// Decompiled with JetBrains decompiler
// Type: Protos.GambleRefreshPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GambleRefreshPush : 
  IMessage<GambleRefreshPush>,
  IMessage,
  IEquatable<GambleRefreshPush>,
  IDeepCloneable<GambleRefreshPush>
{
  private static readonly MessageParser<GambleRefreshPush> _parser = new MessageParser<GambleRefreshPush>((Func<GambleRefreshPush>) (() => new GambleRefreshPush()));
  private UnknownFieldSet _unknownFields;
  public const int RefreshTimestampFieldNumber = 1;
  private long refreshTimestamp_;
  public const int LastRefreshTimestampFieldNumber = 2;
  private long lastRefreshTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<GambleRefreshPush> Parser => GambleRefreshPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GambleReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GambleRefreshPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public GambleRefreshPush()
  {
  }

  [DebuggerNonUserCode]
  public GambleRefreshPush(GambleRefreshPush other)
    : this()
  {
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.lastRefreshTimestamp_ = other.lastRefreshTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GambleRefreshPush Clone() => new GambleRefreshPush(this);

  [DebuggerNonUserCode]
  public long RefreshTimestamp
  {
    get => this.refreshTimestamp_;
    set => this.refreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long LastRefreshTimestamp
  {
    get => this.lastRefreshTimestamp_;
    set => this.lastRefreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GambleRefreshPush);

  [DebuggerNonUserCode]
  public bool Equals(GambleRefreshPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RefreshTimestamp == other.RefreshTimestamp && this.LastRefreshTimestamp == other.LastRefreshTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long refreshTimestamp;
    if (this.RefreshTimestamp != 0L)
    {
      int num = hashCode1;
      refreshTimestamp = this.RefreshTimestamp;
      int hashCode2 = refreshTimestamp.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    if (this.LastRefreshTimestamp != 0L)
    {
      int num = hashCode1;
      refreshTimestamp = this.LastRefreshTimestamp;
      int hashCode3 = refreshTimestamp.GetHashCode();
      hashCode1 = num ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.RefreshTimestamp);
    }
    if (this.LastRefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.LastRefreshTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    if (this.LastRefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.LastRefreshTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GambleRefreshPush other)
  {
    if (other == null)
      return;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    if (other.LastRefreshTimestamp != 0L)
      this.LastRefreshTimestamp = other.LastRefreshTimestamp;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.RefreshTimestamp = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.LastRefreshTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
