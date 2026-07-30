// Decompiled with JetBrains decompiler
// Type: Protos.FakeGambleInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FakeGambleInfoResponse : 
  IMessage<FakeGambleInfoResponse>,
  IMessage,
  IEquatable<FakeGambleInfoResponse>,
  IDeepCloneable<FakeGambleInfoResponse>
{
  private static readonly MessageParser<FakeGambleInfoResponse> _parser = new MessageParser<FakeGambleInfoResponse>((Func<FakeGambleInfoResponse>) (() => new FakeGambleInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PlayedTimesFieldNumber = 1;
  private int playedTimes_;

  [DebuggerNonUserCode]
  public static MessageParser<FakeGambleInfoResponse> Parser => FakeGambleInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GambleReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FakeGambleInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public FakeGambleInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public FakeGambleInfoResponse(FakeGambleInfoResponse other)
    : this()
  {
    this.playedTimes_ = other.playedTimes_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FakeGambleInfoResponse Clone() => new FakeGambleInfoResponse(this);

  [DebuggerNonUserCode]
  public int PlayedTimes
  {
    get => this.playedTimes_;
    set => this.playedTimes_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FakeGambleInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(FakeGambleInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PlayedTimes == other.PlayedTimes && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PlayedTimes != 0)
      hashCode ^= this.PlayedTimes.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PlayedTimes != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.PlayedTimes);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PlayedTimes != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PlayedTimes);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FakeGambleInfoResponse other)
  {
    if (other == null)
      return;
    if (other.PlayedTimes != 0)
      this.PlayedTimes = other.PlayedTimes;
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
        this.PlayedTimes = input.ReadInt32();
    }
  }
}
