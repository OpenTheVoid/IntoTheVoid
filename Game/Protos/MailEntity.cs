// Decompiled with JetBrains decompiler
// Type: Protos.MailEntity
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

public sealed class MailEntity : 
  IMessage<MailEntity>,
  IMessage,
  IEquatable<MailEntity>,
  IDeepCloneable<MailEntity>
{
  private static readonly MessageParser<MailEntity> _parser = new MessageParser<MailEntity>((Func<MailEntity>) (() => new MailEntity()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int SendTimeStampFieldNumber = 2;
  private long sendTimeStamp_;
  public const int InvalidTimeStampFieldNumber = 3;
  private long invalidTimeStamp_;
  public const int MailIDFieldNumber = 4;
  private int mailID_;
  public const int MailTitleFieldNumber = 5;
  private string mailTitle_ = "";
  public const int MailTextFieldNumber = 6;
  private string mailText_ = "";
  public const int MailStateTypeFieldNumber = 7;
  private MailStateType mailStateType_;
  public const int AttachmentItemsFieldNumber = 8;
  private static readonly FieldCodec<AttachmentItem> _repeated_attachmentItems_codec = FieldCodec.ForMessage<AttachmentItem>(66U, AttachmentItem.Parser);
  private readonly RepeatedField<AttachmentItem> attachmentItems_ = new RepeatedField<AttachmentItem>();
  public const int MarketDetailFieldNumber = 9;
  private MarketDetail marketDetail_;
  public const int ReportDetailFieldNumber = 10;
  private ReportDetail reportDetail_;
  public const int MailTypeFieldNumber = 11;
  private MailType mailType_;
  public const int MarketPetSliceFieldNumber = 12;
  private MarketPetSlice marketPetSlice_;

  [DebuggerNonUserCode]
  public static MessageParser<MailEntity> Parser => MailEntity._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailEntity.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailEntity()
  {
  }

  [DebuggerNonUserCode]
  public MailEntity(MailEntity other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.sendTimeStamp_ = other.sendTimeStamp_;
    this.invalidTimeStamp_ = other.invalidTimeStamp_;
    this.mailID_ = other.mailID_;
    this.mailTitle_ = other.mailTitle_;
    this.mailText_ = other.mailText_;
    this.mailStateType_ = other.mailStateType_;
    this.attachmentItems_ = other.attachmentItems_.Clone();
    this.marketDetail_ = other.marketDetail_ != null ? other.marketDetail_.Clone() : (MarketDetail) null;
    this.reportDetail_ = other.reportDetail_ != null ? other.reportDetail_.Clone() : (ReportDetail) null;
    this.mailType_ = other.mailType_;
    this.marketPetSlice_ = other.marketPetSlice_ != null ? other.marketPetSlice_.Clone() : (MarketPetSlice) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailEntity Clone() => new MailEntity(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public long SendTimeStamp
  {
    get => this.sendTimeStamp_;
    set => this.sendTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public long InvalidTimeStamp
  {
    get => this.invalidTimeStamp_;
    set => this.invalidTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public int MailID
  {
    get => this.mailID_;
    set => this.mailID_ = value;
  }

  [DebuggerNonUserCode]
  public string MailTitle
  {
    get => this.mailTitle_;
    set => this.mailTitle_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string MailText
  {
    get => this.mailText_;
    set => this.mailText_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MailStateType MailStateType
  {
    get => this.mailStateType_;
    set => this.mailStateType_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<AttachmentItem> AttachmentItems => this.attachmentItems_;

  [DebuggerNonUserCode]
  public MarketDetail MarketDetail
  {
    get => this.marketDetail_;
    set => this.marketDetail_ = value;
  }

  [DebuggerNonUserCode]
  public ReportDetail ReportDetail
  {
    get => this.reportDetail_;
    set => this.reportDetail_ = value;
  }

  [DebuggerNonUserCode]
  public MailType MailType
  {
    get => this.mailType_;
    set => this.mailType_ = value;
  }

  [DebuggerNonUserCode]
  public MarketPetSlice MarketPetSlice
  {
    get => this.marketPetSlice_;
    set => this.marketPetSlice_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailEntity);

  [DebuggerNonUserCode]
  public bool Equals(MailEntity other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.SendTimeStamp == other.SendTimeStamp && this.InvalidTimeStamp == other.InvalidTimeStamp && this.MailID == other.MailID && !(this.MailTitle != other.MailTitle) && !(this.MailText != other.MailText) && this.MailStateType == other.MailStateType && this.attachmentItems_.Equals(other.attachmentItems_) && object.Equals((object) this.MarketDetail, (object) other.MarketDetail) && object.Equals((object) this.ReportDetail, (object) other.ReportDetail) && this.MailType == other.MailType && object.Equals((object) this.MarketPetSlice, (object) other.MarketPetSlice) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.SeqID != 0)
    {
      int num3 = num1;
      num2 = this.SeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    long num4;
    if (this.SendTimeStamp != 0L)
    {
      int num5 = num1;
      num4 = this.SendTimeStamp;
      int hashCode = num4.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.InvalidTimeStamp != 0L)
    {
      int num6 = num1;
      num4 = this.InvalidTimeStamp;
      int hashCode = num4.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    if (this.MailID != 0)
    {
      int num7 = num1;
      num2 = this.MailID;
      int hashCode = num2.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    if (this.MailTitle.Length != 0)
      num1 ^= this.MailTitle.GetHashCode();
    if (this.MailText.Length != 0)
      num1 ^= this.MailText.GetHashCode();
    if (this.MailStateType != MailStateType.UnOpen)
      num1 ^= this.MailStateType.GetHashCode();
    int hashCode1 = num1 ^ this.attachmentItems_.GetHashCode();
    if (this.marketDetail_ != null)
      hashCode1 ^= this.MarketDetail.GetHashCode();
    if (this.reportDetail_ != null)
      hashCode1 ^= this.ReportDetail.GetHashCode();
    if (this.MailType != MailType.NormalMail)
      hashCode1 ^= this.MailType.GetHashCode();
    if (this.marketPetSlice_ != null)
      hashCode1 ^= this.MarketPetSlice.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.SendTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.SendTimeStamp);
    }
    if (this.InvalidTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.InvalidTimeStamp);
    }
    if (this.MailID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.MailID);
    }
    if (this.MailTitle.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.MailTitle);
    }
    if (this.MailText.Length != 0)
    {
      output.WriteRawTag((byte) 50);
      output.WriteString(this.MailText);
    }
    if (this.MailStateType != MailStateType.UnOpen)
    {
      output.WriteRawTag((byte) 56);
      output.WriteEnum((int) this.MailStateType);
    }
    this.attachmentItems_.WriteTo(output, MailEntity._repeated_attachmentItems_codec);
    if (this.marketDetail_ != null)
    {
      output.WriteRawTag((byte) 74);
      output.WriteMessage((IMessage) this.MarketDetail);
    }
    if (this.reportDetail_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.ReportDetail);
    }
    if (this.MailType != MailType.NormalMail)
    {
      output.WriteRawTag((byte) 88);
      output.WriteEnum((int) this.MailType);
    }
    if (this.marketPetSlice_ != null)
    {
      output.WriteRawTag((byte) 98);
      output.WriteMessage((IMessage) this.MarketPetSlice);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.SendTimeStamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.SendTimeStamp);
    if (this.InvalidTimeStamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.InvalidTimeStamp);
    if (this.MailID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.MailID);
    if (this.MailTitle.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.MailTitle);
    if (this.MailText.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.MailText);
    if (this.MailStateType != MailStateType.UnOpen)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.MailStateType);
    int size = num + this.attachmentItems_.CalculateSize(MailEntity._repeated_attachmentItems_codec);
    if (this.marketDetail_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MarketDetail);
    if (this.reportDetail_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ReportDetail);
    if (this.MailType != MailType.NormalMail)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.MailType);
    if (this.marketPetSlice_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MarketPetSlice);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailEntity other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.SendTimeStamp != 0L)
      this.SendTimeStamp = other.SendTimeStamp;
    if (other.InvalidTimeStamp != 0L)
      this.InvalidTimeStamp = other.InvalidTimeStamp;
    if (other.MailID != 0)
      this.MailID = other.MailID;
    if (other.MailTitle.Length != 0)
      this.MailTitle = other.MailTitle;
    if (other.MailText.Length != 0)
      this.MailText = other.MailText;
    if (other.MailStateType != MailStateType.UnOpen)
      this.MailStateType = other.MailStateType;
    this.attachmentItems_.Add((IEnumerable<AttachmentItem>) other.attachmentItems_);
    if (other.marketDetail_ != null)
    {
      if (this.marketDetail_ == null)
        this.MarketDetail = new MarketDetail();
      this.MarketDetail.MergeFrom(other.MarketDetail);
    }
    if (other.reportDetail_ != null)
    {
      if (this.reportDetail_ == null)
        this.ReportDetail = new ReportDetail();
      this.ReportDetail.MergeFrom(other.ReportDetail);
    }
    if (other.MailType != MailType.NormalMail)
      this.MailType = other.MailType;
    if (other.marketPetSlice_ != null)
    {
      if (this.marketPetSlice_ == null)
        this.MarketPetSlice = new MarketPetSlice();
      this.MarketPetSlice.MergeFrom(other.MarketPetSlice);
    }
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SendTimeStamp = input.ReadInt64();
          continue;
        case 24:
          this.InvalidTimeStamp = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.MailID = input.ReadInt32();
          continue;
        case 42:
          this.MailTitle = input.ReadString();
          continue;
        case 50:
          this.MailText = input.ReadString();
          continue;
        case 56:
          this.MailStateType = (MailStateType) input.ReadEnum();
          continue;
        case 66:
          this.attachmentItems_.AddEntriesFrom(input, MailEntity._repeated_attachmentItems_codec);
          continue;
        case 74:
          if (this.marketDetail_ == null)
            this.MarketDetail = new MarketDetail();
          input.ReadMessage((IMessage) this.MarketDetail);
          continue;
        case 82:
          if (this.reportDetail_ == null)
            this.ReportDetail = new ReportDetail();
          input.ReadMessage((IMessage) this.ReportDetail);
          continue;
        case 88:
          this.MailType = (MailType) input.ReadEnum();
          continue;
        case 98:
          if (this.marketPetSlice_ == null)
            this.MarketPetSlice = new MarketPetSlice();
          input.ReadMessage((IMessage) this.MarketPetSlice);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
