// Decompiled with JetBrains decompiler
// Type: Protos.UseRewardChestItemResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class UseRewardChestItemResponse : 
  IMessage<UseRewardChestItemResponse>,
  IMessage,
  IEquatable<UseRewardChestItemResponse>,
  IDeepCloneable<UseRewardChestItemResponse>
{
  private static readonly MessageParser<UseRewardChestItemResponse> _parser = new MessageParser<UseRewardChestItemResponse>((Func<UseRewardChestItemResponse>) (() => new UseRewardChestItemResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ListFieldNumber = 1;
  private ItemList list_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<UseRewardChestItemResponse> Parser
  {
    get => UseRewardChestItemResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UseRewardChestItemResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public UseRewardChestItemResponse()
  {
  }

  [DebuggerNonUserCode]
  public UseRewardChestItemResponse(UseRewardChestItemResponse other)
    : this()
  {
    this.list_ = other.list_ != null ? other.list_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UseRewardChestItemResponse Clone() => new UseRewardChestItemResponse(this);

  [DebuggerNonUserCode]
  public ItemList List
  {
    get => this.list_;
    set => this.list_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UseRewardChestItemResponse);

  [DebuggerNonUserCode]
  public bool Equals(UseRewardChestItemResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.List, (object) other.List) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.list_ != null)
      hashCode ^= this.List.GetHashCode();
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
    if (this.list_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.List);
    }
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
    int size = 0;
    if (this.list_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.List);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UseRewardChestItemResponse other)
  {
    if (other == null)
      return;
    if (other.list_ != null)
    {
      if (this.list_ == null)
        this.List = new ItemList();
      this.List.MergeFrom(other.List);
    }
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
          if (this.list_ == null)
            this.List = new ItemList();
          input.ReadMessage((IMessage) this.List);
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
