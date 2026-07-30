// Decompiled with JetBrains decompiler
// Type: Protos.MailReceiveResponse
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

public sealed class MailReceiveResponse : 
  IMessage<MailReceiveResponse>,
  IMessage,
  IEquatable<MailReceiveResponse>,
  IDeepCloneable<MailReceiveResponse>
{
  private static readonly MessageParser<MailReceiveResponse> _parser = new MessageParser<MailReceiveResponse>((Func<MailReceiveResponse>) (() => new MailReceiveResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int MailStateEntityFieldNumber = 3;
  private static readonly FieldCodec<Protos.MailStateEntity> _repeated_mailStateEntity_codec = FieldCodec.ForMessage<Protos.MailStateEntity>(26U, Protos.MailStateEntity.Parser);
  private readonly RepeatedField<Protos.MailStateEntity> mailStateEntity_ = new RepeatedField<Protos.MailStateEntity>();

  [DebuggerNonUserCode]
  public static MessageParser<MailReceiveResponse> Parser => MailReceiveResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailReceiveResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailReceiveResponse()
  {
  }

  [DebuggerNonUserCode]
  public MailReceiveResponse(MailReceiveResponse other)
    : this()
  {
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.mailStateEntity_ = other.mailStateEntity_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailReceiveResponse Clone() => new MailReceiveResponse(this);

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Protos.MailStateEntity> MailStateEntity => this.mailStateEntity_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailReceiveResponse);

  [DebuggerNonUserCode]
  public bool Equals(MailReceiveResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.mailStateEntity_.Equals(other.mailStateEntity_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.items_ != null)
      num ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.mailStateEntity_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.mailStateEntity_.WriteTo(output, MailReceiveResponse._repeated_mailStateEntity_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.mailStateEntity_.CalculateSize(MailReceiveResponse._repeated_mailStateEntity_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailReceiveResponse other)
  {
    if (other == null)
      return;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.mailStateEntity_.Add((IEnumerable<Protos.MailStateEntity>) other.mailStateEntity_);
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
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 26:
          this.mailStateEntity_.AddEntriesFrom(input, MailReceiveResponse._repeated_mailStateEntity_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
