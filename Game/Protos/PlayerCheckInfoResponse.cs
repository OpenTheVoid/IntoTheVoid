// Decompiled with JetBrains decompiler
// Type: Protos.PlayerCheckInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlayerCheckInfoResponse : 
  IMessage<PlayerCheckInfoResponse>,
  IMessage,
  IEquatable<PlayerCheckInfoResponse>,
  IDeepCloneable<PlayerCheckInfoResponse>
{
  private static readonly MessageParser<PlayerCheckInfoResponse> _parser = new MessageParser<PlayerCheckInfoResponse>((Func<PlayerCheckInfoResponse>) (() => new PlayerCheckInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CheckDayAmountFieldNumber = 1;
  private int checkDayAmount_;
  public const int LastCheckStampFieldNumber = 2;
  private long lastCheckStamp_;

  [DebuggerNonUserCode]
  public static MessageParser<PlayerCheckInfoResponse> Parser => PlayerCheckInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[120];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerCheckInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerCheckInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public PlayerCheckInfoResponse(PlayerCheckInfoResponse other)
    : this()
  {
    this.checkDayAmount_ = other.checkDayAmount_;
    this.lastCheckStamp_ = other.lastCheckStamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerCheckInfoResponse Clone() => new PlayerCheckInfoResponse(this);

  [DebuggerNonUserCode]
  public int CheckDayAmount
  {
    get => this.checkDayAmount_;
    set => this.checkDayAmount_ = value;
  }

  [DebuggerNonUserCode]
  public long LastCheckStamp
  {
    get => this.lastCheckStamp_;
    set => this.lastCheckStamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerCheckInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(PlayerCheckInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CheckDayAmount == other.CheckDayAmount && this.LastCheckStamp == other.LastCheckStamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CheckDayAmount != 0)
      hashCode ^= this.CheckDayAmount.GetHashCode();
    if (this.LastCheckStamp != 0L)
      hashCode ^= this.LastCheckStamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CheckDayAmount != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CheckDayAmount);
    }
    if (this.LastCheckStamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.LastCheckStamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CheckDayAmount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CheckDayAmount);
    if (this.LastCheckStamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.LastCheckStamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerCheckInfoResponse other)
  {
    if (other == null)
      return;
    if (other.CheckDayAmount != 0)
      this.CheckDayAmount = other.CheckDayAmount;
    if (other.LastCheckStamp != 0L)
      this.LastCheckStamp = other.LastCheckStamp;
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
          this.CheckDayAmount = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.LastCheckStamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
