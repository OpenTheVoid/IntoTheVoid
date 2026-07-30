// Decompiled with JetBrains decompiler
// Type: Protos.PlacementOfFurnitureResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlacementOfFurnitureResponse : 
  IMessage<PlacementOfFurnitureResponse>,
  IMessage,
  IEquatable<PlacementOfFurnitureResponse>,
  IDeepCloneable<PlacementOfFurnitureResponse>
{
  private static readonly MessageParser<PlacementOfFurnitureResponse> _parser = new MessageParser<PlacementOfFurnitureResponse>((Func<PlacementOfFurnitureResponse>) (() => new PlacementOfFurnitureResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int ItemFieldNumber = 2;
  private FurnitureItem item_;

  [DebuggerNonUserCode]
  public static MessageParser<PlacementOfFurnitureResponse> Parser
  {
    get => PlacementOfFurnitureResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlacementOfFurnitureResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlacementOfFurnitureResponse()
  {
  }

  [DebuggerNonUserCode]
  public PlacementOfFurnitureResponse(PlacementOfFurnitureResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.item_ = other.item_ != null ? other.item_.Clone() : (FurnitureItem) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlacementOfFurnitureResponse Clone() => new PlacementOfFurnitureResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public FurnitureItem Item
  {
    get => this.item_;
    set => this.item_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlacementOfFurnitureResponse);

  [DebuggerNonUserCode]
  public bool Equals(PlacementOfFurnitureResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this.Item, (object) other.Item) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.item_ != null)
      hashCode ^= this.Item.GetHashCode();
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
    if (this.item_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Item);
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
    if (this.item_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Item);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlacementOfFurnitureResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.item_ != null)
    {
      if (this.item_ == null)
        this.Item = new FurnitureItem();
      this.Item.MergeFrom(other.Item);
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 18:
          if (this.item_ == null)
            this.Item = new FurnitureItem();
          input.ReadMessage((IMessage) this.Item);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
