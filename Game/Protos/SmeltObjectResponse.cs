// Decompiled with JetBrains decompiler
// Type: Protos.SmeltObjectResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SmeltObjectResponse : 
  IMessage<SmeltObjectResponse>,
  IMessage,
  IEquatable<SmeltObjectResponse>,
  IDeepCloneable<SmeltObjectResponse>
{
  private static readonly MessageParser<SmeltObjectResponse> _parser = new MessageParser<SmeltObjectResponse>((Func<SmeltObjectResponse>) (() => new SmeltObjectResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DelItemsFieldNumber = 1;
  private ItemList delItems_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<SmeltObjectResponse> Parser => SmeltObjectResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SmeltObjectResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SmeltObjectResponse()
  {
  }

  [DebuggerNonUserCode]
  public SmeltObjectResponse(SmeltObjectResponse other)
    : this()
  {
    this.delItems_ = other.delItems_ != null ? other.delItems_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SmeltObjectResponse Clone() => new SmeltObjectResponse(this);

  [DebuggerNonUserCode]
  public ItemList DelItems
  {
    get => this.delItems_;
    set => this.delItems_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SmeltObjectResponse);

  [DebuggerNonUserCode]
  public bool Equals(SmeltObjectResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.DelItems, (object) other.DelItems) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.delItems_ != null)
      hashCode ^= this.DelItems.GetHashCode();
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
    if (this.delItems_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.DelItems);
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
    if (this.delItems_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.DelItems);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SmeltObjectResponse other)
  {
    if (other == null)
      return;
    if (other.delItems_ != null)
    {
      if (this.delItems_ == null)
        this.DelItems = new ItemList();
      this.DelItems.MergeFrom(other.DelItems);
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
          if (this.delItems_ == null)
            this.DelItems = new ItemList();
          input.ReadMessage((IMessage) this.DelItems);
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
