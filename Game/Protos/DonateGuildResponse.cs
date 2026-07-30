// Decompiled with JetBrains decompiler
// Type: Protos.DonateGuildResponse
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

public sealed class DonateGuildResponse : 
  IMessage<DonateGuildResponse>,
  IMessage,
  IEquatable<DonateGuildResponse>,
  IDeepCloneable<DonateGuildResponse>
{
  private static readonly MessageParser<DonateGuildResponse> _parser = new MessageParser<DonateGuildResponse>((Func<DonateGuildResponse>) (() => new DonateGuildResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GuildItemListFieldNumber = 1;
  private static readonly FieldCodec<GuildItem> _repeated_guildItemList_codec = FieldCodec.ForMessage<GuildItem>(10U, GuildItem.Parser);
  private readonly RepeatedField<GuildItem> guildItemList_ = new RepeatedField<GuildItem>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<DonateGuildResponse> Parser => DonateGuildResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[30];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => DonateGuildResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public DonateGuildResponse()
  {
  }

  [DebuggerNonUserCode]
  public DonateGuildResponse(DonateGuildResponse other)
    : this()
  {
    this.guildItemList_ = other.guildItemList_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public DonateGuildResponse Clone() => new DonateGuildResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildItem> GuildItemList => this.guildItemList_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as DonateGuildResponse);

  [DebuggerNonUserCode]
  public bool Equals(DonateGuildResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.guildItemList_.Equals(other.guildItemList_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.guildItemList_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.guildItemList_.WriteTo(output, DonateGuildResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.guildItemList_.CalculateSize(DonateGuildResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(DonateGuildResponse other)
  {
    if (other == null)
      return;
    this.guildItemList_.Add((IEnumerable<GuildItem>) other.guildItemList_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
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
        case 10:
          this.guildItemList_.AddEntriesFrom(input, DonateGuildResponse._repeated_guildItemList_codec);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
