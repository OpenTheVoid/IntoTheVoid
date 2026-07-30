// Decompiled with JetBrains decompiler
// Type: Protos.SpecialLevelInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SpecialLevelInfoResponse : 
  IMessage<SpecialLevelInfoResponse>,
  IMessage,
  IEquatable<SpecialLevelInfoResponse>,
  IDeepCloneable<SpecialLevelInfoResponse>
{
  private static readonly MessageParser<SpecialLevelInfoResponse> _parser = new MessageParser<SpecialLevelInfoResponse>((Func<SpecialLevelInfoResponse>) (() => new SpecialLevelInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RefreshTimestampFieldNumber = 1;
  private long refreshTimestamp_;
  public const int LastRefreshTimestampFieldNumber = 2;
  private long lastRefreshTimestamp_;
  public const int ChoseLevelsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_choseLevels_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> choseLevels_ = new RepeatedField<int>();
  public const int IsFrontOkFieldNumber = 4;
  private bool isFrontOk_;

  [DebuggerNonUserCode]
  public static MessageParser<SpecialLevelInfoResponse> Parser => SpecialLevelInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[198];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SpecialLevelInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SpecialLevelInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public SpecialLevelInfoResponse(SpecialLevelInfoResponse other)
    : this()
  {
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.lastRefreshTimestamp_ = other.lastRefreshTimestamp_;
    this.choseLevels_ = other.choseLevels_.Clone();
    this.isFrontOk_ = other.isFrontOk_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SpecialLevelInfoResponse Clone() => new SpecialLevelInfoResponse(this);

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
  public RepeatedField<int> ChoseLevels => this.choseLevels_;

  [DebuggerNonUserCode]
  public bool IsFrontOk
  {
    get => this.isFrontOk_;
    set => this.isFrontOk_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SpecialLevelInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(SpecialLevelInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RefreshTimestamp == other.RefreshTimestamp && this.LastRefreshTimestamp == other.LastRefreshTimestamp && this.choseLevels_.Equals(other.choseLevels_) && this.IsFrontOk == other.IsFrontOk && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    long refreshTimestamp;
    if (this.RefreshTimestamp != 0L)
    {
      int num2 = num1;
      refreshTimestamp = this.RefreshTimestamp;
      int hashCode = refreshTimestamp.GetHashCode();
      num1 = num2 ^ hashCode;
    }
    if (this.LastRefreshTimestamp != 0L)
    {
      int num3 = num1;
      refreshTimestamp = this.LastRefreshTimestamp;
      int hashCode = refreshTimestamp.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.choseLevels_.GetHashCode();
    if (this.IsFrontOk)
      hashCode1 ^= this.IsFrontOk.GetHashCode();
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
    this.choseLevels_.WriteTo(output, SpecialLevelInfoResponse._repeated_choseLevels_codec);
    if (this.IsFrontOk)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.IsFrontOk);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.RefreshTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    if (this.LastRefreshTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.LastRefreshTimestamp);
    int size = num + this.choseLevels_.CalculateSize(SpecialLevelInfoResponse._repeated_choseLevels_codec);
    if (this.IsFrontOk)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SpecialLevelInfoResponse other)
  {
    if (other == null)
      return;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    if (other.LastRefreshTimestamp != 0L)
      this.LastRefreshTimestamp = other.LastRefreshTimestamp;
    this.choseLevels_.Add((IEnumerable<int>) other.choseLevels_);
    if (other.IsFrontOk)
      this.IsFrontOk = other.IsFrontOk;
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
        case 24:
        case 26:
          this.choseLevels_.AddEntriesFrom(input, SpecialLevelInfoResponse._repeated_choseLevels_codec);
          continue;
        case 32 /*0x20*/:
          this.IsFrontOk = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
