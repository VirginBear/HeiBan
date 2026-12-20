# Windows 1.1.7 文字與繪圖體驗

2026-12-20 開工。使用者指定 1.1.7，要求參考 PDF 工具改進文字及便條紙，改善畫線、橡皮擦、切換工具、停筆辨識並建立客觀檢測。僅變更 Windows 開發版，保留 1.1.6 商店包與作品。

已核對開發索引、Windows 規則、狀態、架構、決策、問題紀錄。main 38ae8cd，既有三份文件修改 CURRENT_STATUS、DEVELOPMENT_LOG、MARQUEE_AND_MANUAL_CLEANUP 與三份未追蹤 YouTube 文件保留。開始時尚未驗證。

## 進行中

- [PDF-XChange 打字機](https://help.pdf-xchange.com/pdfxe11/the-typewriter-tool.html)區分註解外觀與字元格式。[Acrobat 標記](https://helpx.adobe.com/acrobat/desktop/share-and-review-documents/review-documents/add-markups.html)依選取內容提供操作。保留共用編輯區，直接顯示範圍、常用對齊、三種顏色，避免額外浮窗。
- 檢視程式發現螢幕畫布每移動 12 DIP 重啟計時器，停筆失敗反覆計算。擦除每批複製點陣列及建立新字典。準備將兩畫布的辨識與預覽狀態共用，保留原筆跡，僅放開後提交。

- 初輪 dotnet run --project windows/HeiBan.Windows.Core.Tests -c Release --artifacts-path windows/.build/ink117-20261220/devcore 通過 7674 斷言，合成 72 正例與 90 反例。第一次 Python 編輯因系統 cp950 讀取失敗，保留已寫檔案並由中斷處以 -X utf8 續作。
- 第一次 dotnet build 原生驗證版失敗。文字頁建立按鈕時區域函式捕獲尚未初始化的變數，CS0165 造成後續 XAML Ui.Text 連鎖錯誤。改透過已載入編輯器的 FormatReady 事件排程，不改 XAML。

- 修正後原生編譯通過，0 警告。新增稀疏直線樣本、重設停筆錨點、螢幕延遲採樣、十語指南後 Verify-Development.ps1 -IncludeNative 第一輪 9/9 通過，7782 核心和 92 針對性檢查。Measure-CanvasExperience.ps1 用合成報表確認 OK、REVIEW、INSUFFICIENT、基準差值。
- 額外執行獨立資料 --performance-output 時，矩形收筆像素 (1397,896) 的 alpha 值為 36，整屏為 35。故不以第一輪標示完成。嘗試直接按原座標重建局部內容，保留空間索引和原逐位元組比對，移除額外 GPU 暫存貼圖。待重測。

## 續作與範圍

重新核對兩個遠端 main，公開 38ae8cd，私人 1468c7a。保留原有工作樹。第二輪 Verify-Development.ps1 -OutputDirectory windows/.build/ink117-20261220/check-2 -IncludeNative 已啟動。驗證版額外量測一般與螢幕工具切換各 40 次，以及 5,000 個矩形的橡皮擦初始化與首次回傳各 20 次，排除暖機。已確認商店 1.1.6.0 bundle SHA-256 仍為 74494d2015ac5b255d8106db6425a5c4ffc54ec27c9270265882a623e3ecaea9。

- 版本來源為 HeiBan.Windows.csproj、Package.appxmanifest、StoreIdentity.json 和 windows/AGENTS.md。
- TextDraftEditor.FormatPage 與兩個視窗的輸入入口共用編輯介面。優先字級、樣式、對齊和三色，重新選字自動限縮範圍，輸入區保留 IME。已更新 Documentation/Guides 九份來源和十語離線頁面、操作說明作品。
- HeldInk 與 StraightStrokeRecognizer 負責 DIP 門檻與幾何。WindowsInkCoordinator、MainWindow.Input、MainWindow.Teaching、ScreenAnnotationWindow 接入，計時器不再對相同軌跡重算，移動恢復原樣。直線接受至少三個採樣點，閉合形狀至少九個。封閉形狀沿用筆跡契約，沒有新增圖形種類、沒有作品遷移。
- ToolbarUi.Presentation 和兩畫布 Chrome 略過相同排版及重複更新。CircularEraserGesture 用兩份清單輪換，EraserPreviewPublisher 重用對照字典，仍隔離背景文件。Direct2DCanvasRenderer 與 ScreenAnnotationWindow.EraseDamage 讓裁切只限制候選搜尋和繪製範圍。
- InputLatencyTrace、Measure-CanvasExperience.ps1 及[檢測計畫](CANVAS_EXPERIENCE_PLAN_1.1.7.zh-TW.md)定義真人採樣。Core.Tests 的 HeldInkChecks、CanvasInteractionChecks 與 ReleaseValidation、ScreenText.Validation 增加自動驗證。

- 第二輪 9/9 通過。5,000 矩形壓測的擦除初始化 P95 為 40.4366 ms，首批返回 59.5822 ms。擴充容量預配，加入提交與復原實測。原本擦除完成時會複製所有物件並反射計算整份歷史，改為僅記錄被移除物件及新增片段的原始位置與獨立快照。新增 100 組交錯復原測試。
- 第二輪額外 performance-output 已通過矩形，進一步比對旋轉拖曳時失敗。發現整屏參考只畫原始物件，沒有套用 ObjectDragPreview 位移，卻畫了位移後的選取框。參考路徑改為逐物件按圖層套用位移，仍獨立於局部繪製快取，仍嚴格逐像素驗證。

- 第三輪 Verify 9/9、8182 核心斷言，額外 performance-output 成功。畫筆與框選／圖形、旋轉筆跡的局部與整屏逐像素相同。5,000 矩形實測提交 P95 1.4067 ms，但建立 P95 47.2967 ms、第一批 59.4256 ms。預先配置字典未充分改善大場景按下成本。
- 第四輪嘗試 SparseObjectContacts。大量物件的整件擦除，先按掃過區域預篩，只複製可能相交的物件交背景精算。未有快取的曲線保守納入，禁止 UI 解碼，前後批次含中間路徑。密集時轉回完整索引工作，像素擦原樣。額外比較稀疏轉密集、鎖定、隱藏、取消與完整工作結果。
