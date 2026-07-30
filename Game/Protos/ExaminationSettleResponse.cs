// Decompiled with JetBrains decompiler
// Type: Protos.ExaminationSettleResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExaminationSettleResponse : 
  IMessage<ExaminationSettleResponse>,
  IMessage,
  IEquatable<ExaminationSettleResponse>,
  IDeepCloneable<ExaminationSettleResponse>
{
  private static readonly MessageParser<ExaminationSettleResponse> _parser = new MessageParser<ExaminationSettleResponse>((Func<ExaminationSettleResponse>) (() => new ExaminationSettleResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int ReadyTimestampFieldNumber = 2;
  private long readyTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<ExaminationSettleResponse> Parser
  {
    get => ExaminationSettleResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[68];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExaminationSettleResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExaminationSettleResponse()
  {
  }

  [DebuggerNonUserCode]
  public ExaminationSettleResponse(ExaminationSettleResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.readyTimestamp_ = other.readyTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExaminationSettleResponse Clone() => new ExaminationSettleResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public long ReadyTimestamp
  {
    get => this.readyTimestamp_;
    set => this.readyTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExaminationSettleResponse);

  [DebuggerNonUserCode]
  public bool Equals(ExaminationSettleResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.ReadyTimestamp == other.ReadyTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.ReadyTimestamp != 0L)
      hashCode ^= this.ReadyTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.ReadyTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.ReadyTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.ReadyTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ReadyTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExaminationSettleResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.ReadyTimestamp != 0L)
      this.ReadyTimestamp = other.ReadyTimestamp;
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 16 /*0x10*/:
          this.ReadyTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
