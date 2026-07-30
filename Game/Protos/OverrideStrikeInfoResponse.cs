// Decompiled with JetBrains decompiler
// Type: Protos.OverrideStrikeInfoResponse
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

public sealed class OverrideStrikeInfoResponse : 
  IMessage<OverrideStrikeInfoResponse>,
  IMessage,
  IEquatable<OverrideStrikeInfoResponse>,
  IDeepCloneable<OverrideStrikeInfoResponse>
{
  private static readonly MessageParser<OverrideStrikeInfoResponse> _parser = new MessageParser<OverrideStrikeInfoResponse>((Func<OverrideStrikeInfoResponse>) (() => new OverrideStrikeInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RefreshTimestampFieldNumber = 1;
  private long refreshTimestamp_;
  public const int LastRefreshTimestampFieldNumber = 2;
  private long lastRefreshTimestamp_;
  public const int CurrentLevelsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_currentLevels_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> currentLevels_ = new RepeatedField<int>();
  public const int IsNewRefreshCheckedFieldNumber = 4;
  private bool isNewRefreshChecked_;

  [DebuggerNonUserCode]
  public static MessageParser<OverrideStrikeInfoResponse> Parser
  {
    get => OverrideStrikeInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[234];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => OverrideStrikeInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public OverrideStrikeInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public OverrideStrikeInfoResponse(OverrideStrikeInfoResponse other)
    : this()
  {
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.lastRefreshTimestamp_ = other.lastRefreshTimestamp_;
    this.currentLevels_ = other.currentLevels_.Clone();
    this.isNewRefreshChecked_ = other.isNewRefreshChecked_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public OverrideStrikeInfoResponse Clone() => new OverrideStrikeInfoResponse(this);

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
  public RepeatedField<int> CurrentLevels => this.currentLevels_;

  [DebuggerNonUserCode]
  public bool IsNewRefreshChecked
  {
    get => this.isNewRefreshChecked_;
    set => this.isNewRefreshChecked_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as OverrideStrikeInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(OverrideStrikeInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RefreshTimestamp == other.RefreshTimestamp && this.LastRefreshTimestamp == other.LastRefreshTimestamp && this.currentLevels_.Equals(other.currentLevels_) && this.IsNewRefreshChecked == other.IsNewRefreshChecked && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.currentLevels_.GetHashCode();
    if (this.IsNewRefreshChecked)
      hashCode1 ^= this.IsNewRefreshChecked.GetHashCode();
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
    this.currentLevels_.WriteTo(output, OverrideStrikeInfoResponse._repeated_currentLevels_codec);
    if (this.IsNewRefreshChecked)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.IsNewRefreshChecked);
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
    int size = num + this.currentLevels_.CalculateSize(OverrideStrikeInfoResponse._repeated_currentLevels_codec);
    if (this.IsNewRefreshChecked)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(OverrideStrikeInfoResponse other)
  {
    if (other == null)
      return;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    if (other.LastRefreshTimestamp != 0L)
      this.LastRefreshTimestamp = other.LastRefreshTimestamp;
    this.currentLevels_.Add((IEnumerable<int>) other.currentLevels_);
    if (other.IsNewRefreshChecked)
      this.IsNewRefreshChecked = other.IsNewRefreshChecked;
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
          this.currentLevels_.AddEntriesFrom(input, OverrideStrikeInfoResponse._repeated_currentLevels_codec);
          continue;
        case 32 /*0x20*/:
          this.IsNewRefreshChecked = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
