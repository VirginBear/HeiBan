# Windows 1.1.7 → MacBook 開發交接

2026-12-30 · 建議第一批只做「文字片段無損往返」及「編輯範圍」。先把混合字級的文件來回存對，再改工具列。Mac 版本號仍由使用者決定。

| 基準 | 用途 |
|---|---|
| [Mac 1.0.18，build 20261029.1](../../macos/Release.json) · [6d74d15](https://github.com/VirginBear/HeiBan/commit/6d74d15) | GitHub main 最近一次 Mac 變更。先看[現況](../../macos/docs/development/CURRENT_STATUS.zh-TW.md)、[架構](../../macos/docs/development/ARCHITECTURE.zh-TW.md)、[問題](../../macos/docs/development/ISSUE_HISTORY.zh-TW.md)、[決策](../../macos/docs/development/DECISIONS.zh-TW.md)。MacBook 本機未推送的修改不在這次比對範圍。 |
| Windows 1.1.7 · [0f06e57](https://github.com/VirginBear/HeiBan/commit/0f06e57) → [d8ff50d](https://github.com/VirginBear/HeiBan/commit/d8ff50d) | 前者是停筆、擦除與文字試用版，後者才是商店封裝來源。以後者的互動為準。[封裝與測量](STORE_RELEASE_1.1.7_2026-12-22.zh-TW.md)和[雜湊](STORE_ARTIFACTS_1.1.7.0_2026-12-22.json)隨 Git 同步。 |
| [共用文件契約](../../docs/DOCUMENT_SCHEMA_CONTRACT.md) | 作品 schema 仍為 1.0.0。請勿把 App 版號寫成 schema。平台各自實作，僅共用欄位、操作語意及測試案例。 |

## MacBook 開工

從專案根目錄先看 git status -sb，保留未提交內容。工作樹乾淨且可快轉時執行下列指令。若分支已分歧，先比對本機提交，不要強制覆蓋。

~~~sh
git fetch origin main
git log --left-right --oneline HEAD...origin/main
git switch main
git merge --ff-only origin/main
git log -1 --oneline -- macos
git merge-base --is-ancestor d8ff50d HEAD
~~~

最後一行退出碼應為 0。讀根目錄 AGENTS.md 和 docs/DEVELOPMENT_INDEX.zh-TW.md。開始 Mac 實作時以 python3 macos/scripts/new_dev_entry.py --title "跨平台文字片段與編輯範圍" 建立日誌。下列是靜態比對和待開發項目，本批未執行 Swift 建置或 Mac 驗收。

## 第一批　讓文件可安全來回存取

**最容易遺漏的是文字片段層級。** [BoardTypes.swift](../../macos/Sources/HeiBanCore/Models/BoardTypes.swift) 的 BoardObject 已有 extraFields，但 TextSpan 目前只有文字、粗斜體、底線、刪除線、顏色及標記色。[Windows TextSpan](../HeiBan.Windows.Core/Models/BoardModels.cs) 另有 fontFamily、fontSize 和 JsonExtensionData。光保留物件上的未知欄位，無法保證重新編碼後仍保有每一段的字型。

1. 從 [DocumentMigration.swift](../../macos/Sources/HeiBanCore/Models/DocumentMigration.swift) 的 HeiBanDocumentCodec 測解碼再編碼。補足片段可選欄位與未知欄位保存。缺字型採本機替代顯示，存回時保留原始字型名稱。字級以文件座標儲存，縮放與 Retina 倍率只影響顯示。
2. 再檢查 [BoardEngine+TextEditing.swift](../../macos/Sources/HeiBanCore/Engine/BoardEngine+TextEditing.swift) 的 beginEditingText、normalizedRichTextSpans、commitInlineTextEntry 和 [InlineTextEditor.swift](../../macos/Sources/HeiBanMac/Views/InlineTextEditor.swift) 的 makeAttributedString、extractSpans。分割片段時保留未編輯屬性，合併時連未知欄位也要相等。不要用 Swift 字元數直接索引 NSTextView 的 UTF-16 NSRange。
3. 核對 [BoardExporter.swift](../../macos/Sources/HeiBanCore/Engine/BoardExporter.swift)、畫面與重開結果。以新建測試文件的文字物件代入以下欄位。這是局部 JSON，xHandoffProbe 是用來檢查遺失的測試值，請勿新增為正式欄位。

~~~json
{
  "text": "甲😀乙\n丙",
  "fontSize": 18,
  "textDirection": "vertical-rl",
  "textVerticalAlignment": "center",
  "textBorderStyle": "dashed",
  "textBorderWidth": 2,
  "textBorderColor": "#39735A",
  "richTextSpans": [
    { "text": "甲😀", "fontFamily": "Segoe UI", "fontSize": 24, "color": "#EF4444", "xHandoffProbe": { "keep": true } },
    { "text": "乙\n丙", "isBold": true, "highlightColor": "#FDE68A" }
  ]
}
~~~

**通過條件**　用副本跑 Windows → Mac → Windows。分別做「只開檔就另存」、「只改第二段」、「取消後重開」、「修改後復原與重做」。串接片段須等於 text，第一段含 emoji 和測試值不得變動。第二段未設定字級時繼承 18。相同案例再用便條紙重跑。未支援呈現的欄位也要原樣保留。

| 其他要保留的欄位 | 比對方式 |
|---|---|
| textDirection、textVerticalAlignment、align、textBorderColor／Width／Style | 預設 horizontal-tb、top。直排由上而下、由右換欄。左右對齊值 justify。邊框向內繪製，不可為了排版改寫原文字。 |
| flipX、flipY | 先以物件中心翻轉再旋轉。匯入圖、裁切圖與有旋轉的圖形要同時驗證顯示、命中和輸出。 |
| solidArrow、arrowHeadLength／Width | 新實心箭頭無中縫，尾桿不寬於頭部底邊，舊箭頭沒有旗標時維持原樣。 |
| isFreehandInk | 清除筆跡可刪帶 true 的手繪直線。未標記舊線、幾何直線、圖片與鎖定物件必須保留。 |

## 第二批　文字與便條紙共用編輯器

Mac 已用 NSTextView。現有 Coordinator.apply 依 all: 指令決定整框，零長度選區改 typingAttributes。請改成下表的判斷。Windows 參考 [FormatPage](../HeiBan.Windows/Views/TextDraftEditor.FormatPage.cs)、[草稿讀寫](../HeiBan.Windows/Views/TextDraftEditor.cs)、[排版預覽](../HeiBan.Windows/Views/TextDraftEditor.LayoutPreview.cs)、[原生測試](../HeiBan.Windows/MainWindow.ScreenText.Validation.cs)。

| 操作 | 應有結果 |
|---|---|
| 空框選字色再輸入，按 Return 換行 | 初始有焦點及可見插入點，首字用所選格式，游標到下一行。空框才只改輸入屬性。 |
| 反白兩字再點選色票、字型、大小 | 即時只改兩字。工具列取得焦點時保留選區，色輪拖動只處理最新待更新顏色，離開前套用最後值。 |
| 已有文字但無反白 | 整框立即套用所選屬性，保留其他屬性及原插入點。不要顯示手動範圍切換或額外確認。 |
| 改高亮、紙色、對齊 | 高亮跟隨反白規則。背景與方塊對齊屬於整框。排版預覽可直排，Windows 原生輸入仍橫排。 |
| 同工具點原件或用選取雙擊，點空白完成，Esc 取消 | 不生成重疊副本。完成一次只新增一筆文件復原，取消不改原件。組字時尊重輸入法的 Return、Esc 和候選字，不搶先切工具。 |
| 一般與螢幕畫布，文字及便條紙各跑一次 | 上下停靠保持細長單排，側邊採窄欄。排版與外觀按需展開，不重疊浮窗。Windows 主頁內容量到 40 DIP，新文字框 340 × 140，Mac 以實際可讀性和點數調整。 |

入口從 [ToolbarView](../../macos/Sources/HeiBanMac/Views/ToolbarView.swift)、[螢幕控制列](../../macos/Sources/HeiBanMac/ScreenAnnotation/ScreenAnnotationControls.swift) 接到同一組格式命令。保留既有視窗穿透、焦點與多顯示器行為。驗收包含繁中組字、英文、emoji、從外部 ⌘V 貼純文字、字型缺失及四邊停靠。鎖定的文字不可進入編輯。

## 第三批　停筆、擦除與切換

- [NativePointerSurface.scheduleHold](../../macos/Sources/HeiBanMac/Views/NativePointerSurface.swift) 目前已有三種筆刷與 1 秒計時。[BoardEngine+Drawing](../../macos/Sources/HeiBanCore/Engine/BoardEngine+Drawing.swift) 已有 snappedShape 和幾何物件提交。保留原本獨立圖形工具，手繪改成 Windows 的停筆預覽及筆跡語意，避免清除筆跡漏掉已辨識的框或誤刪幾何物件。
- 對照 [HeldInk](../HeiBan.Windows.Core/Engine/HeldInk.cs) 與 [HeldInkChecks](../HeiBan.Windows.Core.Tests/HeldInkChecks.cs)。鋼筆、螢光筆、油漆筆刷停約 0.5 秒，先判直線，再判閉合的方框、圓和三角形。以畫面 12 點作為初始移動容許值，超過就恢復原始採樣、重新計時。只在放開時提交一筆。不要把閉合筆跡轉成圖形工具物件。兩種畫布共用判斷。
- 擦除從 [EraserToolEngine](../../macos/Sources/HeiBanCore/Engine/EraserToolEngine.swift) 與 [StrokePreviewStore](../../macos/Sources/HeiBanCore/Engine/StrokePreviewStore.swift) 開始。參考 [候選索引](../HeiBan.Windows.Core/Engine/EraserCandidateIndex.cs)、[擦除復原](../HeiBan.Windows.Core/Engine/EditorSession.EraseHistory.cs)、[螢幕重繪](../HeiBan.Windows/ScreenAnnotation/ScreenAnnotationWindow.EraseDamage.cs)。先量手勢開始、首次預覽、提交各段，再決定索引和局部重繪。跨執行緒用快照，取消或換頁後丟棄過期結果。

### 跨版本待核對清單

下列依 Windows 發行紀錄整理，供查漏，不能據此認定 Mac 全部缺少。Mac 1.0.18 已有選取、雷射、藤條常駐，45° 板擦、雷射按住顯示與四向圖層移動，先做回歸。

| Windows | MacBook 端核對項目 |
|---|---|
| [1.1.0](STORE_LISTING_UPDATE_1.1.0_2026-11-01.zh-TW.md) · [1.1.1](STORE_LISTING_UPDATE_1.1.1_2026-11-02.zh-TW.md) | 右鍵長按輪盤，短按保留原選單。有限畫布整頁截圖、無邊界框選複製和成功提示。重疊物件取最上層、累加選取採 Mac 慣用修飾鍵，藤條可靜音。 |
| [1.1.2](STORE_LISTING_UPDATE_1.1.2_2026-11-04.zh-TW.md) · [1.1.3](STORE_LISTING_UPDATE_1.1.3_2026-11-08.zh-TW.md) | 操作模式輪盤需在 Mac 另評估事件權限與穿透，不能攔截其他 App 的一般右鍵。彩色／原版圖示、大小、六色快選與排序、Shift 正形、尺端伸縮、藤條連敲。 |
| [1.1.4](STORE_LISTING_UPDATE_1.1.4_2026-11-14.zh-TW.md) · [1.1.5](STORE_LISTING_UPDATE_1.1.5_2026-11-16.zh-TW.md) | 輪盤最終採固定格位，不交換工具。PDF 可見頁載入、翻轉、右鍵圖釘。清除本頁提供全部／僅筆跡／取消。核對垃圾桶保留期限與單件永久刪除，勿使用真實作品做清除試驗。 |
| [1.1.6](STORE_LISTING_UPDATE_1.1.6_2026-11-23.zh-TW.md) · [1.1.7](STORE_LISTING_UPDATE_1.1.7_2026-12-22.zh-TW.md) | 長圖拖入、貼上、方向資訊、解析度適應。螢幕畫布刪除已選物件、右側握把可拖走。文字、筆跡和效能依前述三批。 |

## 驗收和回報

取得本批測試授權後，在 Mac 專案根目錄執行 bash macos/scripts/run_checks.sh 與 python3 macos/scripts/check_localization.py，另做兩畫布實機測試。記錄機型、macOS、縮放、更新率、輸入裝置、Git SHA 和樣本數。不要把 Windows 毫秒數當作 Mac 成績。

- 按[體感檢測計畫](CANVAS_EXPERIENCE_PLAN_1.1.7.zh-TW.md)每形 20 次、負例 50 次，建議每形至少 18 次成功、負例至多誤判 1 次。測試快速轉角、直接放開、穿越舊筆跡、開口弧、尺規、取消與復原。
- 同機比較變更前後。300 字與 20,000 字各改色、改字級 40 次。兩畫布各切工具 40 次。5,000 物件測首次擦除結果 20 次。列出 P50、P95 和最慢案例。Windows 1.1.7 的 20,000 字改字級 P95 約 64 ms，仍有優化空間。同步方法耗時與實際畫面顯示延遲要分開報告。
- 回傳 Mac 的修改檔案、測試命令與結果、未完成項目、跨平台副本往返結果、十語手冊和開發日誌位置。開發期保留舊資料與版本號，待使用者決定進版及封裝。
