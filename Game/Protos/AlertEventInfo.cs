// Decompiled with JetBrains decompiler
// Type: Protos.AlertEventInfo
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

public sealed class AlertEventInfo : 
  IMessage<AlertEventInfo>,
  IMessage,
  IEquatable<AlertEventInfo>,
  IDeepCloneable<AlertEventInfo>
{
  private static readonly MessageParser<AlertEventInfo> _parser = new MessageParser<AlertEventInfo>((Func<AlertEventInfo>) (() => new AlertEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int AlertTypeFieldNumber = 1;
  private string alertType_ = "";
  public const int LevelsFieldNumber = 2;
  private static readonly FieldCodec<AlertLevel> _repeated_levels_codec = FieldCodec.ForMessage<AlertLevel>(18U, AlertLevel.Parser);
  private readonly RepeatedField<AlertLevel> levels_ = new RepeatedField<AlertLevel>();
  public const int NextRefreshTimeFieldNumber = 3;
  private long nextRefreshTime_;
  public const int OpenFlagFieldNumber = 4;
  private bool openFlag_;
  public const int CurrentIndexFieldNumber = 5;
  private int currentIndex_;

  [DebuggerNonUserCode]
  public static MessageParser<AlertEventInfo> Parser => AlertEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[241];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AlertEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AlertEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public AlertEventInfo(AlertEventInfo other)
    : this()
  {
    this.alertType_ = other.alertType_;
    this.levels_ = other.levels_.Clone();
    this.nextRefreshTime_ = other.nextRefreshTime_;
    this.openFlag_ = other.openFlag_;
    this.currentIndex_ = other.currentIndex_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AlertEventInfo Clone() => new AlertEventInfo(this);

  [DebuggerNonUserCode]
  public string AlertType
  {
    get => this.alertType_;
    set => this.alertType_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<AlertLevel> Levels => this.levels_;

  [DebuggerNonUserCode]
  public long NextRefreshTime
  {
    get => this.nextRefreshTime_;
    set => this.nextRefreshTime_ = value;
  }

  [DebuggerNonUserCode]
  public bool OpenFlag
  {
    get => this.openFlag_;
    set => this.openFlag_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentIndex
  {
    get => this.currentIndex_;
    set => this.currentIndex_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AlertEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(AlertEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.AlertType != other.AlertType) && this.levels_.Equals(other.levels_) && this.NextRefreshTime == other.NextRefreshTime && this.OpenFlag == other.OpenFlag && this.CurrentIndex == other.CurrentIndex && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.AlertType.Length != 0)
      num ^= this.AlertType.GetHashCode();
    int hashCode = num ^ this.levels_.GetHashCode();
    if (this.NextRefreshTime != 0L)
      hashCode ^= this.NextRefreshTime.GetHashCode();
    if (this.OpenFlag)
      hashCode ^= this.OpenFlag.GetHashCode();
    if (this.CurrentIndex != 0)
      hashCode ^= this.CurrentIndex.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AlertType.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.AlertType);
    }
    this.levels_.WriteTo(output, AlertEventInfo._repeated_levels_codec);
    if (this.NextRefreshTime != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.NextRefreshTime);
    }
    if (this.OpenFlag)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.OpenFlag);
    }
    if (this.CurrentIndex != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.CurrentIndex);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.AlertType.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.AlertType);
    int size = num + this.levels_.CalculateSize(AlertEventInfo._repeated_levels_codec);
    if (this.NextRefreshTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.NextRefreshTime);
    if (this.OpenFlag)
      size += 2;
    if (this.CurrentIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentIndex);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AlertEventInfo other)
  {
    if (other == null)
      return;
    if (other.AlertType.Length != 0)
      this.AlertType = other.AlertType;
    this.levels_.Add((IEnumerable<AlertLevel>) other.levels_);
    if (other.NextRefreshTime != 0L)
      this.NextRefreshTime = other.NextRefreshTime;
    if (other.OpenFlag)
      this.OpenFlag = other.OpenFlag;
    if (other.CurrentIndex != 0)
      this.CurrentIndex = other.CurrentIndex;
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
          this.AlertType = input.ReadString();
          continue;
        case 18:
          this.levels_.AddEntriesFrom(input, AlertEventInfo._repeated_levels_codec);
          continue;
        case 24:
          this.NextRefreshTime = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.OpenFlag = input.ReadBool();
          continue;
        case 40:
          this.CurrentIndex = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
