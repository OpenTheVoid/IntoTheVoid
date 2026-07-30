// Decompiled with JetBrains decompiler
// Type: Protos.WeeklyQuestInfoResponse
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

public sealed class WeeklyQuestInfoResponse : 
  IMessage<WeeklyQuestInfoResponse>,
  IMessage,
  IEquatable<WeeklyQuestInfoResponse>,
  IDeepCloneable<WeeklyQuestInfoResponse>
{
  private static readonly MessageParser<WeeklyQuestInfoResponse> _parser = new MessageParser<WeeklyQuestInfoResponse>((Func<WeeklyQuestInfoResponse>) (() => new WeeklyQuestInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RefreshTimestampFieldNumber = 1;
  private long refreshTimestamp_;
  public const int LastRefreshTimestampFieldNumber = 2;
  private long lastRefreshTimestamp_;
  public const int ChoseQuestsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_choseQuests_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> choseQuests_ = new RepeatedField<int>();
  public const int ShowLinesFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_showLines_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> showLines_ = new RepeatedField<int>();
  public const int IsFrontOkFieldNumber = 5;
  private bool isFrontOk_;
  public const int IsNewRefreshCheckedFieldNumber = 6;
  private bool isNewRefreshChecked_;

  [DebuggerNonUserCode]
  public static MessageParser<WeeklyQuestInfoResponse> Parser => WeeklyQuestInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[201];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeeklyQuestInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeeklyQuestInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public WeeklyQuestInfoResponse(WeeklyQuestInfoResponse other)
    : this()
  {
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.lastRefreshTimestamp_ = other.lastRefreshTimestamp_;
    this.choseQuests_ = other.choseQuests_.Clone();
    this.showLines_ = other.showLines_.Clone();
    this.isFrontOk_ = other.isFrontOk_;
    this.isNewRefreshChecked_ = other.isNewRefreshChecked_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeeklyQuestInfoResponse Clone() => new WeeklyQuestInfoResponse(this);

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
  public RepeatedField<int> ChoseQuests => this.choseQuests_;

  [DebuggerNonUserCode]
  public RepeatedField<int> ShowLines => this.showLines_;

  [DebuggerNonUserCode]
  public bool IsFrontOk
  {
    get => this.isFrontOk_;
    set => this.isFrontOk_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsNewRefreshChecked
  {
    get => this.isNewRefreshChecked_;
    set => this.isNewRefreshChecked_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeeklyQuestInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(WeeklyQuestInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RefreshTimestamp == other.RefreshTimestamp && this.LastRefreshTimestamp == other.LastRefreshTimestamp && this.choseQuests_.Equals(other.choseQuests_) && this.showLines_.Equals(other.showLines_) && this.IsFrontOk == other.IsFrontOk && this.IsNewRefreshChecked == other.IsNewRefreshChecked && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.choseQuests_.GetHashCode() ^ this.showLines_.GetHashCode();
    bool flag;
    if (this.IsFrontOk)
    {
      int num4 = hashCode1;
      flag = this.IsFrontOk;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.IsNewRefreshChecked)
    {
      int num5 = hashCode1;
      flag = this.IsNewRefreshChecked;
      int hashCode3 = flag.GetHashCode();
      hashCode1 = num5 ^ hashCode3;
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
    this.choseQuests_.WriteTo(output, WeeklyQuestInfoResponse._repeated_choseQuests_codec);
    this.showLines_.WriteTo(output, WeeklyQuestInfoResponse._repeated_showLines_codec);
    if (this.IsFrontOk)
    {
      output.WriteRawTag((byte) 40);
      output.WriteBool(this.IsFrontOk);
    }
    if (this.IsNewRefreshChecked)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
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
    int size = num + this.choseQuests_.CalculateSize(WeeklyQuestInfoResponse._repeated_choseQuests_codec) + this.showLines_.CalculateSize(WeeklyQuestInfoResponse._repeated_showLines_codec);
    if (this.IsFrontOk)
      size += 2;
    if (this.IsNewRefreshChecked)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeeklyQuestInfoResponse other)
  {
    if (other == null)
      return;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    if (other.LastRefreshTimestamp != 0L)
      this.LastRefreshTimestamp = other.LastRefreshTimestamp;
    this.choseQuests_.Add((IEnumerable<int>) other.choseQuests_);
    this.showLines_.Add((IEnumerable<int>) other.showLines_);
    if (other.IsFrontOk)
      this.IsFrontOk = other.IsFrontOk;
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
          this.choseQuests_.AddEntriesFrom(input, WeeklyQuestInfoResponse._repeated_choseQuests_codec);
          continue;
        case 32 /*0x20*/:
        case 34:
          this.showLines_.AddEntriesFrom(input, WeeklyQuestInfoResponse._repeated_showLines_codec);
          continue;
        case 40:
          this.IsFrontOk = input.ReadBool();
          continue;
        case 48 /*0x30*/:
          this.IsNewRefreshChecked = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
