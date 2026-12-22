# Windows 1.1.7 商店封裝 2026-12-22

開工 git status -sb 為 main，保留原有 CURRENT_STATUS、DEVELOPMENT_LOG、MARQUEE_AND_MANUAL_CLEANUP 修改與三份 YouTube 未追蹤文件。範圍為兩畫布的文字工具列、即時格式、游標、效能驗證與商店封裝，使用者自行上傳。

檢查共用 TextDraftEditor.FormatPage，主頁強制 260 高、三排 Flow 與手動範圍，兩宿主限寬 560。空選區只改插入點，色輪另有套用。RichEditBox 在 Loaded 前要求焦點且零內距與零框可能遮蔽游標。將改用原生焦點、編輯期框線與自適應工具列。

check-1 架構、語系、手冊、核心及最佳化通過。編譯 CS0165，字級失焦事件直接呼叫區域函式，在色票與筆刷初始化前擷取變數，導致 XAML 連帶失敗。改走 FormatReady 事件。

quick1 以 check-1/build 執行 dotnet build --no-restore（驗證設定）和隔離 --release-validation-output 模式。原生結果 success=true，主頁 40 DIP，兩萬字混合改字級與色彩 P95 77.4999 ms。包裝命令因無錯誤 txt 可讀回傳 1，原生結果另查 JSON。改為原生 Story 範圍，合併色輪待處理輸入，在提交前同步最後顏色。分別量 300 字與 20,000 字，不以方法時間代替螢幕延遲。

quick2 原生 JSON 通過，新增文字與便條紙空白焦點、單字改色、換行後游標位置測試後 check-2 九項全通過。準備以通過的工作樹封裝，保留既有版本，未上傳。

## 變更與驗證

- Windows 程式提交 d8ff50d。Views/TextDraftEditor.FormatPage.cs 與 TextDraftEditor.cs 共用原生文字選取，無選取時以獨立 Story 範圍變更格式，空白框採插入點。色輪在 UI 佇列僅保留最新待處理顏色，讀取草稿前先結清。字級限 8–144，字型及顏色選取即套用。原生焦點交由 Windows 處理游標閃爍，避免自訂游標干擾輸入法。
- MainWindow.Input.cs 與 ScreenAnnotationWindow.Text.cs、Docking.cs 調整兩畫布宿主。一般橫向文字頁改為單排，窄視窗可捲動，側邊採窄欄。排版頁保留預覽，直排文字仍以橫排輸入。新文字框預設 340 × 140，既有小框僅暫時擴大編輯區，保留原作品資料格式。
- MainWindow.ScreenText.Validation.cs 增加空框焦點、單一字元、換行游標位置、反白及無反白、長文字與高度檢查。Documentation/Guides 與 Assets 同步更新十語說明。

執行 python -X utf8 windows/scripts/Build-UserGuides.py，接著以工作區 SDK 跑 ./windows/scripts/Verify-Development.ps1 -OutputDirectory windows/.build/store117/check-2 -IncludeNative。9/9 通過，架構 203 檔零違規，十語 772 個來源字串無遺漏，指南每語 26 節，核心 8182 項、最佳化 92 項，x64 建置零警告零錯誤。原生編輯、長圖、文字三組通過，螢幕畫布 5760 × 2160、縮放 200%，包括四邊切換與排版預覽。驗證時 HEAD 為 6679799，提交後另以 Get-FileHash 逐一對比 sources.json 的 522 份檔案，全部相符。

| 本機合成場景 | P95 毫秒 |
|---|---:|
| 工具切換，一般／螢幕 | 0.5217／0.2199 |
| 5000 物件，物件擦首次工作結果 | 2.0095 |
| 300 字整框，改色／改字級 | 1.6048／3.4530 |
| 20000 字整框，改色／改字級 | 22.3259／63.5903 |

各格式 40 次，量同步 API 執行時間，不含顯示。兩萬字整框重排仍可能感到延遲。一般畫布文字頁實測 40 DIP，未含工具列外框。未執行實體鍵鼠、游標閃爍逐幀目視、輸入法組字、ARM64 實機或 Store 安裝升級。未上傳、送審或發布。

## 商店

執行 ./windows/HeiBan.Windows/Packaging/Package-Store.ps1 -Configuration Release -FormalVersionApproved -DotnetPath (Resolve-Path 'windows/.build/tools/dotnet/dotnet.exe').Path。批次 windows/.build/store-639572b8b07e45639301ad7a53b64984。

[十語更新說明](STORE_LISTING_UPDATE_1.1.7_2026-12-22.zh-TW.md)

封裝完成，x64 與 ARM64 均 0 警告 0 錯誤。合併包 HeiBan-Store-1.1.7.0-x64-arm64.msixbundle 為 198419057 bytes。核對兩架構身分、版本、內含套件內容與 Get-FileHash 三份 SHA-256 相符。[封裝摘要](STORE_ARTIFACTS_1.1.7.0_2026-12-22.json)。本機交付，未推送或提交商店。
