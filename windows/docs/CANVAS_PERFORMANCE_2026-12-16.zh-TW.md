# Windows 1.1.6 畫布效能改善｜2026-12-16

依使用者要求優化現行版本。本機 main 與遠端均為 02b6a73。開工已讀開發索引、Windows 目前狀態、架構、問題紀錄及進版規則。git status 有 CURRENT_STATUS、DEVELOPMENT_LOG、MARQUEE_AND_MANUAL_CLEANUP 三份修改及 YouTube 三份未追蹤文件，原樣保留。

先檢查一般與螢幕畫布的繪圖、擦除及文字處理，找出可直接比較的重複工作。沿用 1.1.6，保留已封裝的 Store 原件和既有作品。本批開工時尚未修改程式或驗證。

## 初步量測

在修改產品程式前，以 HeiBan.Windows.Performance 新增固定情境，Release 執行 before。每次建立 2,048 點曲線的幾何平均配置 2,438,270 bytes，已快取的同一筆在遠處框選仍配置 1,029,792 bytes。切開未編碼長筆跡會先複製全筆再替換成片段。5,000 個已依圖層排序的物件每次重建也會複製排序陣列及反向陣列。索引未命中的橡皮擦每次建立集合，配置 1,144 bytes。優先處理這五項，文字排版已使用快取，這批不改文字行為。這些數值是測量執行緒的配置量，不是常駐記憶體或滑鼠到畫面的延遲。

## 第一輪與再檢查

577bcdc 完成九步驗證，並產出隔離 R1 試用。對照 02b6a73 舊實作的 240 筆曲線共 68,592 點及 8,400 組框選，座標、壓感、傾斜及選取結果相符。首三輪萬件場景單物件移動中位數變慢，交錯擴為九輪後為 47.28 → 45.12 微秒，靜態視野查詢則為 35.60 → 44.66 微秒。各輪波動明顯，靜態查詢每次仍配置 1,920 bytes。再處理相同視野、相同物件順序、邊界版本未改時的重複候選蒐集，並驗證快取失效。

## 實作與驗證

- CurvePreview 以雙精度值型別計算中間控制點，保留原始錨點、細分容差和深度。WindowSelection 使用已展開的真實曲線範圍，穿越框仍查線段，旋轉、鏡像和移動預覽走原轉換路徑。
- BoardModels、EditorSession 共用片段建立流程，保留擴充欄位，省下重複整筆複製。EraserCandidateIndex 在單一循序工作執行緒重用候選清單，跨格時去重。EraserFootprint 與 RectangularEraser 共用接觸範圍。
- ObjectOrderCache 在原本已排序時略過排序，點選時才建立反向順序。ObjectViewportCache 只保存邊界版本值與最近一份稀疏視野，先檢查變動再決定重用，換文件或物件順序時失效，換頁和可見性仍在列舉時套用。
- Performance 的 Program、CanvasScenarios 新增固定量測。OptimizationChecks 的 Program、CanvasGeometryChecks 新增 24 項驗證，涵蓋筆寬邊界、曲線超出錨點、拖移、旋轉與翻轉、跨格片段、存檔、未知欄位、復原重做和視野失效。操作入口、文件格式及使用手冊不變。

本機以工作區 SDK 10.0.401 執行下列命令。輸出在 windows/.build/canvas-20261216，before 使用 02b6a73 的 Core 搭配相同量測程式，after 為 R1，final 為 R2。

~~~powershell
dotnet run --project windows/HeiBan.Windows.Performance -c Release --artifacts-path windows/.build/canvas-20261216/bench-final -- windows/.build/canvas-20261216/final.json final
dotnet run --project windows/.build/canvas-20261216/compare -c Release
./windows/scripts/Verify-Development.ps1 -OutputDirectory windows/.build/canvas-20261216/check-2 -IncludeNative
./windows/HeiBan.Windows/Packaging/Package-PortableTrial.ps1 -Runtime win-x64 -Label canvas-perf-2026-12-16-r2 -PracticeFilesDirectory (Resolve-Path windows/.build/canvas-20261216/check-2/optimization).Path
~~~

前輪為 check-1 及 r1，分開保留。check-2 在 577bcdc 加上待提交的視野快取修正執行，對應提交 2a6670c。核心 6,918 項、最佳化 92 項、架構 199 檔 0 違規、十語目錄與手冊、WinUI x64 零警告錯誤及三組隔離原生流程全通過。未執行實體手寫筆延遲、ARM64 實機、Store 重新封裝或送審。

## 隔離量測

首輪 R2 計時與建置重疊，故以建置完成後單獨交錯啟動兩版 Release DLL 各九次的結果為準。只在基準程序設定 DOTNET_TieredCompilation=0。下表為每輪每操作時間中位數的中位數，記憶體是執行緒配置量。兩版每輪均有相同結果校驗值。

| 固定情境 | 舊版 → R2，微秒 | 舊版 → R2，bytes |
|---|---:|---:|
| 2,048 點曲線展開 | 1,156.1 → 376.6 | 2,468,000 → 282,952 |
| 框選未碰到已快取的長筆跡 | 261.62 → 0.06 | 1,029,792 → 72 |
| 5,000 物件橡皮擦未命中 | 1.796 → 0.361 | 1,144 → 144 |
| 長筆跡切為兩段 | 437.8 → 216.1 | 558,816 → 198,128 |
| 5,000 物件重建已排序圖層 | 245.5 → 54.0 | 240,232 → 120,144 |
| 萬件靜態視野查詢 | 34.78 → 26.72 | 1,920 → 56 |
| 萬件場景單物件移動與查詢 | 34.82 → 29.8 | 1,992 → 808 |

曲線展開的第 95 百分位由 2.164 增到 2.530 毫秒，略過索引的對照掃描中位數由 211.3 增到 255.16 微秒。尚無證據判定原因，不能推論每次操作或整體畫面延遲都改善。後續以真實大畫布連續操作和延遲追蹤確認。詳見[驗證數據](CANVAS_PERFORMANCE_2026-12-16.json)。

## 試用交付

使用 windows/dist/trials/HeiBan-Windows-Portable-1.1.6-canvas-perf-2026-12-16-r2-win-x64/HeiBan.exe。試用資料庫為空，另有 PracticeFiles 的 100 和 5,000 物件檔案。ZIP 為 100,723,248 bytes，SHA256 為 d5a9eb5f466c314b5f22b2e89bb1b2b3af634a5b67f0a2100c3419455ddefb02。Python zipfile 與 hashlib 核對 CRC、726 個內容檔、444 個封裝來源和 515 個檢查來源均符合。原 Store 1.1.6.0 合併包雜湊未變。[程式提交的 GitHub 檢查](https://github.com/VirginBear/HeiBan/actions/runs/49806619089) 已通過。R1 是中間版本，請使用 R2。未另啟動試用 EXE，原生測試在隔離驗證版完成。
