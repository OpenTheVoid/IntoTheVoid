// Decompiled with JetBrains decompiler
// Type: Protos.S_PlayerDead
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_PlayerDead : 
  IMessage<S_PlayerDead>,
  IMessage,
  IEquatable<S_PlayerDead>,
  IDeepCloneable<S_PlayerDead>
{
  private static readonly MessageParser<S_PlayerDead> _parser = new MessageParser<S_PlayerDead>((Func<S_PlayerDead>) (() => new S_PlayerDead()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private string networkedId_ = "";
  public const int RemainCountFieldNumber = 2;
  private int remainCount_;
  public const int WillDieTimestampFieldNumber = 3;
  private long willDieTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<S_PlayerDead> Parser => S_PlayerDead._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[41];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_PlayerDead.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_PlayerDead()
  {
  }

  [DebuggerNonUserCode]
  public S_PlayerDead(S_PlayerDead other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.remainCount_ = other.remainCount_;
    this.willDieTimestamp_ = other.willDieTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_PlayerDead Clone() => new S_PlayerDead(this);

  [DebuggerNonUserCode]
  public string NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int RemainCount
  {
    get => this.remainCount_;
    set => this.remainCount_ = value;
  }

  [DebuggerNonUserCode]
  public long WillDieTimestamp
  {
    get => this.willDieTimestamp_;
    set => this.willDieTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_PlayerDead);

  [DebuggerNonUserCode]
  public bool Equals(S_PlayerDead other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.NetworkedId != other.NetworkedId) && this.RemainCount == other.RemainCount && this.WillDieTimestamp == other.WillDieTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NetworkedId.Length != 0)
      hashCode ^= this.NetworkedId.GetHashCode();
    if (this.RemainCount != 0)
      hashCode ^= this.RemainCount.GetHashCode();
    if (this.WillDieTimestamp != 0L)
      hashCode ^= this.WillDieTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.NetworkedId);
    }
    if (this.RemainCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RemainCount);
    }
    if (this.WillDieTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.WillDieTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.NetworkedId);
    if (this.RemainCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RemainCount);
    if (this.WillDieTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.WillDieTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_PlayerDead other)
  {
    if (other == null)
      return;
    if (other.NetworkedId.Length != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.RemainCount != 0)
      this.RemainCount = other.RemainCount;
    if (other.WillDieTimestamp != 0L)
      this.WillDieTimestamp = other.WillDieTimestamp;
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
        case 10:
          this.NetworkedId = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.RemainCount = input.ReadInt32();
          continue;
        case 24:
          this.WillDieTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
