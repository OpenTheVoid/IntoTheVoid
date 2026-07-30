// Decompiled with JetBrains decompiler
// Type: Protos.GuildFurnitureBuildResponse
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

public sealed class GuildFurnitureBuildResponse : 
  IMessage<GuildFurnitureBuildResponse>,
  IMessage,
  IEquatable<GuildFurnitureBuildResponse>,
  IDeepCloneable<GuildFurnitureBuildResponse>
{
  private static readonly MessageParser<GuildFurnitureBuildResponse> _parser = new MessageParser<GuildFurnitureBuildResponse>((Func<GuildFurnitureBuildResponse>) (() => new GuildFurnitureBuildResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private long seqID_;
  public const int TypeFieldNumber = 2;
  private int type_;
  public const int InfoFieldNumber = 3;
  private GuildFurnitureBuildInfo info_;
  public const int GuildItemListFieldNumber = 4;
  private static readonly FieldCodec<GuildItem> _repeated_guildItemList_codec = FieldCodec.ForMessage<GuildItem>(34U, GuildItem.Parser);
  private readonly RepeatedField<GuildItem> guildItemList_ = new RepeatedField<GuildItem>();
  public const int UpdateInfoFieldNumber = 5;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildFurnitureBuildResponse> Parser
  {
    get => GuildFurnitureBuildResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GuildReflection.Descriptor.MessageTypes[63 /*0x3F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildFurnitureBuildResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildResponse()
  {
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildResponse(GuildFurnitureBuildResponse other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.type_ = other.type_;
    this.info_ = other.info_ != null ? other.info_.Clone() : (GuildFurnitureBuildInfo) null;
    this.guildItemList_ = other.guildItemList_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildResponse Clone() => new GuildFurnitureBuildResponse(this);

  [DebuggerNonUserCode]
  public long SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildItem> GuildItemList => this.guildItemList_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildFurnitureBuildResponse);

  [DebuggerNonUserCode]
  public bool Equals(GuildFurnitureBuildResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.Type == other.Type && object.Equals((object) this.Info, (object) other.Info) && this.guildItemList_.Equals(other.guildItemList_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SeqID != 0L)
      num ^= this.SeqID.GetHashCode();
    if (this.Type != 0)
      num ^= this.Type.GetHashCode();
    if (this.info_ != null)
      num ^= this.Info.GetHashCode();
    int hashCode = num ^ this.guildItemList_.GetHashCode();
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
    if (this.SeqID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.SeqID);
    }
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Type);
    }
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Info);
    }
    this.guildItemList_.WriteTo(output, GuildFurnitureBuildResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.SeqID);
    if (this.Type != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.info_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    int size = num + this.guildItemList_.CalculateSize(GuildFurnitureBuildResponse._repeated_guildItemList_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildFurnitureBuildResponse other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0L)
      this.SeqID = other.SeqID;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new GuildFurnitureBuildInfo();
      this.Info.MergeFrom(other.Info);
    }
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
        case 8:
          this.SeqID = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.Type = input.ReadInt32();
          continue;
        case 26:
          if (this.info_ == null)
            this.Info = new GuildFurnitureBuildInfo();
          input.ReadMessage((IMessage) this.Info);
          continue;
        case 34:
          this.guildItemList_.AddEntriesFrom(input, GuildFurnitureBuildResponse._repeated_guildItemList_codec);
          continue;
        case 42:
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
