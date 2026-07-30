// Decompiled with JetBrains decompiler
// Type: Protos.ReportDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReportDetail : 
  IMessage<ReportDetail>,
  IMessage,
  IEquatable<ReportDetail>,
  IDeepCloneable<ReportDetail>
{
  private static readonly MessageParser<ReportDetail> _parser = new MessageParser<ReportDetail>((Func<ReportDetail>) (() => new ReportDetail()));
  private UnknownFieldSet _unknownFields;
  public const int TargetIDFieldNumber = 1;
  private string targetID_ = "";
  public const int CreateTimestampFieldNumber = 2;
  private long createTimestamp_;
  public const int ReportTypeFieldNumber = 3;
  private int reportType_;
  public const int PunishmentTypeFieldNumber = 4;
  private int punishmentType_;
  public const int PunishmentDurationFieldNumber = 5;
  private int punishmentDuration_;

  [DebuggerNonUserCode]
  public static MessageParser<ReportDetail> Parser => ReportDetail._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReportDetail.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReportDetail()
  {
  }

  [DebuggerNonUserCode]
  public ReportDetail(ReportDetail other)
    : this()
  {
    this.targetID_ = other.targetID_;
    this.createTimestamp_ = other.createTimestamp_;
    this.reportType_ = other.reportType_;
    this.punishmentType_ = other.punishmentType_;
    this.punishmentDuration_ = other.punishmentDuration_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReportDetail Clone() => new ReportDetail(this);

  [DebuggerNonUserCode]
  public string TargetID
  {
    get => this.targetID_;
    set => this.targetID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long CreateTimestamp
  {
    get => this.createTimestamp_;
    set => this.createTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int ReportType
  {
    get => this.reportType_;
    set => this.reportType_ = value;
  }

  [DebuggerNonUserCode]
  public int PunishmentType
  {
    get => this.punishmentType_;
    set => this.punishmentType_ = value;
  }

  [DebuggerNonUserCode]
  public int PunishmentDuration
  {
    get => this.punishmentDuration_;
    set => this.punishmentDuration_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReportDetail);

  [DebuggerNonUserCode]
  public bool Equals(ReportDetail other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.TargetID != other.TargetID) && this.CreateTimestamp == other.CreateTimestamp && this.ReportType == other.ReportType && this.PunishmentType == other.PunishmentType && this.PunishmentDuration == other.PunishmentDuration && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TargetID.Length != 0)
      hashCode ^= this.TargetID.GetHashCode();
    if (this.CreateTimestamp != 0L)
      hashCode ^= this.CreateTimestamp.GetHashCode();
    if (this.ReportType != 0)
      hashCode ^= this.ReportType.GetHashCode();
    if (this.PunishmentType != 0)
      hashCode ^= this.PunishmentType.GetHashCode();
    if (this.PunishmentDuration != 0)
      hashCode ^= this.PunishmentDuration.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TargetID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.TargetID);
    }
    if (this.CreateTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.CreateTimestamp);
    }
    if (this.ReportType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ReportType);
    }
    if (this.PunishmentType != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PunishmentType);
    }
    if (this.PunishmentDuration != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.PunishmentDuration);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TargetID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.TargetID);
    if (this.CreateTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.CreateTimestamp);
    if (this.ReportType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReportType);
    if (this.PunishmentType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PunishmentType);
    if (this.PunishmentDuration != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PunishmentDuration);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReportDetail other)
  {
    if (other == null)
      return;
    if (other.TargetID.Length != 0)
      this.TargetID = other.TargetID;
    if (other.CreateTimestamp != 0L)
      this.CreateTimestamp = other.CreateTimestamp;
    if (other.ReportType != 0)
      this.ReportType = other.ReportType;
    if (other.PunishmentType != 0)
      this.PunishmentType = other.PunishmentType;
    if (other.PunishmentDuration != 0)
      this.PunishmentDuration = other.PunishmentDuration;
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
          this.TargetID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.CreateTimestamp = input.ReadInt64();
          continue;
        case 24:
          this.ReportType = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.PunishmentType = input.ReadInt32();
          continue;
        case 40:
          this.PunishmentDuration = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
