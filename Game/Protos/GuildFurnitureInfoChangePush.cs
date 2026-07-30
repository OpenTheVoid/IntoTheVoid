// Decompiled with JetBrains decompiler
// Type: Protos.GuildFurnitureInfoChangePush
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

public sealed class GuildFurnitureInfoChangePush : 
  IMessage<GuildFurnitureInfoChangePush>,
  IMessage,
  IEquatable<GuildFurnitureInfoChangePush>,
  IDeepCloneable<GuildFurnitureInfoChangePush>
{
  private static readonly MessageParser<GuildFurnitureInfoChangePush> _parser = new MessageParser<GuildFurnitureInfoChangePush>((Func<GuildFurnitureInfoChangePush>) (() => new GuildFurnitureInfoChangePush()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private int type_;
  public const int ItemFieldNumber = 2;
  private FurnitureItem item_;
  public const int GuildItemListFieldNumber = 3;
  private static readonly FieldCodec<GuildItem> _repeated_guildItemList_codec = FieldCodec.ForMessage<GuildItem>(26U, GuildItem.Parser);
  private readonly RepeatedField<GuildItem> guildItemList_ = new RepeatedField<GuildItem>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildFurnitureInfoChangePush> Parser
  {
    get => GuildFurnitureInfoChangePush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[65];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildFurnitureInfoChangePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildFurnitureInfoChangePush()
  {
  }

  [DebuggerNonUserCode]
  public GuildFurnitureInfoChangePush(GuildFurnitureInfoChangePush other)
    : this()
  {
    this.type_ = other.type_;
    this.item_ = other.item_ != null ? other.item_.Clone() : (FurnitureItem) null;
    this.guildItemList_ = other.guildItemList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildFurnitureInfoChangePush Clone() => new GuildFurnitureInfoChangePush(this);

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public FurnitureItem Item
  {
    get => this.item_;
    set => this.item_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildItem> GuildItemList => this.guildItemList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildFurnitureInfoChangePush);

  [DebuggerNonUserCode]
  public bool Equals(GuildFurnitureInfoChangePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && object.Equals((object) this.Item, (object) other.Item) && this.guildItemList_.Equals(other.guildItemList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Type != 0)
      num ^= this.Type.GetHashCode();
    if (this.item_ != null)
      num ^= this.Item.GetHashCode();
    int hashCode = num ^ this.guildItemList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Type);
    }
    if (this.item_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Item);
    }
    this.guildItemList_.WriteTo(output, GuildFurnitureInfoChangePush._repeated_guildItemList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Type != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.item_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Item);
    int size = num + this.guildItemList_.CalculateSize(GuildFurnitureInfoChangePush._repeated_guildItemList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildFurnitureInfoChangePush other)
  {
    if (other == null)
      return;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.item_ != null)
    {
      if (this.item_ == null)
        this.Item = new FurnitureItem();
      this.Item.MergeFrom(other.Item);
    }
    this.guildItemList_.Add((IEnumerable<GuildItem>) other.guildItemList_);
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
          this.Type = input.ReadInt32();
          continue;
        case 18:
          if (this.item_ == null)
            this.Item = new FurnitureItem();
          input.ReadMessage((IMessage) this.Item);
          continue;
        case 26:
          this.guildItemList_.AddEntriesFrom(input, GuildFurnitureInfoChangePush._repeated_guildItemList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
