using System.Text.Json;
using System.Text.Json.Serialization;

namespace HeiBan.Windows.Models;

/// <summary>
/// HeiBan 根文件結構 (依據 DOCUMENT_SCHEMA_CONTRACT.md v1.0.0)
/// 保留未知欄位；跨平台功能相容性需依移植清單驗收
/// </summary>
public sealed class HeiBanDocument
{
    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal HeiBanDocument Snapshot() { var copy=(HeiBanDocument)MemberwiseClone();copy.Board=Board.Snapshot();copy.Objects=Objects.Select(o=>o.Snapshot()).ToList();copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy; }

    [JsonPropertyName("schemaVersion")]
    public string SchemaVersion { get; set; } = "1.0.0";

    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.0";

    [JsonPropertyName("board")]
    public BoardMetadata Board { get; set; } = new();

    [JsonPropertyName("objects")]
    public List<BoardObject> Objects { get; set; } = [];

    [JsonPropertyName("exportedAt")]
    public string ExportedAt { get; set; } = DateTime.UtcNow.ToString("o");

    /// <summary>
    /// 未知擴充欄位無損保留 (防未來版本資料丟失)
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtraFields { get; set; }
}

/// <summary>
/// 黑板畫布全域元資料
/// </summary>
public sealed class BoardMetadata
{
    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal BoardMetadata Snapshot() { var copy=(BoardMetadata)MemberwiseClone();copy.Pins=Pins?.Select(p=>p.Snapshot()).ToList();copy.Pages=Pages?.Select(p=>p.Snapshot()).ToList();copy.CollaboratorIds=CollaboratorIds?.ToList();copy.MemberRoles=MemberRoles is null?null:new(MemberRoles);copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("title")]
    public string Title { get; set; } = "未命名黑板";

    [JsonPropertyName("ownerId")]
    public string OwnerId { get; set; } = "local_user";

    [JsonPropertyName("ownerName")]
    public string OwnerName { get; set; } = "本機使用者";

    [JsonPropertyName("ownerPhoto")]
    public string? OwnerPhoto { get; set; }

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor { get; set; } = "#172e25";

    [JsonPropertyName("gridStyle")]
    public string GridStyle { get; set; } = "dots"; // grid, dots, lines, staff, blank

    [JsonPropertyName("boardTheme")]
    public string BoardTheme { get; set; } = "blackboard"; // blackboard, dark, whiteboard, slate

    [JsonPropertyName("canvasMode")]
    public string? CanvasMode { get; set; } = "infinite"; // infinite, fixed, notebook

    [JsonPropertyName("canvasPreset")]
    public string? CanvasPreset { get; set; } = "infinite";

    [JsonPropertyName("canvasWidth")]
    public double? CanvasWidth { get; set; }

    [JsonPropertyName("canvasHeight")]
    public double? CanvasHeight { get; set; }

    [JsonPropertyName("pins")]
    public List<BoardPin>? Pins { get; set; }

    [JsonPropertyName("pages")] public List<BoardPage>? Pages { get; set; }
    [JsonPropertyName("activePageId")] public string? ActivePageId { get; set; }
    [JsonPropertyName("gridColor")] public string? GridColor { get; set; }
    [JsonPropertyName("coverStyle")] public string? CoverStyle { get; set; }
    [JsonPropertyName("orientation")] public string? Orientation { get; set; }
    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }

    [JsonPropertyName("itemCount")]
    public int? ItemCount { get; set; }

    [JsonPropertyName("revision")]
    public int Revision { get; set; } = 1;

    [JsonPropertyName("collaboratorIds")]
    public List<string>? CollaboratorIds { get; set; }

    [JsonPropertyName("memberRoles")]
    public Dictionary<string, string>? MemberRoles { get; set; }

    [JsonPropertyName("source")]
    public string? Source { get; set; } = "local"; // local, cloud

    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");

    [JsonPropertyName("updatedAt")]
    public string UpdatedAt { get; set; } = DateTime.UtcNow.ToString("o");

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtraFields { get; set; }
}

/// <summary>
/// 黑板向量幾何、手寫筆跡、便簽與文字物件
/// </summary>
public sealed class BoardObject
{
    // Transient broad-phase invalidation, not a document revision. Public setters also cover direct
    // in-transaction edits; snapshot copies the counter, while new deserialization rebuilds the index.
    [JsonIgnore] internal ulong RenderBoundsVersion { get; private set; }
    private void SetBoundsValue(ref double field,double value)
    {var changed=!field.Equals(value);field=value;if(changed)unchecked{RenderBoundsVersion++;}}
    private void SetBoundsValue(ref string? field,string? value)
    {if(field==value)return;field=value;unchecked{RenderBoundsVersion++;}}
    private double _x,_y,_width,_height,_previewOffsetX,_previewOffsetY,_strokeWidth=2;
    private string? _type="stroke",_extension;
    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal BoardObject Snapshot()
    {
        var copy=CopyMetadata();
        // Unencoded ink must be isolated too: a worker/undo snapshot must not own
        // the live editor's mutable samples. Encoding is deferred to file exchange.
        copy._parsedPoints=_pointsPendingEncoding?_parsedPoints?.Select(point=>point.Snapshot()).ToList():null;
        return copy;
    }
    internal BoardObject CreateErasedFragment(List<InkPoint> owned)
    {
        // The split already produced world-space samples. Copying the source
        // stroke first would clone its entire point list for every fragment.
        var copy=CopyMetadata();
        copy.Id=Guid.NewGuid().ToString();
        copy.Rotation=0;
        copy.FlipX=copy.FlipY=false;
        copy.SetOwnedInkPoints(owned);
        var box=Engine.VectorMath.ComputeBoundingBox(owned,StrokeWidth);
        copy.X=box.MinX;copy.Y=box.MinY;copy.Width=box.Width;copy.Height=box.Height;
        return copy;
    }
    private BoardObject CopyMetadata()
    {
        var copy=(BoardObject)MemberwiseClone();
        copy.PreviewOffsetX=copy.PreviewOffsetY=0;copy.RichTextSpans=RichTextSpans?.Select(span=>span.Snapshot()).ToList();copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy;
    }

    // Matches the existing Mac v1 optional name field; identifiers remain unchanged.
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    // A pen stroke straightened on release shares the same geometry as a line tool object.
    [JsonPropertyName("isFreehandInk")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsFreehandInk { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("boardId")]
    public string BoardId { get; set; } = string.Empty;

    /// <summary>
    /// 物件型別：stroke, highlighter, paint, curve, rect, circle, triangle, diamond, arrow, line, star, text, sticky, image, pin
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get=>_type!; set=>SetBoundsValue(ref _type,value); }

    [JsonPropertyName("x")]
    public double X { get=>_x; set=>SetBoundsValue(ref _x,value); }

    [JsonPropertyName("y")]
    public double Y { get=>_y; set=>SetBoundsValue(ref _y,value); }

    [JsonPropertyName("width")]
    public double Width { get=>_width; set=>SetBoundsValue(ref _width,value); }

    [JsonPropertyName("height")]
    public double Height { get=>_height; set=>SetBoundsValue(ref _height,value); }

    [JsonPropertyName("x1")]
    public double? X1 { get; set; }

    [JsonPropertyName("y1")]
    public double? Y1 { get; set; }

    [JsonPropertyName("x2")]
    public double? X2 { get; set; }

    [JsonPropertyName("y2")]
    public double? Y2 { get; set; }

    [JsonPropertyName("extension")]
    public string? Extension { get=>_extension; set=>SetBoundsValue(ref _extension,value); } // none, start, end, both

    /// <summary>
    /// 筆跡點 JSON 字串 (序列化之 Point[] 陣列，含座標與壓感)
    /// </summary>
    [JsonPropertyName("points")]
    public string? Points
    {
        // Preserve the v1 embedded JSON-string contract at serialization/export
        // boundaries. Drawing, undo accounting and geometry keys never read it.
        get
        {
            if(_pointsPendingEncoding)
            {
                using var trace=Diagnostics.InputLatencyTrace.Measure(Diagnostics.InputStage.InkEncode);
                _points=JsonSerializer.Serialize(_parsedPoints,Engine.DocumentCodec.Options);_pointsPendingEncoding=false;
            }
            return _points;
        }
        set { _points=value;_parsedPoints=null;_pendingPointBytes=0;_pointsPendingEncoding=false; }
    }
    [JsonIgnore] public double PreviewOffsetX { get=>_previewOffsetX; internal set=>SetBoundsValue(ref _previewOffsetX,value); }
    [JsonIgnore] public double PreviewOffsetY { get=>_previewOffsetY; internal set=>SetBoundsValue(ref _previewOffsetY,value); }
    private string? _points;
    private List<InkPoint>? _parsedPoints;
    private long _pendingPointBytes;
    private bool _pointsPendingEncoding;
    [JsonIgnore] public object PointsCacheKey => (object?)_parsedPoints??_points??string.Empty;
    [JsonIgnore] internal string? EncodedPoints => _points;
    [JsonIgnore] internal bool HasStoredPoints => _points is not null||_pointsPendingEncoding;
    [JsonIgnore] internal long EstimatedPointBytes => _points is null?_pendingPointBytes:24+_points.Length*2L;
    public void SetCompletedInkPoints(IReadOnlyList<InkPoint> points)
    {
        // Own samples before the collector reuses its list. Do not turn them
        // into JSON while the UI needs to accept the next stroke.
        var owned=points.Select(point=>point.Snapshot()).ToList();
        SetOwnedInkPoints(owned);
    }
    internal void SetOwnedInkPoints(List<InkPoint> owned)
    {
        // Eraser fragments already own their samples. Snapshot() deep-copies an
        // unencoded list, preserving worker/undo isolation and unknown fields.
        _points=null;_parsedPoints=owned;_pointsPendingEncoding=true;
        // Conservative history budgeting without reflection/serialization per
        // sample on every pen-up. Include extension payloads, which can be large.
        _pendingPointBytes=32+owned.Count*512L;
        foreach(var point in owned)if(point.ExtraFields is { } fields)
            foreach(var field in fields)_pendingPointBytes+=64+field.Key.Length*2L+field.Value.GetRawText().Length*2L;
    }
    [JsonIgnore]
    public IReadOnlyList<InkPoint> ParsedPoints => _parsedPoints ??= string.IsNullOrWhiteSpace(_points)
        ? [] : JsonSerializer.Deserialize<List<InkPoint>>(_points) ?? [];
    [JsonIgnore]
    public bool IsErasable => Type is "stroke" or "pen" or "highlighter" or "paint" or "curve"
        or "rect" or "circle" or "triangle" or "quadrilateral" or "diamond" or "line" or "arrow" or "star" or "pentagon" or "arc" or "tape";

    [JsonPropertyName("strokeColor")]
    public string StrokeColor { get; set; } = "#ffffff";

    [JsonPropertyName("fillColor")]
    public string FillColor { get; set; } = "none";

    [JsonPropertyName("strokeWidth")]
    public double StrokeWidth { get=>_strokeWidth; set=>SetBoundsValue(ref _strokeWidth,value); }

    [JsonPropertyName("lineStyle")]
    public string LineStyle { get; set; } = "solid"; // solid, dashed

    [JsonPropertyName("opacity")]
    public double Opacity { get; set; } = 1.0;

    [JsonPropertyName("rotation")]
    public double Rotation { get=>_rotation; set=>SetBoundsValue(ref _rotation,value); }
    private double _rotation;
    private bool _flipX,_flipY;

    [JsonPropertyName("flipX"), JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public bool FlipX { get=>_flipX; set { if(_flipX!=value){_flipX=value;RenderBoundsVersion++;} } }
    [JsonPropertyName("flipY"), JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)]
    public bool FlipY { get=>_flipY; set { if(_flipY!=value){_flipY=value;RenderBoundsVersion++;} } }
    [JsonIgnore] public bool HasOrientationTransform => Rotation!=0||FlipX||FlipY;

    [JsonPropertyName("zIndex")]
    public int ZIndex { get; set; } = 0;

    [JsonPropertyName("fillOpacity")] public double? FillOpacity { get; set; }
    [JsonPropertyName("arrowHeadLength")] public double? ArrowHeadLength { get; set; }
    [JsonPropertyName("arrowHeadWidth")] public double? ArrowHeadWidth { get; set; }
    [JsonPropertyName("solidArrow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SolidArrow { get; set; }

    [JsonPropertyName("brushKind")] public string? BrushKind { get; set; }
    [JsonPropertyName("isRevealed")] public bool? IsRevealed { get; set; }
    [JsonPropertyName("tapeStyle")] public string? TapeStyle { get; set; }

    // === 圓弧與圓規欄位 (W-N04, 對齊 Mac schema) ===
    [JsonPropertyName("arcRadius")] public double? ArcRadius { get; set; }
    [JsonPropertyName("arcStartAngle")] public double? ArcStartAngle { get; set; }
    [JsonPropertyName("arcSweepAngle")] public double? ArcSweepAngle { get; set; }
    // === 文字與富文本欄位 ===
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("fontSize")]
    public double? FontSize { get; set; } = 18.0;

    [JsonPropertyName("fontFamily")]
    public string? FontFamily { get; set; } = "Segoe UI Variable, Microsoft JhengHei";

    [JsonPropertyName("align")]
    public string? Align { get; set; } = "left";

    [JsonPropertyName("textDirection")]
    public string? TextDirection { get; set; }
    [JsonPropertyName("textVerticalAlignment")]
    public string? TextVerticalAlignment { get; set; }

    [JsonPropertyName("textBorderColor")]
    public string? TextBorderColor { get; set; }
    [JsonPropertyName("textBorderWidth")]
    public double? TextBorderWidth { get; set; }
    [JsonPropertyName("textBorderStyle")]
    public string? TextBorderStyle { get; set; }

    [JsonPropertyName("isBold")]
    public bool? IsBold { get; set; }

    [JsonPropertyName("isItalic")]
    public bool? IsItalic { get; set; }

    [JsonPropertyName("isUnderline")]
    public bool? IsUnderline { get; set; }

    [JsonPropertyName("isStrikethrough")]
    public bool? IsStrikethrough { get; set; }

    [JsonPropertyName("highlightColor")]
    public string? HighlightColor { get; set; }

    [JsonPropertyName("richTextSpans")]
    public List<TextSpan>? RichTextSpans { get; set; }

    // === 便簽風格 ===
    [JsonPropertyName("stickyStyle")]
    public string? StickyStyle { get; set; } // classic, washi, cat, notebook, grid, soft

    // === 漸層支援 ===
    [JsonPropertyName("fillGradientStart")]
    public string? FillGradientStart { get; set; }

    [JsonPropertyName("fillGradientEnd")]
    public string? FillGradientEnd { get; set; }

    // === 圖片與非破壞性 8 向裁切 ===
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }

    [JsonPropertyName("originalImageUrl")]
    public string? OriginalImageUrl { get; set; }

    [JsonPropertyName("originalWidth")]
    public double? OriginalWidth { get; set; }

    [JsonPropertyName("originalHeight")]
    public double? OriginalHeight { get; set; }

    [JsonPropertyName("cropX")]
    public double? CropX { get; set; }

    [JsonPropertyName("cropY")]
    public double? CropY { get; set; }

    [JsonPropertyName("cropWidth")]
    public double? CropWidth { get; set; }

    [JsonPropertyName("cropHeight")]
    public double? CropHeight { get; set; }

    // === 多頁筆記本關聯 ===
    [JsonPropertyName("pageId")]
    public string? PageId { get; set; }

    // === 狀態與擁有者 ===
    [JsonPropertyName("isLocked")]
    public bool? IsLocked { get; set; }

    [JsonPropertyName("isVisible")]
    public bool? IsVisible { get; set; } = true;

    [JsonPropertyName("createdBy")]
    public string CreatedBy { get; set; } = "local_user";

    [JsonPropertyName("creatorName")]
    public string? CreatorName { get; set; }

    [JsonPropertyName("updatedAt")]
    public string UpdatedAt { get; set; } = DateTime.UtcNow.ToString("o");

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtraFields { get; set; }
}

/// <summary>
/// 畫布實體圖釘
/// </summary>
public sealed class BoardPin
{
    [JsonPropertyName("color")] public string? Color {get;set;}
    [JsonPropertyName("textColor")] public string? TextColor {get;set;}
    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal BoardPin Snapshot() { var copy=(BoardPin)MemberwiseClone();copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy; }

    [JsonPropertyName("isWorldSpace")] public bool? IsWorldSpace { get; set; } = true;
    [JsonExtensionData] public Dictionary<string, JsonElement>? ExtraFields { get; set; }
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("boardId")]
    public string BoardId { get; set; } = string.Empty;

    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "重要圖釘";

    [JsonPropertyName("zoom")]
    public double Zoom { get; set; } = 1.0;

    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
}

/// <summary>
/// 手寫筆壓感點資料結構
/// </summary>
public sealed class InkPoint
{
    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal InkPoint Snapshot() { var copy=(InkPoint)MemberwiseClone();copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy; }

    [JsonExtensionData] public Dictionary<string, JsonElement>? ExtraFields { get; set; }
    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }

    [JsonPropertyName("pressure")]
    public double Pressure { get; set; } = 0.5;

    [JsonPropertyName("tiltX")]
    public double? TiltX { get; set; }

    [JsonPropertyName("tiltY")]
    public double? TiltY { get; set; }

    public InkPoint() { }

    public InkPoint(double x, double y, double pressure = 0.5)
    {
        X = x;
        Y = y;
        Pressure = pressure;
    }
}

/// <summary>
/// 富文本段落格式
/// </summary>
public sealed class TextSpan
{
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; set; }
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; set; }

    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal TextSpan Snapshot() { var copy=(TextSpan)MemberwiseClone();copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy; }

    [JsonExtensionData] public Dictionary<string, JsonElement>? ExtraFields { get; set; }
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("isBold")]
    public bool? IsBold { get; set; }

    [JsonPropertyName("isItalic")]
    public bool? IsItalic { get; set; }

    [JsonPropertyName("isUnderline")]
    public bool? IsUnderline { get; set; }

    [JsonPropertyName("isStrikethrough")]
    public bool? IsStrikethrough { get; set; }

    [JsonPropertyName("highlightColor")]
    public string? HighlightColor { get; set; }

    [JsonPropertyName("color")]
    public string? Color { get; set; }
}

/// <summary>
/// 視圖轉換狀態 (世界座標 <-> 螢幕座標)
/// </summary>
public sealed class ViewportTransform
{
    public double X { get; set; } = 0.0;
    public double Y { get; set; } = 0.0;
    public double Zoom { get; set; } = 1.0;

    public InkPoint ScreenToWorld(double screenX, double screenY) =>
        new((screenX - X) / Zoom, (screenY - Y) / Zoom);

    public InkPoint WorldToScreen(double worldX, double worldY) =>
        new(worldX * Zoom + X, worldY * Zoom + Y);

    public void ZoomAt(double screenX,double screenY,double wheelDelta)
    {
        var anchor=ScreenToWorld(screenX,screenY);
        Zoom=Math.Clamp(Zoom*Math.Pow(1.1,wheelDelta/120),.05,8);
        X=screenX-anchor.X*Zoom;Y=screenY-anchor.Y*Zoom;
    }
}

public sealed class BoardPage
{
    // Immutable payload strings are shared; mutable collections belong to this snapshot.
    internal BoardPage Snapshot() { var copy=(BoardPage)MemberwiseClone();copy.ExtraFields=Engine.DocumentSnapshot.CopyFields(ExtraFields);return copy; }

    [JsonPropertyName("id")] public string Id { get; set; } = Guid.NewGuid().ToString();
    [JsonPropertyName("title")] public string Title { get; set; } = "第 1 頁";
    [JsonPropertyName("index")] public int Index { get; set; }
    [JsonPropertyName("createdAt")] public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
    [JsonPropertyName("updatedAt")] public string UpdatedAt { get; set; } = DateTime.UtcNow.ToString("o");
    [JsonExtensionData] public Dictionary<string, JsonElement>? ExtraFields { get; set; }
}
