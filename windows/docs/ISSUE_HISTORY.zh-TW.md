# Windows 問題與排解紀錄

## 2026-12-22 — Windows 1.1.7 文字編輯與商店封裝

原主頁強制高度 260，控制項分排並保留額外空間。改為依內容量測，主頁實測高 40 DIP。修正空選區只影響新字、零內距及焦點時序。空白文字與便條紙換行游標通過，未逐幀量測閃爍。初次編譯 CS0165 已修正。

[驗證與封裝紀錄](STORE_RELEASE_1.1.7_2026-12-22.zh-TW.md)

## 2026-12-20 — Windows 1.1.7 文字操作、停筆與擦除

先前文字範圍藏在下拉選單，螢幕停筆失敗反覆運算，橡皮擦移動反覆配置，提交複製整份文件。另查到局部透明邊緣單通道差 1，以及完整重繪參考漏套拖曳位移。保留第一、二輪失敗記錄，第三輪改為原座標裁切與獨立逐物件拖曳參考。真人誤判率及實際顯示延遲待測。[開發紀錄](INK_TEXT_1.1.7_2026-12-20.zh-TW.md) · [檢測計畫](CANVAS_EXPERIENCE_PLAN_1.1.7.zh-TW.md)

## 2026-12-16 — Windows 1.1.6 畫布效能改善

切割時重複複製整筆、框選反覆轉換全部點，且已排序的圖層仍重新排序。改用曲線範圍、片段專用複製與依需求建立的排序視圖。R1 視野查詢波動後進一步減少重查，R2 曲線耗時第 95 百分位仍偏高，未確認硬體延遲。 [本批紀錄](CANVAS_PERFORMANCE_2026-12-16.zh-TW.md)

## 2026-11-21 — 文字分頁與排版重整

Windows 1.1.6 文字編輯改三分頁及明確格式範圍，字色／選字螢光底色／方塊背景分開。螢幕側欄編輯時展開完整寬度，分頁切換同步視窗高度；直排及上中下對齊有共用renderer即時預覽，原生輸入維持橫排。按格式區段讀取代替逐字原生查詢，20000字測得1區段。Core6918／Optimization68、九步原生與資料驗證通過，真實手感待試用。[本批紀錄](TEXT_RIBBON_2026-11-21.zh-TW.md) · [驗證摘要](TEXT_RIBBON_VERIFICATION_2026-11-21.json)。

## 2026-11-21 — 螢幕畫布與文字編輯

Windows 沿用 1.1.6。修正螢幕畫布 Delete、右側握把及文字編輯時失去握把；共用格式列採色圓，新增對齊、格式複製與文字方塊外觀，兩畫布支援外部純文字貼上。Core 6,915／Optimization 68、九步本機驗證通過；隔離場景實際 Delete／拖動及色圓目視通過。ARM64 與混合 DPI 跨螢幕待驗。[本批紀錄](SCREEN_TEXT_EDITING_2026-11-21.zh-TW.md) · [驗證摘要](SCREEN_TEXT_VERIFICATION_2026-11-21.json)。

## 2026-11-20 — Windows 架構與開發驗證改善

參考 Lauren Tan 原始演講檢討依賴、熱路徑、手勢、保存、影像、體積與 CI。共用影像讀取及 EXIF 預覽、集中診斷模式、加入 Roslyn 政策與 Verify-Development。主視窗離開／關閉明確等候 native popup 關閉。Core 6,903／Optimization 68、本機 x64 原生測試通過。日常 push 跑核對，PR／手動另製作兩架構產物。[完整檢討](ARCHITECTURE_REVIEW_2026-11-20.zh-TW.md) · [開發流程](DEVELOPMENT_WORKFLOW.zh-TW.md)。

## 2026-11-18 — Windows 1.1.6 長圖匯入與解析度適應

原圖匯入先讀取像素尺寸與編碼資料，預覽受裝置貼圖尺寸限制。冒煙驗證重現舊方法無法載入 3840 × 18382 PNG，並驗證檔案／點陣圖匯入、右鍵解析度適應、裁切、復原及重開渲染。[本批紀錄](IMAGE_RESOLUTION_2026-11-18.zh-TW.md)。

## 2026-11-16 — 文字格式重開、清除確認與油漆筆刷圖示

原生編輯器載入後才還原文字片段，避免 WinUI 預設格式覆蓋。「清除本頁」改用中央確認視窗，油漆筆刷在彩色圖示模式同步使用目前筆色。[本批紀錄](TEXT_REOPEN_CLEAR_PAINT_2026-11-16.zh-TW.md)。

## 2026-11-16 — 文字編輯分頁、箭頭粗度與清除選單

文字及便條紙在原位編輯，暫用工具列的編輯文字分頁，隱藏重疊畫面及物件操作。實心箭頭粗度同步調整頭部，獨立尺寸收進進階。清除本頁統一提供全部清除、僅清除筆跡與取消。[本批紀錄](EDITING_TOOLBAR_2026-11-16.zh-TW.md)。

## 2026-11-16 — 文字、筆刷吸直與箭頭

兩種畫布共用原生即時文字格式列，反白套用格式，點畫布提交，字型取自 Windows。螢光筆與油漆筆刷共用停筆吸直；新箭頭以無接縫實心輪廓呈現，舊箭頭保持可編輯。[本批紀錄](TEXT_INK_ARROW_2026-11-16.zh-TW.md)。

## 2026-11-14 — 垃圾桶只有還原

舊版只提供還原，作品長期累積。加上永久刪除與到期清理，並在首頁顯示期限。隔離測試驗證期限、舊資料寬限與刪除範圍。[本批紀錄](LIBRARY_TRASH_2026-11-14.zh-TW.md)。

## 2026-11-13 — 多頁圖片常駐與讀回放大

原本開啟筆記解碼所有頁，固定工具也會擴張相距較遠的螢幕筆畫髒區。改按頁回收與局部合成。首輪 WinUI 建置因 Windows.Foundation.Rect 缺少 IntersectsWith 失敗，換成區域邊界判斷後通過。[本批紀錄](PDF_SCREEN_PERFORMANCE_2026-11-13.zh-TW.md)。

## 2026-11-13 — 直播合成與區域作畫

OBS 視窗來源抓單一視窗，使用者要求移除區域作畫。保留既有註記與舊試用封裝。指定視窗加註記合成列為後續候選。[本批紀錄](REMOVE_SCREEN_REGION_REVIEW_2026-11-13.zh-TW.md)。

## 2026-11-13 — OBS 擷取停在首頁

OBS 原始來源只綁首頁與一般畫布的 HWND。螢幕畫布由透明原生 HWND 呈現，提供獨立可選的 WinUI 註記輸出作為修正。尚待 OBS 實測。[本批紀錄](OBS_SCREEN_CANVAS_2026-11-13.zh-TW.md)。

## 2026-11-13 — 區域彈出選單與 XAML 根

區域選單需能超出窄工具列，改為暫時擴大根至區域範圍並保留工具列原位置。展開期間停用根 Acrylic，防止整區被霧面遮擋。初次編譯發現 FlyoutShowOptions.Position 為 nullable，改判斷後編譯成功。[本批紀錄](SCREEN_CANVAS_REGION_2026-11-13.zh-TW.md)。

## 2026-11-13 — 紙外雷射、色票裁切與反射復原

紙張裁切將展示雷射一併裁掉，現於獨立畫布呈現層繪製。色票的 Button 邊框佔版面，厚框改用獨立圓環。快照比較修正條件序列化欄位的忽略規則，確保軸對齊圖片翻轉仍可復原。首輪編譯發現 DeleteSelected 被批次替換誤改，已復原。原生像素驗證首輪重用測試表面缺少清空，重新測試通過。[開發紀錄](INTERACTION_1.1.4_2026-11-13.zh-TW.md)。

## 2026-11-08 — 發行驗證的資源邊界

Store 1.1.3 核對時，額外腳本沿用 Portable 排除三份歷史音效的條件。SDK Store 資源收集仍納入原始 bytes，修正為實際 Store 契約後，版號、身分、權限、來源、雙架構與 CRC 核對通過。[細節](STORE_RELEASE_1.1.3_2026-11-08.zh-TW.md)。

## 2026-11-06 — 尺伸縮與圖示列不齊

兩畫布原有長度依不同座標推算，一般畫布無尺端伸縮。統一 DIP 長度與外觀，保留螢幕實體座標換算。圖示列原從起點放置，快色組較高時其他圖示偏上。依列高置中，色線改為純色元件以排除圓形色票被壓縮的裁切。首次 QA 缺 Views 名稱限定，補正後建置與原生檢查通過。[本批紀錄](RULER_TOOLBAR_SIZE_2026-11-06.zh-TW.md)。

## 2026-11-06 — 側欄過寬與效能比對範圍

側欄分頁、圖文按鈕、快色原本橫向疊加，改為窄欄與下置快色。合成效能測試前後版本均在旋轉筆跡影格比對停止，完整重畫參考少用拖曳位移。補正參考後才能以該測試確認像素一致。建置中碰到共用 obj 檔案鎖，改順序重跑。指南依最少兩段契約修正後重新生成。[本批紀錄](STORE_COMPACT_TOOLBAR_2026-11-06.zh-TW.md)。

## 2026-11-05 — 螢幕尺不可達、排序雜訊與驗證依賴

尺renderer／handler仍存在；可確認缺口是More未回收隱藏工具與恢復入口、初始固定640px／虛擬桌面位置不保證目前monitor。補更多固定尺入口／重新置中、首次80%目前工作區、暫態damage，native像素與移除無殘影通過；使用者裝置原始消失根因尚未完整重現。色票圓化並去排序箭頭；真實筆刷面板確認。繪圖雙擊誤select一併限制為選取模式。Update.Tests原CS0234缺UI Strings，補headless adapter後73PASS。QA曾用不存在InkPoints、internal Snapshot及誤插void return而build失敗，均已修；Optimization最初少輸出參數失敗，更正後68PASS。詳[命令與結果](SHIFT_RULER_ROUND_PALETTE_2026-11-05.zh-TW.md)，不隱去失敗、不套前批測試數字。

## 2026-11-05 — 筆尖調整誤改圖形游標

ToolCursor通用圖案分支把line／arrow／rect／triangle等也設到artwork anchor，超出原畫筆對位範圍。使用者指出後加入明確幾何分支，回原十字＋旁掛圖示，畫筆與雷射保持。Core6028及QA build通過；完整驗證追加於[本批日誌](SHAPE_CURSOR_RESTORE_2026-11-05.zh-TW.md)。無作品遺失或座標格式變更。

## 2026-11-05 — 快速換色慢／停靠後六色舊快照／拖曳沒改序

加入直接六色、保存順序投影。QA r1/r2 IsLoaded=true但store3色與button6色舊tags，等待無效；改host訂閱生命週期後r3/r4正常。OS CanDrag拖色未改磁碟順序（medium integrity），改面板內handled pointer／ghost／drop只一次save，真實Sky拖末色至首位後UI及palette.json核同。初build誤用Grid.IsEnabled導致2個CS1061與後續XAML誤報，改逐button SetEnabled；r5 QA .4透明精確比較失敗改1e-5容差，r6 371＋26＋16 PASS。正式動作／資料與失敗方案詳[本批紀錄](CANE_IMPACT_QUICK_PALETTE_2026-11-05.zh-TW.md)。

## 2026-11-05 — 工具游標旁掛圖案／十字與筆尖分離

原ToolCursor熱點size/8固定十字、圖案另translate8,8，造成使用者希望筆尖落點無法達成。改同工具原圖＋明確anchor與alpha cursor，兩host／兩style／六尺寸native370 checks通過，加入40px 1-bit mask WORD rowstride防越界。QA r1讀cursor bitmap用nullDC回0，改GetDC/ReleaseDC後r2、r3通過（非正式繪圖失敗）；螢幕clear後target byte精確核同。已有Update.Tests單獨編譯缺Localization參照，未修改此無關專案。所有實際失敗／未驗收與手動輸入阻擋見[日誌](CURSOR_TIP_CANE_CRACK_2026-11-05.zh-TW.md)。

## 2026-11-04 — 圖示描邊太厚／筆身固定色與實際筆色不一致

A曾用1.7～1.8主描邊與generic3.5底線，筆身固定藍／黃；改1.1細線／generic單線1.25，筆身三角色動態色、輪盤同步；直線與箭頭紫色。原select加入框線，A螢光筆額外色痕移除以免看似多條底線。Native15 screen＋36色／identity＋132GPU SVG通過，含token自身與透明色。首build Viewbox sealed誤繼承CS0509，改Grid持有Viewbox後第二／三build0警告0錯誤；XML替換色值碰撞在驗證前修正。原生工具一次bounds變更重觀察後重試，UTF8日誌錯用cp950亦更正；詳[失敗與測法](ICON_COLOR_REFINEMENT_2026-11-04.zh-TW.md)。

## 2026-11-04 — 生成藤條誤為拐杖／模式圖示不成對

使用者選A但否定彎鉤藤條；改手工向量實現A並沿現有直藤條path。操作／作畫原為選取／鋼筆兩不相同語彙，改共用螢幕窗框只換badge，兩風格及wheel一致。GPU預覽發現SVG固定26px使hover不縮放，預載XML移除width/height後保留viewBox。QA的UIElement與StackPanel型別誤用分別在前兩build失敗，修正後第三／四build0警告0錯誤；13 host斷言、132 SVG真實繪製、UI取消不改／保存切換通過。十語顯式key遺漏亦已補。詳[完整命令與失敗記錄](ICON_STYLE_A_AND_MODES_2026-11-04.zh-TW.md)。

## 2026-11-04 — 操作穿透模式收不到輪盤右鍵

原overlay的WS_EX_TRANSPARENT／HTTRANSPARENT與!_drawing返回使右鍵送給其他軟體，非原輪盤命中錯誤。新增限定operation會話的native hook及配對／取消／權限邊界，原右鍵短按兩次實際跨程序down/up/menu皆2，左鍵1；11 host斷言與Core3440通過。QA第二輪MenuFlyout.ShowAt的new()推論為Point導致CS0117，明確型別後第三／四輪0警告0錯誤。實體右長按／多DPI尚未由本機自動工具驗證，不能據合成訊號宣稱全軟體相容。詳[失敗、命令與手動成功條件](OPERATE_RADIAL_AND_ICON_PROPOSALS_2026-11-04.zh-TW.md)。

## 2026-11-02 — 物件拖動反覆重畫整景

原PreviewMoveSelection只延後筆跡JSON，仍逐sample修改bounds並InvalidateCanvas(true)，且重複游標／SelectionBar更新、SelectedObjects掃描。兩host平移改獨立preview offset與分段靜態cache，放開才提交，維持原Z。Core1000樣本不開交易、GPU10幀maxDiff0、實際5004物件0整景重建／一次cache通過；不把一次真實Move當高Hz／ms測量。快取預算與取消／失效防護另列，resize／rotate維持舊路徑。詳[OBJECT_DRAG_AND_CANE_SETTINGS_2026-11-02.zh-TW.md](OBJECT_DRAG_AND_CANE_SETTINGS_2026-11-02.zh-TW.md)。

## 2026-11-02 — 空心物件難點選與缺少完成回饋

點選原共用精確paint幾何，空心內部或筆畫間隙不能命中；新增獨立外框點選，保留擦除幾何與方向框選。依實際paint order反向處理同Z，避免點到較下物件。Ctrl繞過handles且只toggle該物件，不移動其他已選取物件；群組普通點回單選與拖曳分流。截圖原僅角落狀態不明顯，改成功後中央短提示；藤條新增持久化共用靜音，含fallback守衛。測試、失敗及限制見[SELECTION_FEEDBACK_CANE_MUTE_2026-11-02.zh-TW.md](SELECTION_FEEDBACK_CANE_MUTE_2026-11-02.zh-TW.md)。

## 2026-11-02 — 框選開始／結束觸發不必要整景渲染

PointerMoved未clone或保存文件；但按下generic tail把select當scene dirty，放開RefreshEditor又Prune並重畫全部，移動還經低priority佇列與重複游標設定。改marquee專用PresentInteraction與完成後選取UI更新，保留既有左右方向規則。5003物件三個真實路由手勢scene重建及文件generation變更皆0；不是硬體延遲保證。另記截圖測試自訂token／Title跨Clipboard.Flush不可靠，採診斷專用序號把關後讀自己圖片。詳[CANVAS_CAPTURE_AND_SELECTION_PERFORMANCE_2026-11-02.zh-TW.md](CANVAS_CAPTURE_AND_SELECTION_PERFORMANCE_2026-11-02.zh-TW.md)。

## 2026-11-02 — 一般畫布框選事件修正／手動清理清單

使用者確認螢幕正常、一般畫布異常。PointerMoved誤接Complete造成拖曳初次移動就結束，移除四行錯誤分支，沿用移動Update／放開Complete。修正前原生拖曳確認preview提前消失；修正後三項真實指標路由手勢及2365 Core通過。72份4.82GiB重複套件已重核SHA，提供本機CSV／TXT供使用者自行刪除，未動檔。維持1.1.0開發批次，已送審包不改。[工作與驗收紀錄](MARQUEE_AND_MANUAL_CLEANUP_2026-11-02.zh-TW.md)。

## 2026-11-01 — 產物累積與清理限制

多批試用、build／publish／MSIX中間產物重複累積，原盤點同範圍約70.93GiB。先保護作品／Store並逐檔保存舊資料，再移除25舊試用及標準clean，淨減40.36GiB。三份失敗目錄缺inventory先跳過，實查0檔後非遞迴移除。寬範圍刪除與72個SHA相同暫存副本的限縮刪除均遭自動審核blocked by policy；改用官方clean成功，其餘保留，不偽報全清。[完整證據](LOCAL_CLEANUP_2026-11-01.zh-TW.md)。

## 2026-11-01 — 上架審查確認與修正

- P1螢幕自訂整份覆寫共用偏好，導致一般畫布pins/viewLock選擇遺失：改為子集合合併；未知欄位與非螢幕工具保留，68項targeted檢查含3個新增斷言。
- P1螢幕尺每輸入點重新Latch：只起筆鎖邊，移動／放開沿同一邊，原生驗證整筆Y=418及遠處起筆不被吸引。
- P1剛放開的擦除尚未提交即插入，Generation變更導致擦除被跳過：先等待完成，再插入；保持Epoch防護，圖片挑選結果不跨作品。生成整圓亦使用同一邊界。原生驗證兩筆獨立Undo。
- 冷啟動0x800F1000：隱藏WinUI樹Parent為null仍持有子按鈕，重新Add失敗。弱鍵記住實際Children擁有者後先Detach；第二輪13／第三輪17原生斷言（含四邊）通過。
- 修正儲存吞錯、輔助視窗被當外部焦點、隱藏計時刷新、跨DPI收合尺寸與本地化漏字。硬體／端到端延遲與多DPI拖動實機未量，後續建議見審查報告。


## 2026-11-01 — 撤除工具列釘子與方向按鈕回歸經典邊界停靠／自訂工具列套用／浮動視窗純美化按鈕

1. **使用者決定撤除圖釘與方向按鈕**：
   - 症狀與回饋：使用者體驗後評估工具列釘子向左自由/向下固定與方向旋轉按鈕非所需方向，要求完全撤除。
   - 排解：完整移除 `_pinButton` 與 `_orientationButton`，停靠模式回歸穩定直覺的經典邊界自動吸附（拖曳放開停靠至上下左右最近邊緣）。垂直停靠分頁外側排列保持有效。
2. **自訂工具列缺乏即時「套用」按鈕**：
   - 症狀：使用者調整工具勾選、常用順序或格式後，若要預覽效果必須點擊「儲存」關閉視窗；若不滿意又需重新從選單打開自訂工具列，操作繁瑣。
   - 排解：在 `ScreenCustomizeToolbarWindow` 底部增加「套用」按鈕，執行偏好持久化並調用 `await onSaved()` 即時刷新工具列，視窗保持開啟，可連續調整與即時預覽。
3. **計算機與計時器視窗出現原生視窗按鍵與美化按鍵重疊衝突**：
   - 症狀：浮動視窗右上角同時出現 Windows 原生最小化/關閉按鈕與 XAML 美化的 `−`、`×` 按鈕，相互重疊干擾，點擊時可能誤觸原生按鍵或美化按鍵，體驗割裂。
   - 原因：WinUI 3 視窗僅設定 `ExtendsContentIntoTitleBar = true` 時，系統仍會繪製原生標題欄按鈕。
   - 排解：在 `OverlappedPresenter` 明確呼叫 `presenter.SetBorderAndTitleBar(false, false)`，徹底消除 Windows 原生按鈕與邊框；標題列註冊 Win32 `WM_NCLBUTTONDOWN`（0x00A1, 2）實現順暢拖曳；按鈕全面統一為 XAML 美化風格，收折時視窗高度縮至 38px，展開時恢復內容高度。

## 2026-11-01 — 螢幕輔助工具受限、螢幕尺尺度與互動缺陷、自訂工具列擠壓與分頁遮蔽

1. **螢幕計算機與計時器被自動收起且無法移動**：
   - 原因：先前使用附著在工具列按鈕的 `Flyout`，具備 Light-Dismiss 行為，點擊畫布時視窗強制關閉；且被錨定在按鈕邊緣無法自由拖曳。
   - 排解：建立專屬 WinUI 3 頂層視窗 `ScreenFloatingToolWindow`（`IsAlwaysOnTop = true`，附帶標題列拖曳、最小化收折與關閉按鈕），點擊畫布或切換工具不收合，在螢幕任意位置自由拖放，插入畫布後維持開啟。
2. **螢幕尺尺寸過長且互動游標與拉伸不符合操作直覺**：
   - 原因：尺長使用螢幕寬度 90%（在 1080p/2K/4K 螢幕上高達 1700~3400px）過於巨大；移動圖示繪製為雙向箭頭「↔」使人誤會只能水平移動；左右兩端缺少伸縮長度的互動方式。
   - 排解：預設尺長調整為人體工學標準 640 pt；移動標記改為四向箭頭「✥」，游標對應 `IDC_SIZEALL`；左右兩端增加伸縮握把，懸停對應 `IDC_SIZEWE`，拖拉時對側固定，支援如實體伸縮尺般的自由長度縮放；兩端圓把手維持旋轉。
3. **工具列在左右側時分頁按鈕擠佔工具縱向高度**：
   - 原因：垂直停靠時 `body` 縱向堆疊分頁按鈕，工具列內部高度被切分為二。
   - 排解：`ToolbarUi.Arrange` 傳入停靠邊界，垂直時改為水平排列（左側停靠時分頁置於右側，右側停靠時分頁置於左側），向畫布方向外展，釋放縱向高度。
4. **螢幕畫布自訂工具列擠在 60px 工具條內無法使用**：
   - 原因：螢幕工具列是僅有 60px 高（或 76px 寬）的緊湊窗口，使用 `ContentDialog` 會被 WinUI 限制在該窗口的 `XamlRoot` 邊界內，導致內容被嚴重壓縮擠扁。
   - 排解：抽離獨立頂層視窗 `ScreenCustomizeToolbarWindow`（520×640），具備完整滾動視圖與自訂能力，徹底擺脫宿主邊界壓縮。
5. **工具列位置無法自由拖曳擺放且缺乏橫豎切換**：
   - 原因：工具列拖曳放開時無條件吸附至四邊最近邊界，無法任意置於畫面空白處。
   - 排解：工具列新增圖釘按鈕（向左傾斜解鎖自由模式，放開保持當前螢幕座標 `_customFloatingPosition`，不再強制貼邊；向下傾斜鎖定位置避免誤觸）與方向切換按鈕（橫豎一鍵翻轉），原四向邊界停靠仍保留於選單。

## 2026-11-01 — 螢幕畫布工具功能缺失、調色盤重複與套索選取失效

1. **螢幕畫布功能缺失（尺規、圓規、計算機、計時器、膠帶等）**：先前 `ToolbarContentPolicy.ScreenCanvasToolSet` 為保守隔離名單，未接入尺規、圓規、計算機與計時器實體處理。排解：解除硬編碼清單，為螢幕畫布新增 `ScreenAnnotationWindow.Ruler.cs`、`ScreenAnnotationWindow.Compass.cs`、`ScreenAnnotationWindow.Teaching.cs`，並接入膠帶、圖片匯入與延伸直線，使雙畫布除圖釘與鎖定視角外全面對齊。
2. **螢幕畫布多出非標準的 PALETTE 按鈕**：先前於螢幕畫布額外掛載獨立調色盤按鈕。排解：移除該按鈕與選單項，顏色調整統一回歸筆刷與物件樣式面板。
3. **螢幕畫布套索多選無法使用之缺陷**：
   - 原因：套索放開時未將 `_tool` 切換為 `"select"`，導致 Direct2D 不繪製選取外框與控制把手，且後續滑鼠操作皆被當成重新套索；另 `LassoSelection.Intersects` 對內部筆跡缺少點列相交比對。
   - 排解：套索放開後切換為選取工具、更新游標並呈現選取框；`LassoSelection.Intersects` 新增對 `ParsedPoints` 點列的包含與交錯判定。

## 2026-10-31 — 工具輪盤純文字選單與螢幕畫布繪圖操控延遲

1. **工具輪盤設定僅有純文字下拉選單且無法保存多組配置**：原 `RadialWheelSettingsWindow` 使用純字串 `ComboBox`，缺乏圖示辨識且僅能覆寫單一配置。排解：`RadialToolProfile` 新增 `Presets` 組合清單與內建模板，視窗頂端加入組合切換（含 8 格圖示預覽）與命名存檔／刪除功能；1～8 格改為圖示＋名稱按鈕，點擊展開三欄式明確向量圖示挑選浮窗。
2. **螢幕畫布繪圖與操控順暢度不及一般畫布**：
   - 原因 A（排程延遲）：一般畫布由 `ImmediateCanvas.PresentNow` 在指標事件內直接呈現 SwapChain（最高 240Hz）；螢幕畫布 `OnPointer` 原本只設 `_dirty = true`，等待 16ms `DispatcherTimer`（Win32 最低優先權 `WM_TIMER`），在滑鼠連續移動時被 `WM_MOUSEMOVE` 訊息插隊延後。
   - 原因 B（分層視窗回讀）：螢幕畫布為 `WS_EX_LAYERED` 透明視窗，每幀需由 GPU `GetPixelBytes` 回讀至系統記憶體再呼叫 `UpdateLayeredWindowIndirect`；而 `EditScreenStyle` 調整物件樣式時原本標記 `_fullDamage = true`，導致每次拖動滑桿皆回讀整張桌面。
   - 原因 C（游標重設）：`ShapeCursor.Update` 原本於每次 `WM_MOUSEMOVE` 無條件呼叫 `SetCursor`。
   - 排解：`NativeOverlayWindow` 標記實體輸入 `Live: true`，`ScreenAnnotationWindow` 新增 `PresentScreenImmediate` 於指標事件內直推最高 120Hz 局部渲染；`EditScreenStyle` 改用 `DamageSelectedObjects()` 局部區域更新；`ShapeCursor.Update` 僅在游標控制代碼變更時呼叫 `SetCursor`。

## 2026-10-31 — 筆刷浮窗攔截畫布點擊與螢幕圖形參數分歧

1. **筆刷浮窗攔截畫布輸入導致卡頓**：WinUI 3 Flyout 預設在點擊外部時由 light-dismiss overlay 攔截並吞掉指標事件，造成使用者點擊畫布時第一下被用來關閉浮窗而無法作畫。排解：將 `ShowBrushSettings` 的 `OverlayInputPassThroughElement` 指定為包含畫布與工具列的 `DrawingArea`，並在 `CanvasSurface_PointerPressed` 立即關閉浮窗並提交屬性；螢幕標註畫布則在 `OnPointer` 接收到 `down` 事件時立即提交樣式並關閉浮窗，第一下點擊立即流暢作畫。
2. **螢幕畫布圖形參數調整與一般畫布不一致**：螢幕畫布缺少填色、填色透明度、填色漸層、線條樣式選單及旋轉角度等核心控制項。排解：抽離 `ToolbarUi.Brush.cs` 共同控制項建構邏輯，螢幕畫布選取圖形與筆刷面板完整提供與一般畫布同規格的填色、樣式、漸層、粗細預設與旋轉調整。
3. **色輪占用高度過高導致面板縱向擁擠**：直徑約 260px 的色輪與色碼佔據大量縱向版面。排解：面板加寬至 360 DIP，頂端提供快速常用色票，將大型色輪、透明度條與 Hex 色碼收納進預設收折的展開按鈕中，點擊即流暢切換展開/收合。
## 2026-10-31 — 輪盤與擦除（程式調整完成／實機待驗）

螢幕橡皮擦每批preview曾強制整屏scene重建＋readback。現改為消失／新增幾何的保守damage聯集、可重用GPU區域補畫與局部回讀，無界幾何回退全畫面；最後物件消失、下次快照隔離有資料回歸檢查。首次新工具游標建立D3D裝置成本改共用。輪盤另防短右鍵與雙擊衝突、連用輪盤誤切操作、固定格覆寫、跨host設定覆蓋、Escape／捕捉中斷遺留。62資料檢查與雙架構編譯通過；擦除殘影／手感、拖放與跨螢幕DPI仍需實機，不宣告問題已全面驗收。詳 `RADIAL_REVIEW_2026-10-31.zh-TW.md`。

最終試用 `radial-eraser-2026-10-31-r1`，來源 `e443b4919ee9468e15d60037f5ab0fef7a2e95a3`；ZIP 133364604 bytes，592內容／220來源SHA及CRC核同，空白Data＋100／5000測試文件。明細見 `RADIAL_ARTIFACT_2026-10-31.json`。


## 2026-10-31 — 六項優化最終驗收包（維持1.0.18，待使用者實機）

依使用者要求實作並提供測試步驟／成功標準。最終來源`96bf6ac1c43b1fcf3702a7dc7e1361aa6687cfe0`，免安裝`optimization-final-2026-10-31-r1`成功，ZIP 133327091bytes，592 payload／212來源SHA及CRC核同，Data為空白獨立作品庫；內含100／5000物件生成測試文件。26項Core資料檢查通過（含密集回退／延伸線），6份EXE／DLL版本來源核同。較早ponytail-r2／FD-r3只保留歷史，請以最終標籤驗收。

FD最終候選`optimization-final-fd-2026-10-31-r1`完成，x64／ARM64各0warning0error，bundle103042610bytes（本體-47.76%）；依賴另計，已核對框架含移出的native檔，不宣稱首次下載總量減半。58份既有Store檔SHA不變，未提高版號／送審。App／實機／安裝升級／WACK／端到端性能未執行。 [測試步驟與成功標準](OPTIMIZATION_TEST_GUIDE_2026-10-31.zh-TW.md)／[最終證據](OPTIMIZATION_FINAL_ARTIFACT_2026-10-31.json)。

## 2026-10-31 — Ponytail六項Windows優化實作與Store框架相依候選（開發試用，待實機）

1. **擦除候選索引建立時機**：初版在 `BoardEraserWork` 建構子建索引會落在 UI `PointerPressed`；改於背景 `Apply` 首批次才呼叫 `EnableEraserCandidateIndex()`。
2. **Windows PowerShell 5.1 的 `utf8BOM` 參數相容**：`Package-PortableTrial.ps1` 第 41 行 `Set-Content -Encoding utf8BOM` 於 PowerShell 5.1 失敗（保留 `ponytail-2026-10-31-r1` 證據），改用 `[IO.File]::WriteAllText(..., [Text.UTF8Encoding]::new($true))` 後 `r2` 成功。
3. **Store 框架相依模式仍殘留 `DirectML.dll`／`onnxruntime.dll`**：`ponytail-fd-2026-10-31-r1` 因 `Dependencies\*.msix` 被一併枚舉失敗；排除 `Dependencies` 後，`r2` 被 `Package-Store.ps1` 第 65 行攔下，發現 `Microsoft.WindowsAppSDK.ML 2.1.94` 的 `_SuppressWindowsMLNativeCopyLocal` 雖移除了 `NativeCopyLocalItems` 與 `ReferenceCopyLocalPaths`，卻漏移除 `_ResolvedCopyLocalBuildAssets`，導致 MSIX 發布目標 `_ResolveCopyLocalAssetsForPublish` 再次把 `DirectML.dll` 與 `onnxruntime.dll` 打包進 MSIX。於 `HeiBan.Windows.csproj` 新增 `ExcludeSuppressedWindowsMLNativeFromPublish` 後，`r3` 成功將 x64 MSIX 由 `99,910,569` bytes 降至 `52,186,552` bytes（-47.77%）。 [實作與測試指南](PONYTAIL_IMPLEMENTATION_2026-10-31.zh-TW.md)。

## 2026-10-31 — Ponytail方法對照與六項Windows優化方案（分析，未實作）

依使用者參考外部ponytail要求，對目前1.0.18輸入／渲染／擦除／UI／儲存／封裝靜態審視。PT-01擦除全表掃描、PT-02起步雙份UI快照優先；PT-03筆刷面板範圍分歧、PT-04一般形狀全文件Undo、PT-05儲存快照、PT-06 Store框架相依另列最小改法與驗收條件。x64 MSIX99.911MB，其中自身三binary entry壓縮0.775MB、平台／其他相依95.688MB，含onnx／DirectML，未使用API不等於可直接刪DLL。統計對照既有SHA與306來源核同；沒有動產品程式或包。

graphify限83份C#，serial AST後1397nodes／3135edges；detect0、stdin multiprocessing失敗與292 dangling等限制完整記錄，所有結論再回原碼確認。外部skills僅研究資料，不安裝／啟用hooks、不覆寫規則。App／測試／性能採樣／build／新包／Store／其他平台未執行；未進版。 [完整分析與工作清單](PONYTAIL_REVIEW_2026-10-31.zh-TW.md)／[新包體byte統計](PONYTAIL_SIZE_REVIEW_2026-10-31.json)。

## 2026-10-29 — 使用者核准Store 1.0.18.0封裝完成（待使用者提交）

使用者「很棒 打包吧」並確認「採用1.0.18／1.0.18.0」。正式x64＋ARM64 bundle已完成（197254394bytes／SHA `ef2d7cd7a9af894486764fb704b298ce012def7df269515269fcd09acb111070`），兩架構EXE／DLL的1.0.18.0及來源`a1d5bd6`一致。最終build 55.82／78.61秒，各0warning0error；306來源SHA、兩包CRC／PRI／10語catalog及指南／26法律文件核同，50既有Store檔（21包）保留。僅runFullTrust，不含Data／standalone updater。首輪編譯前commit順序造成內嵌來源不同，保留候選後重包；檢查來源notice路徑與console編碼失敗亦已記錄。

十語更新文案及精簡runFullTrust理由備妥。未執行App／自動測試／WACK／安裝升級／性能採樣；未上傳／送審／發布，使用者接續Partner Center。已核准進版不等於Microsoft認證。 [完整日誌](STORE_RELEASE_1.0.18_2026-10-29.zh-TW.md)／[靜態核對](STORE_INSPECTION_1.0.18.0_2026-10-29.json)／[十語更新說明](STORE_WHATS_NEW_1.0.18_2026-10-29.md)。

## 2026-10-29 — 固定教學工具／右下布局／雷射色盤／右鍵圖層（開發試用）

選取、雷射、藤條固定相鄰常駐各頁，自訂不可取消或拆開；Normalize／Hide／Reset與兩host UI一致。更多移除重複藤條工具，保留顯示藤條。板擦與藤條約45°，按可見輪廓底端與最大邊匹配；板擦XAML／GPU／抓取／擦除共用6項affine，藤條透明padding容納旋轉像素。兩host雷射接共用常用色管理並保存；右鍵新增頂端／上移／下移／底端，支援未鎖多選、相對次序與一筆Undo、頁面及陳舊回呼界線。首次build因Matrix平移欄位名稱失敗，改OffsetX／Y後30.60秒0warning0error；十語647key／25節指南。仍1.0.17；App／自動測試／實機未執行，最終封裝完成，詳下列紀錄。 [日誌](TEACHING_TOOLS_2026-10-29.zh-TW.md)。

x64 `teaching-tools-2026-10-29-r1` 已完成，來源 `149027fb1b35098a5daf8a3d290664d16b45c291`；ZIP 133177925bytes／SHA256 `e65d3b122d9fbf1c58d6d9fc25a325cddf0fa876ff2dbb5db096f4f739a0a7c2`。590 payload／208 source SHA及592 archive CRC核同，兩EXE x64；兩PNG、取樣WAV／來源metadata／notice與來源一致，完整參考MP3不在包內。Data使用者檔=0、獨立作品庫，51份既有Store檔SHA不變。App／實機／自動測試／性能採樣未執行。 [產物紀錄](TEACHING_TOOLS_ARTIFACT_2026-10-29.json)。

## 2026-10-29 — 藤條單次揮擊取樣與45°／75°姿態（開發試用）

依使用者提供MP3的30～33秒，波形定位後取31.990～32.250一次揮擊（0.260秒、48kHz mono PCM16／25004bytes），無變速變調，峰75.729ms對齊75ms接觸。原MP3不改寫／不納入Git，來源credit／處理寫metadata與notice，不再誤標原創合成音。CanePose統一45°休止、75°揚起並保留8°小幅回彈；一般／螢幕畫布與右下快捷同一素材角度補償，右下握點／原比例不變。十語指南更新。x64 build50.75秒0warning0error；最終封裝完成，詳下列紀錄。音檔分析與剪輯已執行，App／實機試聽／自動測試未執行，仍1.0.17，不進Store、不清理舊包。 [日誌](CANE_SAMPLE_2026-10-29.zh-TW.md)。

x64 `cane-sample-2026-10-29-r1` 已完成，來源 `1a909a0f212c5f3adbf4c4ee567e749554f6b7ab`；ZIP 133164432bytes／SHA256 `9e71a2487ad98b0e7ae4a1260ff5c4181aee52cb06e47c929ae14d9fff1064fa`。590 payload／207 source SHA及592 archive CRC核同，兩EXE x64；取樣WAV與來源metadata／notice在包內且SHA一致，完整MP3不在包內、原參考檔SHA未變。PNG原圖SHA不變；Data使用者檔=0、獨立作品庫，51份Store檔SHA不變。未執行App／實機播放／自動測試／性能採樣。 [產物紀錄](CANE_SAMPLE_ARTIFACT_2026-10-29.json)。

## 2026-10-29 — 藤條持續握持與入口修整（開發試用）

依使用者回報改右下握點、選用後跟隨游標並保持休止圖，單擊揮動、不增作品／Undo。原創俯視透明藤條與板擦同材質風格，快捷無框、右鍵隱藏／更多顯示藤條、CaneVisible保存。常用槽置中與選取／雷射對齊，移除管理入口，更多仍可選工具。聲音改預載MediaPlayer SoundEffects與memory PlaySound備援，失敗狀態列／有限診斷；素材0.25秒、峰值0.85。無聲確切執行原因尚未驗證，不宣稱已試聽。十語642key／25節指南更新；首次x64 build48.72秒0warning0error。仍1.0.17，不進Store；App／自動測試／音效／實機未執行，最終r4封裝完成，詳下列紀錄。 [日誌](CANE_REFINEMENT_2026-10-29.zh-TW.md)。

x64 `cane-refine-2026-10-29-r4` 已封裝，來源 `e26d83cb9d24e8ef489d00453a075a20ad9cc72e`；ZIP 133155250bytes／SHA256 `b8abfd4c8db5661dbe9cfa4d08a26e85ae6d8f3d543ca596b45d7c894b0f31ac`。588 payload／203 source SHA及590 archive CRC核同，兩EXE x64；PNG1599×984透明原創圖252166bytes、WAV32000Hz mono PCM16／0.25s來源與payload一致。ZIP及Data使用者檔=0、獨立作品庫；51份Store檔SHA不變。沒有App／音效試聽／實機／自動測試或性能採樣。 [產物紀錄](CANE_REFINEMENT_ARTIFACT_2026-10-29.json)。

## 2026-10-29 — 藤條提醒工具（開發試用）

新增藤條於管理，可自訂加入常用並排雷射旁；一般畫布板擦旁有點一下選用的快捷圖示。兩畫布共用左鍵單次揮動與原創0.22秒拍擊音效，按住／移動不連發，不新增作品物件或Undo。向量圖示共用工具游標；沿用1.0.17／1.0.17.0。十語639key、25節指南已更新，既有操作練習不覆寫。首次編譯缺少Models using失敗，補正後x64 build33.51秒、0warning0error；Portable已完成，詳下列交付紀錄。未執行App／自動測試／音效試聽／性能採樣，待使用者試用。 [日誌](CANE_TOOL_2026-10-29.zh-TW.md)。

x64免安裝 `cane-2026-10-29-r1` 已完成，來源 `b354d6b97ce2cde009374b9a67379554d96f6cd3`；ZIP 132938149bytes／SHA256 `1b80703c38b45bc1a4c0775d890cf8861bcdd1b6bc5469b1ddf967957fc8f746`。587 payload／202 source SHA與589 archive entries CRC核同，兩EXE x64；原創聲音14124bytes、PCM16 mono 32000Hz／0.22s，payload與原始WAV SHA一致。ZIP及交付Data使用者檔=0，使用獨立作品庫，未複製或操作既有Store資料。51份既有Store檔SHA不變。App／音效試聽／實機、自動測試／性能採樣未執行；本批沒有進版、Store重包、上傳或二進位Release。 [產物紀錄](CANE_ARTIFACT_2026-10-29.json)。

## 2026-10-29 — 工具游標與按住雷射（開發試用）

一般／螢幕畫布共用Toolbar向量的工具游標：精準十字熱點加工具圖示，選取為箭頭，保留中鍵握手及縮放／旋轉游標。雷射改Press／MovePressed／Release暫態手勢，只捕捉左鍵按住才發光；放開、取消／捕捉遺失、離開主畫布或切工具清空，停住保留光點。兩host右鍵／雙擊／圖層點選不再在雷射模式選取／編輯物件。十語手冊與新建指南同步；不改文件schema。初輪x64 build62.65秒0warning0error，最終封裝結果另補；本批App／實作測試／性能採樣未執行。仍1.0.17／1.0.17.0，未重包或提交Store。 [日誌](TOOL_CURSOR_LASER_2026-10-29.zh-TW.md)。

x64免安裝`tool-cursor-laser-2026-10-29-r1`已完成，來源`152c9e0c573997870da69de82473945c69c5bf6c`；ZIP 132918771bytes／SHA256 `d2640965a2ccfae543ed409f38607ff9852fb1140d0b4c87e016feb3f327ad20`。586 payload／196 source SHA及588 archive entries CRC核同，兩EXE x64，ZIP與交付Data使用者檔=0；本批使用獨立作品庫，沒有複製目前執行中的Store資料。51份Store檔SHA不變。App／實機／核心及實作測試／性能採樣未執行；待使用者試用，無Store重包／進版／上傳。 [產物紀錄](TOOL_CURSOR_LASER_ARTIFACT_2026-10-29.json)。


## 2026-10-24 — Store 1.0.17.0已提交更新審查（使用者回報）

使用者回報已提交1.0.17.0更新審查，目前等待Microsoft結果。此為使用者提供的狀態，未另登入Partner Center核對；尚無本批通過認證／發布的確認。套件沿用已交付的x64＋ARM64 bundle，不重打包或進版。 [送審紀錄](STORE_SUBMISSION_1.0.17_2026-10-24.zh-TW.md)。


## 2026-10-24 — Store 1.0.17.0提交包完成（待使用者上傳）

舊1.0.16.0商店包已存在，依使用者明確確認使用1.0.17.0新路徑，避免覆寫已製作套件。完整DPI／ARM64實機／WACK與性能仍有未驗收事項，不能因封裝成功視為已完成商店安裝測試。 [本批日誌](STORE_RELEASE_1.0.17_2026-10-24.zh-TW.md)。

正式商店包`dist/store/HeiBan-Store-1.0.17.0-x64-arm64.msixbundle`已完成，196654884bytes／SHA256 `f4caf4d9611ab901f236ec2640e0e0de2242d62f0b628ad48bbc7ec0f076ad78`，來源`1ebbeea2872ec2dbfcb61dd397e5a54fd15f21a8`。x64／ARM64建置56.80／59.69秒，均0warning0error；293來源SHA、兩架構manifest／十語資源／PRI／圖示與指南、ZIP CRC及內含包byte核同。42份舊Store檔（含18套件）SHA不變。未執行本批App／實作測試、安裝升級、WACK或性能採樣；未上傳、送審、發布。使用者可接續Partner Center上傳單一bundle。 [完整性核對](STORE_INSPECTION_1.0.17.0_2026-10-24.json)。

## 2026-10-24 — 筆刷單層捲動與目前工具色線

確認使用者所指為內外兩個垂直捲軸，保留顏色／粗細／透明度滑桿。主筆刷、螢幕筆刷與調色盤移除Content內層ScrollViewer，交由WinUI FlyoutPresenter內建容器限高捲動。共用ColorIcon只在目前筆／螢光／油漆／曲線／幾何工具顯示色線，選取／雷射／橡皮擦時不亮其他筆色線；隱藏保留量測空間。十語手冊與新指南同步。x64 build50.18秒0warning0error、核心2,365項通過；獨立資料實機核對一般／螢幕筆刷單一捲軸且可到粗細透明度、鋼筆與螢光單色線、一般矩形與選取／螢幕雷射狀態。完整DPI／四邊、ARM64、性能採樣未執行；版本仍1.0.16／1.0.16.0。 [本批日誌](BRUSH_FOCUS_2026-10-24.zh-TW.md)。

x64免安裝`brush-palette-2026-10-24-r2`完成，來源`bd61a87c7725a748b70dc2c961946c5300afc2a2`，ZIP 132914524bytes／SHA256 `7f059c38eeaa114a601c3ff7f691ff5cd3448fb8422981aa6866ed23480fa280`。586 payload／195 source SHA、588 archive entries及CRC核同、兩EXE x64、ZIP使用者Data=0、36Store檔SHA不變。最終包以獨立ui-verify啟動，指南可見、鋼筆單色線、筆刷UIA僅一個VerticalScrollBar，保留#123456設定；正常關閉且程序0後，接續上一版brush-palette-r1最新59檔25836882bytes，原前後與新逐SHA相同，原試用與其Data保留。 [產物核對](BRUSH_FOCUS_ARTIFACT_2026-10-24.json)。


## 2026-10-24 — 筆刷常用色與常駐雷射（實作／實機驗證）

依GO與「請實際驗證後交付」實作：移除無材質效果的八種筆刷下拉但保留BrushKind契約；新增共用PalettePreferencesStore／PaletteEditor，可＋保存當前色、去重、管理／右鍵移除、空列表與還原預設，profile原子保存及未知欄位保留，退出等待排隊寫入。兩host共用，色線共用包裝／僅色變更新，圖示與圖文模式保留。雷射與選取在分頁外常駐、常用預設含雷射且不重複，舊自訂配置其他選項不重置。十語介面0missing、十語手冊／新建指南同步。核心2,365項通過，x64修整後build50.46秒0warning0error；一般新增／移除、雙向共用色、兩畫布四分頁雷射、重複提示、畫線保存／回首頁重開已實際操作。最終包重開、色票保存與交付核對完成；無新性能採樣或Store操作。 [本批日誌](BRUSH_PALETTE_IMPLEMENTATION_2026-10-24.zh-TW.md)。

x64免安裝`brush-palette-2026-10-24-r1`完成，來源`07eaf2e96997f3e93892f65e4eb02ddaf4ce7a21`；ZIP 132913852bytes／SHA256 `923f1319036d430bc9914143d7f68d71eda15cfe2f269f2e0aced4f560efd09c`。586 payload／195 source SHA與588 archive entries CRC核同、兩EXE x64；ZIP使用者Data=0。最終包以獨立資料啟動，舊筆跡、色票與圖示色線正常；58檔／24795474bytes從使用者指定的canvas-recovery Data接續，原前後與新逐SHA相同。原試用與36Store檔SHA不變；另一份試用Data另存14檔414781bytes並逐SHA核同，未入Git／ZIP。 [產物與交付](BRUSH_PALETTE_ARTIFACT_2026-10-24.json)。

## 2026-10-24 — 筆刷色盤與常駐雷射（僅規劃）

使用者確認畫布修復OK，要求移除無材質效果筆刷下拉、＋增色／可刪除並保存常用色、筆工具下方筆色色線、雷射與選取跨頁常駐且預設常用。本輪靜態核對確認BrushKind選單與renderer未接材質、兩host固定色盤不同、已有共用工具列可擴充。詳細UI、profile色盤保存／未知欄位、舊配置遷移、執行次序與驗收見[開發計畫](BRUSH_PALETTE_TOOLBAR_PLAN_2026-10-24.zh-TW.md)。未修改程式／編譯／測試／封裝／進版，等使用者續接；仍以canvas-recovery為現有試用，不重做Store。

## 2026-10-24 — 畫布空白退化修復（x64實機流程已驗證）

舊eraser-laser包已在隔離資料重現：指南120物件畫面空白，畫線後保存為121物件，輸入與縮圖路徑仍活著。可選板擦PNG不再阻擋必要資源初始化，改BaseDirectory stream載入；主host捕捉非COM失敗並回退／顯示重載，首幀前禁止新增隱形筆跡。修正版x64 build29.18秒0warning0error；Computer Use實測指南可見、新建筆記→畫線→首頁縮圖→重開筆跡可見。再正常退出、強制XAML且暫移測試PNG，重開舊線與畫新線皆可見；診斷記optional-eraser-art/FileNotFoundException/0x80070002，沒有卡住畫布。測試全用獨立HEIBAN_WINDOWS_DATA_DIRECTORY，不寫使用者作品。原舊版現場例外stack未取得，未把推論當HRESULT實測。版本仍1.0.16／1.0.16.0；未量測性能或驗證ARM64／Store。 [修復與實測紀錄](CANVAS_RECOVERY_2026-10-24.zh-TW.md)。

x64免安裝`canvas-recovery-2026-10-24-r1`完成，來源`ebad4c3f8a470ec33de237e5cd1d0e318042bd15`；ZIP 132896794bytes／SHA256 `4a20e8db556d04cd79344d87e15d36135bb9ce59714e1091281c9a1b81ed4cb8`。586 payload／191 source SHA、588 archive entries與CRC核同，兩EXE x64；ZIP使用者Data=0。最終包以舊隔離資料打開，舊版看不到卻已保存的筆跡與指南文字／圖形恢復可見。所有測試程序正常退出後接續舊eraser-laser使用者Data 58檔／25080400bytes，原前後與新逐SHA相同；原trial保留，36份Store不變。 [交付核對](CANVAS_RECOVERY_ARTIFACT_2026-10-24.json)。

## 2026-10-24 — 中鍵手形、即時擦除與平滑雷射（候選試用）

前批畫筆獲使用者「順暢很多」回饋，非毫秒量測。本批中鍵／空白鍵平移顯示握手游標，釋放／取消恢復；鎖定視角不平移。一般／螢幕圓形擦除與板擦改輸入驅動單worker接續處理，移除16ms啟動輪詢；穩定隔離預覽物件，避免每批重複深拷貝存活筆跡。一般畫布擦除與拖曳板擦共用立即呈現，仍放開flush後一筆Undo。參考GitHub Mac雷射26ea834：共用renderer改二次平滑連續漸細輪廓、柔光／白芯／徑向光點，兩畫布一致，十語手冊同步。最終x64 build20.79秒0warning0error；App／實作測試／新性能採樣未執行。完整scene重畫與screen回讀仍在，手感待實機；仍1.0.16／1.0.16.0，未重做Store。 [日誌](ERASER_LASER_PAN_2026-10-24.zh-TW.md)。

## 2026-10-24 — 主畫布直接呈現與延遲診斷（試用完成，待實機）

使用者GO續接轉角跟筆問題。主畫布共用renderer改由單一CanvasSwapChain直接提交，活動筆跡不再多等一次CanvasControl.Invalidate；非筆跡更新合併、240Hz提交上限／末點timer，閒置不輪詢。solid raster改16段小批次，尾巴仍到最新點；原點列、平滑與逐筆Undo不變。保留XAML人工比較／graphics錯誤回退，新增schema3事件→Draw／Present及端點一致性彙總。x64最終build23.79秒0warning0error，沒有App／實作測試／新性能數字，50ms尚未驗收；仍1.0.16／1.0.16.0，不重做Store。 [本批日誌](IMMEDIATE_INK_2026-10-24.zh-TW.md)。

x64免安裝`immediate-ink-2026-10-24-r1`完成，來源`acb64fb2dc676f5ff6d5ff616d74bda5ce5db288`，ZIP 132882435bytes／SHA256 `c71d282d8a362b84672befdfa418ff1da527ee2e7352f2173e28ad42ebfec6f2`。586 payload／187 source SHA及ZIP CRC核同，ZIP使用者Data=0。確認無HeiBan程序後接續52檔／24902680bytes、原與新逐SHA相同；原trial保留，36份Store檔SHA不變。App／實作測試／新性能採樣未執行，未重包／提交Store。 [交付紀錄](IMMEDIATE_INK_ARTIFACT_2026-10-24.json)。


## 2026-10-23 — 轉角跟筆仍明顯延遲（僅分析，待下一輪調校）

使用者試用後回報曲線較不明顯、方形／三角形轉角出現系統游標領先筆跡的空白距離；前批未達手感要求。確認尾段有畫到最新接收點，不能把一段暫態曲線誤作刻意等待下一點。下一輪先分辨系統游標／App提示／筆跡端點、UI與GPU排程、轉角平滑與每幀raster同步，暫定端到端P95<50ms方向，非已測成績。今天不改程式／不編譯／不測試／不打包，2026-10-24由使用者續接，未排程。 [分析與交接](CORNER_INPUT_LATENCY_REVIEW_2026-10-23.zh-TW.md)。

## 2026-10-23 — 畫筆即時預覽與收筆分離（x64編譯成功，待實機）

現有分工仍卡頓，不能歸因「拖曳時已在建立永久物件」：source顯示其在放開後才建立。確認同步收筆JSON、主游標更新、全尺寸clip與screen大陣列成本並降低；沒有實測證據可宣稱其為所有停頓唯一原因。solid尾段縮短至一段；dashed保留64段phase邊界及完成向量fallback。UI排程／scene完整重建／GPU回讀仍待量測。 [本批日誌](INK_PIPELINE_2026-10-23.zh-TW.md)。

交付工具初次用Path.with_suffix錯把含版號路徑截短，改明確附加.zip；接續Trash遇Windows長路徑copy2失敗，改用\\?\前綴複製與完整枚舉／逐SHA，最後52檔核同。原資料未刪；不把工具複製問題記成App已實測錯誤。 [產物紀錄](INK_PIPELINE_ARTIFACT_2026-10-23.json)。

## 2026-10-22 — Store 1.0.16.0更新包完成（待使用者上傳）

舊1.0.15.0已存在，不能覆寫舊byte作更新。使用者明確確認1.0.16／1.0.16.0後同步三處版本，以新路徑建立正式提交包。前批功能／性能的實機未驗收事項仍依歷史紀錄保留；本批只做封裝資源核對，不把使用者「準備更新」補寫成完整測試報告。 [本批日誌](STORE_RELEASE_1.0.16_2026-10-22.zh-TW.md)。

## 2026-10-22 — 常用清除、圖示與圓形橡皮擦（x64試用完成，待實機）

使用者回報兩畫布圓形橡皮擦卡頓。確認每事件同步全掃與切割，screen並反覆重建／全螢幕CPU回讀。已將幾何計算移至順序worker並按16ms發批次，只在擦中時發布快照；尚未消除大型場景重畫與screen回讀本身的成本，未取得新版性能實測。圖形圖示差異確認為PathIcon填色／Create描邊路徑差異，改共用選單。 [本批日誌](ERASER_TOOLBAR_ALIGNMENT_2026-10-22.zh-TW.md)。

## 2026-10-22 — 工作列圖示粉色底板（x64試用完成，待實機）

症狀為工作列圓角Logo外粉色方框。排除來源PNG及目前portable EXE內圖示本身含粉色；已確認Store缺unplated targetsize資源，官方說明此缺漏會加系統底板。補資源並改善多DPI ICO；截圖通道、現場Shell快取及實際改善尚待使用者核對，不能僅由資源完整宣稱粉框已實機消失。 [本批日誌](TASKBAR_ICON_2026-10-22.zh-TW.md)。

## 2026-10-22 — 自由筆跨越舊筆跡凸凹（x64試用完成，待實機）

症狀：新筆跡跨舊筆跡突然凸凹、類似被吸引／排斥。確認磁鐵開啟且自由筆每個點都查舊筆跡索引並替換座標；非僅渲染延遲。兩畫布改幾何工具才吸附，自由筆保留原輸入、跳過索引查詢／建立。最新schema2心跳P95=50.548ms、max205.9376ms，仍有排程延遲，兩次負載不同不能作受控性能比較；修正效果待實機。 [本批日誌](FREEHAND_MAGNET_2026-10-22.zh-TW.md)。

## 2026-10-22 — 真實採樣、轉角與板擦卡頓（x64試用完成，待再採樣）

使用者補充矩形轉角與板擦筆畫增多特別卡。舊trace未含板擦且無GC pause數字，不能把93次GC2等同卡頓原因。已找到板擦同步熱路徑並改背景批次，畫筆尾段未變仍重建的成本也減少。尖角因果仍需新scope採樣；永久合併筆畫只減物件數，不能涵蓋單筆角落或輸入事件等待。 [本批日誌](ERASER_AND_INPUT_QUEUE_2026-10-22.zh-TW.md)。

## 2026-10-22 — 畫筆與工具切換停頓追查（x64試用完成，待實機採樣）

症狀：畫線途中、放開／下一筆及切工具均停頓。可確認程式成本已修，尚無GC pause／CPU／GPU百分比或端到端延遲數字可歸因。圖釘舊指南25個即使畫外仍每幀new format／DrawText，現在裁切與cache。主畫布仍CanvasControl XAML排程；螢幕畫布仍CPU GetPixelBytes回讀，記為未解架構限制。 [本批日誌](INK_LATENCY_2026-10-22.zh-TW.md)。

## 2026-10-22 — 常用工具與完整無邊界指南（x64試用完成，待實機）

前批範例只有三頁筆跡／圖形，未覆蓋工具且非無邊界；新生成器使用25章全部段落、工具catalog覆蓋契約與章節圖釘。舊範例可能經使用者修改，不直接覆寫，另建v2。手冊矛盾文字同步修正；初次搜尋萬用路徑rg error123與Python cp950顯示阿拉伯文失敗，改目錄-g與UTF-8。實作測試未執行。 [本批日誌](TOOLBAR_GUIDE_2026-10-22.zh-TW.md)。

## 2026-10-22 — 四項繪圖操作改善（x64試用完成，未進版）

工具列預設全開，完全未變更的舊精簡預設升級展開，自訂顯隱／順序保留；恢復預設亦全開。首次使用加入十語三頁可編輯「操作說明 · 工具練習」作品，以固定ID與marker避免重建或覆寫。畫筆／螢光筆／油漆筆刷完成不自動選取，V可選、雙擊開詳細。新增單物件ink Undo紀錄，減少逐筆全文件快照與UI刷新；主畫布可將新筆跡接入相同viewport的scene，其他操作完整重畫。板擦沿原斜長軸縮短20%、厚度／左高右低保持，hit path／擦面共用矩陣。十語指南同步，沿用1.0.15來源metadata的開發候選，不代表新正式進版或Store更新。中途x64 build 0warning0error／56.18秒；App、實作測試、性能與硬體驗收未執行。x64免安裝drawing-flow-2026-10-22-r1封裝成功，132641278bytes／SHA256 `1d2aa0b57ab90f6fcd75570d93b07930127b4343d4fe063afd158b2c38ee9f71`，583份payload與173份來源SHA核同、十語各三頁範例齊備。舊試用27檔／24344718bytes核同接續；清理舊runtime釋放455073499bytes，原資料另保留備份。等待使用者實機驗收。[本批日誌](DRAWING_FLOW_2026-10-22.zh-TW.md)。

## 2026-10-15 — 商店套件完成與隱私文字更新

商店包`dist/store/HeiBan-Store-1.0.15.0-x64-arm64.msixbundle`已完成，195664137bytes／SHA256 `a889482ff3aa171569ce415fc285340b26742528af4306a3e0a0e3d6fa07eb96`；來源`ceed5f96a7241a9561380b4f3cfb596718fba317`。x64／ARM64分別61.69／51.11秒，均0warning／0error。218來源SHA、ZIP CRC、身分／架構、十語手冊與板擦資源核同；原12份Store套件SHA不變。使用者接手Partner Center，助手未上傳／送審／發布。本批App／實作測試／WACK未執行。 隱私文字已更新，明列本機轉換及PDF／HTML保留完整原稿（含其他頁面、隱藏物件）；目前畫面／選取匯出範圍不限制內嵌原稿，僅分享可見內容請用PNG。沒有改動既有匯出格式。

## 2026-10-15 — 使用者核准本系列商店更新（1.0.15.0封裝中）

使用者試用後明確指示再次更新Microsoft Store，採下一未使用版號1.0.15／1.0.15.0；同時更新App、manifest與StoreIdentity，保留歷史候選與上架包。包含本系列繪圖／磁鐵／PDF與PowerPoint圖片頁交換、工具列及原創鏡像板擦、十語UI／手冊與自動存檔設定。Package-Store增加FormalVersionApproved記錄旗標，預設仍未核准；本次不另增功能、不改作品格式。實作測試未執行；使用者同意更新不等於Microsoft認證通過，實際提交狀態另記。[本批日誌](STORE_RELEASE_2026-10-15.zh-TW.md)。

## 2026-10-15 — 更多板擦入口與左高右低鏡像（封裝中）

工具列更多新增「顯示板擦」勾選項，保存偏好、失敗還原；右鍵隱藏共用保存入口。保留原創PNG，僅Image中心ScaleX=-1呈現左高右低；共用12點輪廓x→1-x，抓取／提示／擦除同步。十語手冊重新產生25章62段，版本仍1.0.14候選。未執行App／實作測試，待使用者實測。[本批日誌](BOARD_ERASER_ENTRY_MIRROR_2026-10-15.zh-TW.md)。

## 2026-10-15 — 板擦透視方向不符磁吸板面

症狀：前批露出側壁與felt側層，看起來是商品圖。原因可確認為生成採斜角商品視角，並以偏移底面校準擦除。使用者要求應垂直看向板面。改以嚴格俯視原創透明圖，移除透視偏移與分離抓取面，12點alpha凸輪廓共用抓取／提示／擦除；圖片本身平面斜放，不追加旋轉。十語手冊已同步；實際擦拭、取消、Undo及4K觸點仍待使用者驗收。前批嘗試與提示保留歷史。[本批紀錄](TOP_DOWN_BOARD_ERASER_2026-10-15.zh-TW.md)。

## 2026-10-15 — 斜角板擦與水平擦除範圍不符

原木質板擦與132×40軸向矩形不適用於斜視角設計。改凸接觸面裁切，同一輪廓畫提示與轉world擦除；握柄偏移保持，透明角落不觸發。第一張依照片造型生成後，使用者要求更原創，改未附圖片的新文字生成；所有第一張校準參數均由最終紙白／霧綠圖覆寫。最終PNG外部RGB有灰值但alpha0，Runtime透明；只讀alpha校準抓取輪廓，沒有用Python處理圖像。中途編譯成功不作最終材質驗收，詳細命令／結果見斜角板擦日誌。

## 2026-10-15 — 教學影片的候選版與手冊差異（文案已標示，錄前待確認）

編排開始時手冊仍稱木質／矩形板擦，而斜角板擦批次已在改造型及擦面；本批進行中另一工作同步了手冊，已重新讀取，腳本仍用「右下角板擦」通稱並要求錄前核對成品。最新文件交換／磁鐵／工具列也屬開發候選，不可把公開下載直接當作包含全部來源功能。這是文件／拍攝基準差異，本批沒有實機重現新App故障。腳本記錄固定單一成品、核對功能與版本，候選功能須明示，原開發批次保留。螢幕畫布、PowerPoint依賴、靜態圖片匯入與外部錄影均有明確界線。公開Store頁本次網頁工具無法讀取，未推定下架；GitHub較早快取不作最新版本證據。[腳本](YOUTUBE_TUTORIAL_SCRIPT_2026-10-15.zh-TW.md)／[製作紀錄](YOUTUBE_TUTORIAL_PRODUCTION_LOG_2026-10-15.zh-TW.md)。

## 2026-10-15 — 兩排工具、部分磁鐵與系統色混入

圖文區RunLength硬限540 DIP，所以4K亦換行；改依工作區計算單行容量與箭頭分組，窄視窗不刪工具。磁鐵矩形原僅四角、無中點／中心，圓首點其實為外框角而不在圓上；加入幾何參考及兩宿主中心拖曳，不把原已存在的pointer-down snap誤記為完全未接線。首點實際操作仍待使用者驗收。

r1 build兩處Windows.UI.Text.FontWeights CS0234造成其餘XAML連鎖錯誤；改Microsoft.UI.Text後r2成功0warning／0error。實際UI發現CheckBox靜態主題別名仍用系統紫色，查本機SDK generic.xaml補控制項語意brush；r3亦0warning／0error，最終顏色及混合DPI待實測。後續截圖回傳內容與目標視窗不符，未保存、未操作背景視窗、未當新手冊圖；保留前批四圖並註記排版以目前程式為準。完整失敗／限制見本批日誌。

## 2026-10-15 — 繪圖流程、三角形預覽及巢狀工具列排解

主畫布線／形狀提交會明寫切回select，selected一出現就建立快速列；改持續繪圖及明確雙擊ID開詳細。三角形暫態同時誤用CurvePreview及平滑筆跡renderer，兩層均改成多邊形折線，永久物件格式不變。

新增labels後主示範啟動出現WinUI fail-fast（0xc000027b）；隔離UnhandledException記錄0x800F1000定位SizeChanged內重掛Select。只改Parent查詢仍失敗，加入呈現快取與重入守護，尺寸事件只量測後解決。screen四邊原生檢查再揭露清根後巢狀按鈕尚屬舊面板，以及工具無Tag被分組為palette；改清根前拆下所有工具、補Tag後，四邊labels／三點三角形／連續矩形／磁鐵原生檢查全過。舊錯誤檔保留，最終結果另有時間與screen欄位可區分。磁鐵、PDF圖片頁、Office需求與未驗收邊界見[本批日誌](DRAWING_WORKFLOW_2026-10-15.zh-TW.md)。

## 2026-10-13 — 試用封裝腳本的PowerShell 5.1解析差異（已繞過）

症狀：以Windows PowerShell 5.1呼叫`Package-PortableTrial.ps1`時，`git ls-files`路徑規格中的單引號萬用字元造成ParserError。原因可定位為該腳本語法在目前PowerShell 5.1 parser下不相容。當次命令在腳本開始前中止，沒有寫入試用輸出；改以PowerShell 7執行同一工作區腳本後，試用包成功產生。此紀錄保留相容性症狀，尚未修改腳本或承諾Windows PowerShell 5.1支援。

## 2026-10-13 — Windows 畫布選取物件後按 Delete／Backspace 無法刪除（已修復並更新本機 x64 測試版）

症狀：使用者於 Windows 本機測試時發現選取畫布物件後按 `Delete` 無法刪除，且懷疑與 Mac 鍵盤設計差異有關。
確認原因：
1. **WinUI 3 焦點鏈與輸入框焦點殘留**：`MainWindow.xaml` 的 `CanvasSurface`（`CanvasControl`）原設 `IsTabStop="False"` 且 `CanvasSurface_PointerPressed` 設 `e.Handled = true`。當開啟作品隱藏 `HomePanel` 或重繪 `SelectionBarTools` 時，WinUI 3 將焦點移至 `Root` 外層的內部 `RootScrollViewer`，導致鍵盤 `KeyDown` 事件未經過 `<Grid x:Name="Root" KeyDown="Root_KeyDown">`；此外若先點擊過 `Inspector` 的 `NumberBox`／`TextBox` 再點畫布選取物件，焦點仍留在輸入框而被 `e.OriginalSource is TextBox or NumberBox` 擋下。
2. **Mac 鍵盤與筆電 `Delete`／`Backspace` 鍵碼差異**：Mac 鍵盤上的 `Delete` 鍵在 Windows 送出的是 `VirtualKey.Back`（`Backspace`），而 `Root_KeyDown` 原僅判斷 `VirtualKey.Delete`。
3. **螢幕畫布未綁定鍵盤刪除**：`ScreenAnnotationWindow` 僅右鍵選單提供刪除，未註冊 `KeyDown` 處理 `Delete`／`Back`。
排解：`CanvasSurface` 啟用 `IsTabStop="True" UseSystemFocusVisuals="False"` 並在點擊畫布、開啟作品、結束文字／圖釘編輯及工具列操作時呼叫 `FocusCanvasSurface()`；`Root.Loaded` 將 `Root_KeyDown` 同步掛載於外層 `RootScrollViewer`；主畫布與螢幕畫布同時支援 `VirtualKey.Delete` 與 `VirtualKey.Back`（排除文字編輯狀態）。Core 2325 項測試與 x64 Release publish 通過，已更新本機 x64 測試執行檔。

## 2026-10-13 — screen補上停筆一秒轉直線（來源接線、待驗收）

主畫布已有近直線幾何辨識與停筆計時，screen原本只保留自由筆跡。新增Core共用近直線判定，screen在持筆期間每100ms觀察native overlay點列；最後一次超過12 DIP的移動後，符合長度／彎曲容差且停住滿一秒才將活動預覽端點化，放開後才提交一筆line物件。取消、完成與Dispose停timer。未build／測試／實機，DPI、滑鼠與筆裝置結果尚待驗證；尺規／圖片匯入／圓規等差異仍在。

## 2026-10-13 — 工具列來源清單重複與screen焦點每幀輪詢已整理（待實機）

先前screen工具名稱／按鍵另存於`ToolbarUi.ScreenTools`，實際能力再存於`ScreenToolbarSupported`，容易在兩份清單改漏；現已移除screen視窗私有能力清單，改由Core policy投影一般工具catalog並只暴露已接handler項目。screen填色按鈕原固定佔用一格，現放入「圖形」選單，十語手冊已同步。渲染timer原16ms取樣前景視窗，焦點恢復改250ms獨立timer並在切換／離開時同步取樣。

未解：screen功能集合仍少於一般畫布；尺／圖片／圓規／計算機／計時器等差異仍存在。套索、便條紙、膠帶與停筆轉直線已接線但未驗收。Core／renderer包體仍未變；Store MSIX的ML／AI載荷雖已靜態確認存在，但刪除相依會改SDK／native runtime，未經同來源package與功能回歸驗證，故未排除。未build或實機，以上源碼行為待編譯及使用者測試確認。[本批日誌](WINDOWS_OPTIMIZATION_BATCH_2026-10-13.zh-TW.md)。

## 2026-10-13 — 工具列差距：第一批已修正共用設定與形狀入口，主問題仍開啟

使用者授權開始WT工作後，screen開始載入一般`toolbar.json`，`ToolbarContentPolicy`共用順序／顯隱並排除pins／viewLock；screen自訂選單只列已具handler的共同工具。四個獨立形狀按鈕改成九種形狀選單，screen preview／fill支援多邊形。這處理了工具次序來源、部分工具重複UI，以及多邊形無入口的明確原因。

尚未解決：screen沒有主畫布的尺規、貼紙與圖片匯入、圓規、計算機／計時器、完整手勢（含自由套索及停筆轉直線），面板也不是同一實作；主工具列可見而screen不支援的項目仍要以能力矩陣完成，不得只新增圖示。來源目前沒有build／測試授權，因此編譯與操作結果未知。追蹤[第一批日誌](TOOLBAR_ALIGNMENT_2026-10-13.zh-TW.md)與[原始差異規格](TOOLBAR_AND_SIZE_REVIEW_2026-10-13.zh-TW.md)。

## 2026-10-13 — screen工具清單與一般畫布差距

使用者指出只應差圖釘／zoom。確認原因：一般ToolbarPreferences動態完整catalog與形狀選單，screen仍11工具硬編碼及独立brush／layers／更多；OnPointer只建4種基本形狀，未接一般尺／圓規／多種命令與停筆直線。共同renderer／EditorSession及button factory不等於完整操作共用。

本批只調查與列WT-01–04，問題尚未修復／驗收。只複製圖示不足，需共用能力描述／session命令、native adapter及設定；跨DPI／多螢幕／文字／Undo待驗收。搜尋大.build耗時中止，猜不存在partial檔名改rg --files，字面萬用路徑os123改目录／-g，README標題錯使整批patch未套用後依真標題重做。詳[日誌](TOOLBAR_AND_SIZE_REVIEW_2026-10-13.zh-TW.md)。

## 2026-10-13 — 免安裝包體分析不可直接當Store減重結論

症狀：先前通用分析以Updater82.83MB作優先候選，但使用者實際關心Store。原因：混用Portable與MSIX發行管道；Store腳本與原payloadChecks已排除Updater，優化helper新增商店節省0MB。更正：在減重報告分開比較主App相依與官網更新程式，Portable ML載荷僅作參考，不當MSIX確定減少量；待Windows端以同來源兩CPU成品拆解核對。

最新Store使用guides候選95.55MB／98.12MB（原機JSON），不沿用稍早95.45MB批次或把193.68MB雙架構bundle當用戶下載量。詳[報告](WINDOWS_SIZE_REDUCTION_PLAN_2026-10-13.zh-TW.md)。本批沒有新的App故障重現或減重修復，不以文檔完成標示元件已移除。

## 2026-10-12 — 手冊單語／過時內容／兩個開啟入口

首頁LaunchUri與作品LaunchFile各硬編碼正體中文HTML；十語介面仍開中文且label標正體中文。舊開始章一律auto-save與screen固定尺寸／scroll說明已過時。改共用LaunchFile、current language路徑及fallback，重新編排十語操作契約，修正相關說明。原HTML單行使初讀輸出截斷；Python -c嵌套引號SyntaxError未改文件，改存HTMLParser脚本讀段落退出0。沒有App／母語／RTL操作驗收；詳MULTILINGUAL_GUIDE日誌。Store同版防覆寫阻礙開發包，新增label隔離，不改版本規則。

## 2026-10-12 — 正式版號增加過早

症狀：未完成整系列開發及實機／回歸驗證，就先後建立1.0.13、1.0.14。可確認原因：助手將「希望盡快更新」及封裝成功解讀為進版授權，混淆開發候選與正式發行時點。使用者更正後採批次標籤／commit追蹤，正式进版由使用者在整批驗證後決定；候選包撤回立即上傳建議但保留原檔／SHA與歷史。未靠回寫artifact或刪檔掩蓋錯誤，沒有Store發布動作。規則已加入平台AGENTS／DECISIONS／私人交接；本批沒有新測試結果。

## 2026-10-12 — 保存模式與退出回饋

主每15秒／screen修改停止1秒後保存沒有用戶開關；snapshot與縮圖有同步UI負荷，存檔本身與IO在worker，但不能因此保證無卡頓。新增auto-save=false政策及各timer守護，關閉途中不取消已開始的原子保存。新增關閉ProgressRing及失败保留，补匯入前保存舊作品。Frame動畫仍需實機查看，文件Clone一致snapshot仍在UI線程。

r1 x64退出1、26.73秒、1warning／93errors；兩Grid.IsEnabled CS1061是根因，其餘大量Ui.Text／Ui.Tooltip是assembly未產生的連鎖XAML錯誤。改ContentControl輸入容器，r2退出0、31.31秒、0warning／0error。apply_patch半行匹配失败、遷移substring count2拒絕、Python stdout cp950乱碼與調查錯檔名皆記阶段日誌；不是App或測試失敗。尚無動畫／強制關閉／磁碟失敗／混合DPI驗收。

## 2026-10-12 — 重複chrome與高頻儲存圖示配置

工具列介面建立分兩宿主，同一畫圖Core／renderer類別共用，另NativeOverlay為螢幕穿透需求。重複button label／line menu／RTL政策改共同factory；生命周期仍保留，防止不同資料／座標混用。InvalidateCanvas每次重建SaveStatusDot控制項的原因由源碼可確認，已用state／tooltip比對抑制；實際FPS改善未量測。

graphify hidden .build corpus偵測0檔、root無graph的query --help報錯、StoreIdentity調查路徑寫錯皆已修正調查方式。graphify自動在源碼目录產生cache，確認是本批產生、無資源註冊引用後移入ignored .build；原碼及歴史不刪。詳細命令／編譯與封裝結果见階段日誌。

最終r2 x64 Release build：退出0、0警告／0錯誤、28.23秒；十份完整資源嵌入DLL、literal來源鍵無缺項為靜態檢視，非App／測試驗收。最後文字屬性展示补強由新Portable publish重新編譯，封裝證據另記。

## 2026-10-11 — 多語言建置與尚未驗收

第二輪build 17.61秒退出1、1warning／89errors：兩個MenuFlyout.FlowDirection CS1061阻斷生成assembly，連鎖XAML pass2 WMC1509／Ui附加屬性unknown及WMC9999。改MenuFlyoutPresenterStyle Setter（實際有FlowDirection的是Presenter／FrameworkElement）；不刪Ui服務來掩蓋症狀。首次53.04秒0warning／0error是修RTL前來源，後續結果另記[日誌](LOCALIZATION_2026-10-11.zh-TW.md)。

資源stdout cp950遇⋯編碼錯，生成器改UTF-8輸出；PowerShell字面萬用路徑rg及錯Common檔名調查失敗改目錄-g／Publish-Common。原生框架可能快取語言，系统檔案挑選器和低層例外保留來源語言；尚缺App實機切換／重啟／窄視窗／RTL及母語校閱，本輪不跑測試。

## 2026-10-11 — 一般畫布游標未生效、尺寸與背景選項缺漏

使用者實測一般畫布游標未生效而螢幕有效；前一輪native SetCursor／WM_SETCURSOR不能當已驗收主畫布方式。調查官方WinUI ProtectedCursor與SDK HCURSOR interop，改Canvas父容器XAML游標。原因為不同游標擁有層的推論，未做本輪runtime追蹤；硬體操作待驗收。

新建尺寸固定顯示且index0，導致infinite出現無意義尺寸、fixed預設A4。改模式顯隱與各類預設記憶；背景renderer與SVG有grid／dots／lines／staff，但Background_Click只有ChooseColor，故補共用樣式選單／transaction／epoch守護。首次build 0warning／0error，最終x64 build 0warning／0error、25.98秒，詳見阶段日誌。

盤點5份舊試用解壓目錄，其中3份已有Data，不能直接刪整包。新包封裝完成後先保留Data／未知或改動檔，確認來源範圍與正式發行排除後再刪舊runtime，清理明細另記。沒有讀取或公開作品內容。


## 2026-10-11 — 捲軸、拖曳缺乏視覺回饋與游標

使用者實際回饋：螢幕控制列捲軸、圖層只有放開閃動、形狀控制點沒有方向、粗線箭頭頭部過細、主工具列缺圖層。確認原因是中段 ScrollViewer Auto、拖曳只有文字提示、沒有 control-handle cursor 路徑、頭部硬編碼 2、layers 未納入可見工具設定。

實作換行面板、拖曳浮層與插入線、共享系統／自製游標、原生／SVG 線寬同步及工具列入口；第一次編譯 0 warning／0 error。後續靜態補 WinUI WM_SETCURSOR、取消清理與虛擬化列一致性；最終建置 0 warning／0 error、25.80 秒，詳見階段日誌。路徑讀取錯誤與工具呼叫語法錯誤未影響資料，已更正。沒有本批測試／App／實機 UI 驗收。


## 2026-10-11 — 首頁單擊、固定檢查器與工具列尺寸

症狀與確認原因：首頁 Extended 加「selectedCount > 0」顯示批次列，讓單擊進入批次操作感；Inspector 固定 XAML 同時包含工具與圖層；箭頭 fallback 尺寸依 strokeWidth 放大；螢幕工具列固定尺寸塞不下新增控制項。

排解：一般 Single／顯式 Multiple、依物件區塊顯示與獨立圖層、固定頭部預設且尺寸 slider、內容 Measure／DPI／工作區限制。腳本 XAML 第一段界線匹配到內層 Grid，尚未寫 XAML 即失敗；修精確外層邊界後續作。首次編譯未用舊尺長欄位警告，移除並重新 build。未執行實機 UI／DPI／拖曳測試，驗收缺口與逐項入口保存在[日誌](UX_ALIGNMENT_2026-10-11.zh-TW.md)。

初份 ux20 封裝後靜態排列檢查確認同側面板可能遮工具列；追加 margin 留白／可用高度重算，按 r2 新Label重新publish，不覆寫初份。r2 log 無warning/error，557 inventory／103 source hash 靜態核對及Store保全完成。沒有將封裝完成宣稱實體 UI 已驗收。

## 2026-10-11 — Trial封裝sidecar防覆寫條件

新wrapper第一包完成後，靜態檢視發現PowerShell`@($payload,$zip,$zip+'.sha256')`會拆出額外.sha256項，未正確守衛既存sidecar；payload／ZIP guard有效，未覆寫舊產物，也不影響App。改`($zip+'.sha256')`，新r2 Label重新publish／壓縮，兩包／log保留；最終557 entry SHA／93 source／空Data／PE／版本靜態核對通過。沒有因紀錄要求自行跑App測試，初包是歷史候選、最終交付r2。

## 2026-10-11 — 候選有效性成本／編譯失敗

初次grid九欄record比對10000 p95約0.51→1.28ms，候選77個並未保證收益；明確欄位／增量更新只小幅改善，改非序列化bounds counter後acceptance0.36124→0.07980ms。explore全保留；相等setter吞signed-zero由靜態檢視抓到，改保存value、只對不等值增counter。

native foreach三元式的OrderedBoardObjects與IOrderedEnumerable無共同推斷型別，CS0173導致次生Xaml WMC9999；改顯式IEnumerable。失敗沒有native結果，後續x64／ARM64無warning/error及127 strict pixels通過。完整scene平移重跑有更慢結果，原因未確認；PERF05／busy profile待開發，不把波動歸因特定GPU／timer。

## 2026-10-10 — 流暢度基準的實際失敗與未解項

初CPU fixture的空心rect中心不是hit，修成填色與可命中點後重測，錯誤樣本獨立保留。原生舊binary先後兩次在overlay rect收筆strict比對失敗：272 byte最大差1、首點(1504,898)的R channel1→0；主畫布階段先寫獨立JSON，不能因process exit0稱全驗證通過。改DrawImage copy為同device／BGRA／96DPI的CopyPixelsFromBitmap區域複製後嚴格形狀／筆／選取等通過，未放寬容差。[證據](performance/2026-10-10-batch1/README.zh-TW.md)。

Core新增test漏傳Hit tolerance造成CS7036，補8後754項通過。熱路徑兩個capturing lambda即使候選早退也分配closure，改為局部for／四邊短路；零rotation命中避免新center與point。原生大量物件重建p95仍高且跨run波動，不能將所有症狀歸因排序；04／05待後續。真筆、混合DPI、device lost、ARM64原生與MSIX／WACK未驗收。讀錯來源路徑與PowerShell for直接pipe的錯誤／修正保存在本批日誌。

## 2026-10-10 — Partner Center 無法提交的階段已解除

前次使用者概觀截圖中套件已 Validated，屬性／清單／提交選項顯示完成，價格與年齡分級未顯示完成；建議重新進入檢查儲存與產生分級。無法只凭截圖斷言所有具體欄位的錯誤原因。此次使用者貼出「Submission 1：認證中」，確認依使用者資料提交階段已往前進。尚未確認通過與上架，也未登入後台；認證若失敗，依後續報告另記原因，不預先猜測。

## 2026-10-10 — 公開來源沒有對應私人管理庫

使用者需要跨電腦讀取私人產品記錄；主庫 API 顯示 PUBLIC，現有私人清單無 HeiBan 相關庫，指定新庫查詢回 repository not found，這是建立前的正常確認。另建立 PRIVATE HeiBan-private；確認 visibility 後才 push管理文件，並以 ls-remote 核本地／遠端。沒有把公開資料夾當作私人位置，也沒有搬入作品或密鑰。後續讀取需要相同帳號／協作者權限，不能因登入公開庫就宣稱具有私人庫權限。

## 2026-10-10 — MSIX 封裝調查

正式 Store 身分已取得，前批待提供問題解除。初次 MSIX SDK build 成功，但授權檔版本點號被當 PRI qualifier（17 個含 README），另缺 mspdbcmf（1 個 symbol 警告）。不把該 build 稱為無警告。README 以純檔名連結、封裝 CLI 關閉除錯 symbols；第一次以原始路徑排除 PRI 沒命中 SDK layout，改按 PackagingOutputs TargetPath 暫時排除純文件再還原。Package-Store 字串 `$arch:` 語法錯誤修正 `${arch}`；外層純 PowerShell 不能依未設定 LASTEXITCODE 推定成功。調查／最後結果見當批日誌，保留初包與過程證據。

最後有效方案直接過濾 SDK 生成的 PRI resfile 文件行，Content payload 不變；兩架構各 0 warnings／0 errors，25 授權完整原 byte。SDK 曾將模板 19041 覆寫為專案 17763，Store build 顯式 TargetPlatformMinVersion=19041 並加包內 guard，最後实际包確認 19041。未執行商店安裝／資料移轉／解除安裝、ARM64 原生與 WACK，因此仍是送審前待驗收項，不預先稱審核通過。

## 2026-10-10 — Store 正式身分尚待提供

使用者已申辦 Partner Center，但目前只有後台網址，未取得產品套件身分。網址不能確認驗證／名稱預留／產品存在；已請使用者從 Product identity 提供三個 manifest 欄位及保留名稱。等待期間完成官方規則調查、商店準備紀錄與上一批來源同步；不使用假的 CN 或把 package identity 偵測當作 MSIX 成品。資料遷移／解除安裝保留及 runFullTrust 送審尚需實際封裝驗收。搜尋曾包含不存在的 Services 目錄，記下 rg 路徑錯誤而未推測該目錄架構。

## 2026-10-10 — 自動更新實作／驗證

主機缺 .NET SDK，`dotnet --info` 僅 .NET 8 runtime；官方腳本隔離安裝 10.0.401 後 WinUI 建置可用。合併工具下載／啟動命令自動審查拒絕；分步下載、核官方 Authenticode 再以隔離位置安裝成功。Inno 官方繁體翻譯缺 23 新訊息、有 3 過期 key；初包使用英文 fallback 並 warning，保存補齊／清理後的翻譯隨 Packaging 發行。詳見本批日誌，不隱藏初次 warning。

更新測試先抓到 regex `$` 接受結尾換行，改 `\A`／`\z`；第二次中斷來自測試以 IOException 代替實際 InvalidDataException，補正測試捕捉範圍。69 檢查通過後，追加 PE／待更新架構共 73 檢查通過。

稽核確認 preview.6 FileVersion .6 大於 stable .0，僅數字判斷會跳過正式版；改看 ProductVersion 的語意版本，隔離實際 helper 的 preview → stable 通過。另稽核 helper 起動可能早於 App 釋放交接鎖，補短期重試；安裝架構遷移時 cache 可能仍有旧 pending，交接及 PE 再核架構。後兩項不是聲稱已有使用者遇到的實測故障；以隔離 fixture 補驗證。

Portable ordinary failure rollback、父程序退出後更新、其他視窗存在延後、Data hash／未知檔保全、損壞包拒絕、獨立 Inno 安裝／升級／測試註冊移除通過。真 GitHub 新 Release、ARM64 執行、完整硬體／商店／停電恢復未驗收；不以 synthetic 或 x64 smoke 替代。

## 2026-10-10 — 公開封裝／GitHub發布

首輪新手冊比對KeyError，ZIP使用Windows反斜線而查詢用斜線，已正規化entry索引及安全路徑；重跑保留原entry／EXE逐byte、PE／手冊／無Data檢查通過。draft target使用短SHA回422，改完整commit後成功；draft尚無公開tag endpoint回404，透過release清單／ID核對，publish後tag endpoint正常。新版7assets遠端digest／size及公開HTTP200後才刪舊5下載，源與舊歷史文本保留。


## 2026-10-10 — preview.5：右鍵阻斷物件選單

症狀是螢幕右鍵直接變「操作」，無法就地調整／複製／刪除。確認Objects.ScreenRightClick直接SetDrawing(false)，源於preview.4當時要求，並非命中或剪貼簿失效。依最新指示改命中物件ShowChromeFlyout，空白不切模式；保留工具列與快捷模式入口。原生驗證走實際OnPointer(right)，確認可用複製／刪除、多選文字保持、選取不新增Undo；驗證結果另記本輪報告。


right12p5-native的result／screen-result同輪success，實際路由／可用選單、多選保持與無新增Undo通過，四包安全交付Current1.0.12.5。CUA右鍵／普通工具列點擊均未可靠反映狀態，不當作實體驗收；保留此限制，不推定是新右鍵邏輯錯誤。

## 2026-10-10 — preview.4 螢幕物件與續編輯

色圓／dash只改預設、Capturecallback寫主作品、右鍵先攔成物件選單，已依最新使用要求改為選取物件編輯／截圖留screen／右鍵直接穿透；更多保留物件操作。首頁原None＋ItemClick，缺直覺選取；改Extended／Multiple、DoubleTapped及批次垃圾桶。

r1填滿Undo檢查讀Selected，但Core Restore會清選取，native helper保留仍存在ID後修正。r2大曲線局部畫面失敗，down從舊選取改空白時沒有清舊框的damage，已補；舊大曲線測試座標非實際曲線，改端點並assert不是marquee。r3全套通過，失敗證據保留。CUA click回-10005 noWindowsAvailable，未宣稱硬體點擊通過。

最終36預覽／收筆畫面逐byte相等；圖形／框選傳輸減少99.13%，原生同步中位24.7323→1.824ms；不是硬體端到端延遲，完整實機仍待驗收。

## 2026-10-10 — 1.0.12-preview.3 操作問題

確認的原因：Wheel普通分支平移；普通select缺marquee；螢幕框選固定Intersects；多點曲線hover漏Invalidate；ActivateTool載入工具舊色／dash；樣式圖示固定dash；PathIcon open path樣本不可見；模式圖示沒明確尺寸／中段center量測；截圖只畫白框；換工具重複Cancel／native模式更新；快捷列signature未含model引用且不更新樣式。已按本輪稽核修正。

原生兩次色圓檢查失敗closed，Activate單獨未解決；測試先讓連續關閉窗口的焦點事件完成再開面板後r3／r4success，保留兩個失敗result。CUA同時兩個版本時一次點擊沒有可靠反應，沒有把它算作硬體驗收。最終Core680、ARM64原生與PDF strict通過；首輪包因收尾新增修正不能部署，重封最終76來源。完整硬體／x64實機／Installer升級仍待驗收。

## 2026-10-10 — 整體操作卡頓

- 部署核對首輪未指定--current-user，以SYSTEM執行GetFolderPath(Desktop)為空，Join-Path退出1；已完成的payload核對不可視為捷徑檢查通過。改當前使用者重跑，版本／唯一程序／捷徑與549payload逐SHA全部通過。

- 第一輪封裝開始後才更新README，ARM64 Portable內說明仍p1；增加包內README逐byteassert後失敗，未部署。從同71檔來源以既有Portable腳本重封ARM64，重新核對四包。此檔時序不影響程式／HTML手冊版本；不直接略過驗證。
- Selected getter每個物件predicate又讀SelectedId，反覆搜尋整份文件；改單次PageObjects搜尋，100次／600物件461.2657→0.6635ms。
- 每次hover重繪整scene／文字重新排版；拆GPU committed scene與暫態overlay，文字style／span快取；300物件原生中位24.6737→1.0815ms，9畫面byte一致。
- 長筆跡拖動每事件逐點JSON clone／serialize；改preview位移，收筆一次提交；40事件2,000點92.7712→0.0142ms，commit0.633ms。壓力／傾角／未知欄位／Undo保持。
- autosave可在手勢與切文件間完成，revision也可能造成假Undo；DocumentEpoch／generation守護，transaction跟隨revision；screen timer避開draft／gesture。縮圖writer序列、舊revision跳過避免舊圖覆新。
- 偏好滑桿頻繁落盤、垃圾桶同文件兩次decode；400ms合併／worker落盤、一次讀metadata／舊垃圾桶對話讀取worker。
- 新screen performance helper少Engine using：CS0103 ObjectHandles未找到，衍生WMC1509／9999；補命名空間，最後ARM64 publish成功。驗證強制top／expanded，不依QA持久偏好猜初始尺寸。
- 第一輪快取P95 27.0384ms，最終1.6779ms，VM變異尚存在；完整硬體／IME／多螢幕仍未完成。見本輪性能稽核及原始JSON。


## 2026-10-10 — 1.0.12 介面與文字修正

- 左右工具列即使要求64 DIP，原生結果仍262px（200%）。只設定PreferredMinimumWidth／Height=1未解決；先收緊檢查以免誤報。SetWindowPos加入SWP_NOSENDCHANGING避免caption追蹤寬度干預，最後實測128×1376px通過；保留失敗JSON文字紀錄。
- 導入Shapes造成Path歧義CS0104，並衍生XAML WMC1509／9999；改Ellipse單一別名後原生編譯成功。
- 草稿右鍵開面板會轉移焦點，LostFocus提交會使面板修改丟失；取消LostFocus自動提交，改由明確完成或硬操作提交。新文字完成前不進文件，Esc取消不增加永久物件。
- 只選取未拖動也呼叫MoveSelection，更新UpdatedAt並建立無效Undo；只在座標改變時移動。原生Shift雙文字選取／右鍵保留兩物件／選取不加Undo／批次樣式Undo通過。

## 2026-10-10 — 本輪原生排解與驗證界線

| 症狀 | 原因／嘗試 | 修正／證據 |
| --- | --- | --- |
| 圖層名稱像亂碼 | 原本直接顯示UUID／英文type並拆展示字串找ID | typed layer row＋中文類型／內容／Name；Core與原生資料結果核對 |
| 原生第一次建置失敗 | LoadCursor缺PInvoke | 補Win32宣告後成功；首次失敗log保留 |
| PDF程式編譯失敗 | WinRT投影屬性為ShouldPrintBackgrounds | 改正複數名後原生編譯成功 |
| RichText／preferences新檔編譯問題 | TextDocument命名空間及多個屬性以逗號宣告不合法；Validation缺Models using | 分別修正，最終ARM64／x64建置通過 |
| PDF能由Poppler開卻strict parser失敗 | 原稿raw尾記在%%EOF之後，末尾不再合法 | incremental stream/xref；pypdf strict解析、中文字／向量及原稿4物件通過 |
| SVG底線未呈現 | text-decoration寫成underline none，CSS不合法 | 只組成有效decoration tokens；原生PDF視覺確認底線 |
| 高DPI螢幕控制列可能裁切 | AppWindow.Resize收實體像素，原數字當DIP | width/height乘DPI，3024×1822桌面控制列已查看 |
| prlctl -File／偶發exec失敗 | 引號或工具Invalid argument；直接傳字串不可靠 | UTF-16LE EncodedCommand及UTF8 BOM腳本；備份exec一次重試成功 |
| 模式切換後控制列可能被透明輸入層覆蓋 | SetWindowPos重新提升TOPMOST | SWP_NOZORDER保持順序，追加原生HWND次序檢查 |
| 螢幕工具列太大、空白太多 | 初版固定1080×210 DIP、標題／大文字按鈕／狀態各佔一列 | 依使用者Mac對照改680×80 DIP兩排，可收成680×48；另存／設定／手冊／清除收更多，原生1360×160px／收合1360×96px確認，淺色半透明外觀已查看 |
| 螢幕作畫不順 | 全桌面22MB讀回／複製，33ms排程，未落筆hover仍重繪 | committed快取、局部讀回／DIB／dirty rect、16ms與訊息座標；80樣本35.62ms→0.83ms；18組像素等價與雷射消退通過 |
| 縮小控制列後設定面板放不下 | ContentDialog限制在80 DIP root | 改不限制root的Flyout；原生IsConstrainedToRootBounds=false通過 |
| 工具列背景灰暗 | Window預設dark，只有內層light | 最外層Border RequestedTheme.Light，淺色Acrylic背景；實際查看文字對比 |
| 右鍵取消作畫後無法操作既有註記 | 舊路徑無條件切穿透 | 命中物件則保留作畫並開相容複製／副本／刪除／鎖定／層級選單；native命中與交易／Undo通過 |
| 全清除需進更多與確認 | 舊Clear ContentDialog | 主列垃圾桶及Ctrl+Alt+K立即清空所有物件／雷射，一筆Undo；native清空與ID完整復原通過 |
| 首頁多選切換COMException 0x8000FFFF | None selection mode的SelectedItems為不可修改collection | 只在Multiple／Extended時Clear，再切mode；原生收藏與全選／退多選通過 |
| 備份雜湊報missing但host檔案存在 | PowerShell5.1的Resolve-Path受MAX_PATH限制，UNC垃圾桶最長>260 | 最短備份名vm/c1；32個檔案逐SHA驗證成功，原Current未替換前不刪除 |
| Parallels點擊沒有觸發按鈕 | CUA只得到外層AX且截圖只看到hover，原因未確認 | 不把CUA嘗試當全互動驗收；隔離合成fixture呼叫真實native APIs，手動硬體試用仍待 |

包裝log由Windows PowerShell5.1 Tee-Object以UTF-16寫出，收尾轉UTF-8便於閱讀。失敗與舊文字紀錄留在build-logs/archive-before-1.0.8；不含使用者作品正文。

## 先前紀錄（歷史）


## 2026-10-09 — 螢幕畫布手冊超前來源

核對MainWindow與Engine未發現透明螢幕session、視窗與入口，手冊第18節卻宣稱能從右上＋選單開啟。已將來源手冊改為preview.5尚未提供、列明規劃入口與普通截圖第16節；W-S01新增首頁／導覽／更多入口與無作品啟動流程。既有發行包沒有重封，包內舊手冊待下次封裝更新。


## 2026-10-09 preview.5 修復與原生建置

| 問題 | 原因 | 本輪結果 |
| --- | --- | --- |
| 截圖可能貼入其他程式的圖片 | 全域剪貼簿變動沒有請求來源證明 | 改App自有框選／記憶體結果；取消、文件生命週期及Processing逾時守護延用 |
| 圓規筆尖難以拖動 | 預設筆尖與半徑把手同位置，半徑先命中 | 把手改65%半徑處，鎖定後停用；圓心拖動使用累積距離 |
| arc邊把手無法縮小／跨0°跳整圓 | 等比取最大軸，端點wrap以整圈修正；resize先命中 | 依實際變更軸決定直徑，端點角度連續展開；新增18項Core檢查 |
| Windows原生編譯失敗 | VisibleObjects.Count方法群組、Windows命名空間歧義、尺框5參數不符、VirtualKey缺using | Count()、global::Windows.System與StorageFile開手冊、InkPoint中心參數；ARM64 Release publish成功。亦修nullable與未await警告 |
| PowerShell封裝解析失敗 | UTF-8無BOM中文被PS5.1當本機codepage讀取 | 四份封裝腳本加入BOM後重新執行；保留首次失敗紀錄 |

驗證：Core／手冊475項通過；Windows ARM64顯示首頁與空白畫布。自有截圖原生視窗建立／取消／連續兩次清理檢查通過。CUA在Parallels內的點擊未觸發按鈕，使用命令列開啟隔離空白文件確認畫布；完整滑鼠／色輪／截圖置入互動未據此宣稱通過。


## 2026-10-09 第二次複核：接線已補，邊界仍需處理

本輪Core／手冊457項通過。上次圓規無Input／預覽、arc半徑未同步、Processing停止watcher、導航仍舊頂列、計算機無括號／鍵盤與計時器關面板無到時檢查，已在來源補接。新的核對確認截圖結果仍只有全域剪貼簿來源判斷、預設圓規筆尖與半徑把手重疊攔截、arc端點被resize優先命中與邊中縮小問題；完整浮窗／自訂計時及Windows驗收仍待辦。詳見 [最新複核](ANTIGRAVITY_PROGRESS_REVIEW_2026-10-09.zh-TW.md)。本輪只檢查並記錄，未修程式；下方保留歷史。

## 2026-10-09 Codex複核：前批完成聲明需更正

本輪重跑Core 433項通過，但圓規Core未接畫布手勢／預覽、arc把手只改框不改半徑、截圖仍無來源證明且Processing停止watcher、導航未換最新布局、計算機括號／鍵盤及計時器關面板後到時檢查尚未完整。詳見 [進度確認與補件](ANTIGRAVITY_PROGRESS_REVIEW_2026-10-09.zh-TW.md)。下方原Antigravity排解紀錄保留歷史，不代表全部驗收完成；本輪僅記錄缺口，未實作修正。

## 2026-10-09 靜態盤點：待實作／待 Windows 驗證

| 問題 | 可確認來源與原因 | 排解方案與實作結果 |
| --- | --- | --- |
| 最新功能基準落後 | Mac Release.json 已1.0.8，舊 W-V 工作單僅 UI 小批且排除新工具 | 已建立全新主計劃納入 AGM 正式範圍與透明螢幕畫布；完成第 0 批修復與第 1 批（W-N01～05、W-N15）實作 |
| UI 建置型別錯誤 (W-N00a) | Chrome 的 Button 字典與 StackPanel 直接 `??` 造成 CS0019 編譯錯誤；`MenuFlyoutItem.Icon` 指派 Viewbox | 實作 `GetToolAnchor(key)` 統一返回 `FrameworkElement`；`ToolIcons.CreateIcon` 產生合法 `PathIcon`（`IconElement`），排除編譯阻礙 |
| 工具自訂缺排序 (W-N00d) | 對話框僅勾選，存檔以固定 AllDefaultTools 重建導致順序丟失 | `ShowCustomizeToolbarDialog` 改寫為具備 ↑/↓ 排序與 CheckBox 顯示切換，保留使用者自訂順序並寫入偏好設定 |
| 截圖非同步安全缺陷 (W-N00b/c) | 剪貼簿異於基線不證明來源；BeginProcessing 回傳未檢查、置入提前返回仍提示成功；Processing watcher 已停；State getter 逾時副作用 | 消除 State getter 副作用改為 `CheckTimeout()`；加入 `BeginProcessing` 防重入；`CancelIfMatching` 隔離舊請求例外；圖片置入方法回傳 `bool` 真正加入才提示成功 |
| 操作列反覆重建 (W-N00e/f) | Draw enqueue RefreshSelectionBar，Clear Children 關閉互動中的 Flyout；dash 取最後 child 當 anchor 錯誤；固定尺框未旋轉避讓 | 抽離 Draw 繪製；拆分為 `RebuildSelectionBar` 與 `UpdateSelectionBarPosition`；`dash` 綁自身 anchor；採用 `VectorMath.ComputeRotatedRulerBounds` 精確避讓 |
| 新物件樣式接線不足 (W-N00g) | ToolStyle 無漸層端點，未選物件 SetFillGradient 只寫實色；Styled 未繼承 FillOpacity/Gradient；star 缺填色能力 | `ToolStyle` 補齊漸層欄位；`SetFillColor`/`Gradient` 寫入樣式；`Styled` 賦予新物件；`SelectionQuickActionCoordinator` 與 `ShowBrushSettings` 補齊 `star` 與 `arc` |
| arc 尚未可編輯渲染 (W-N04) | Windows具名模型與renderer缺arc；Mac已有arcRadius／arcStartAngle／arcSweepAngle | `BoardObject` 擴充 `ArcRadius`、`ArcStartAngle`、`ArcSweepAngle`；`VectorMath` 新增極值包圍盒與角度跨度命中；Direct2D 新增 `case "arc":` 圓弧與整圓渲染 |

歷史使用者問題與 preview.4 修正見 [互動紀錄](INTERACTION_FIXES_preview4.zh-TW.md)。本輪已跑通 433 項核心幾何與協調器斷言，0 失敗。


## 2026-10-09 — 公開包缺 license／精確 runtime 條款差異

症狀與證據：原 preview.5 Portable 無 license entries；GitHub來源MIT不代表NuGet二進位全部MIT。NuGetregistration直接解析會UnicodeDecodeError（gzip）。舊licenseUrl有deprecated／無關轉址。

處理：gzip解壓、HTTP Range讀官方精確nupkg的license／notice；Win2D轉址缺口保留。擁有者同意限定WindowsSDK例外；HeiBan本身與衍生仍須GPL開源。新InstallerZIP／Portable附GPL、exception、元件terms與原始notice；原EXE／payload／Data邊界保持，新公開SHA另計。公開採prerelease，沒有重跑功能／安裝流程。防止再犯：發行清單記精確版本及licenseFiles，公開打包檢查原包SHA，缺exception立即停止。

## 2026-10-31 — 工具輪盤狀態指示與螢幕雷射渲染排查

1. **螢幕畫布雷射尾跡斷落感（背後的線條有斷落缺口）**：
   - 症狀：螢幕畫布移動雷射指引時，後方光跡在轉彎或變速處呈現斷斷續續的空洞或白色凹痕。
   - 原因：`LaserRibbon` 建立封閉多邊形幾何時未指定填滿規則，Direct2D 預設使用 `CanvasFilledRegionDetermination.Alternate`（Even-Odd 奇偶規則）。當筆跡劇烈轉折時，左右平移 offset 生成的邊緣發生自相交（Self-intersection），環繞計數為 2 的重疊區域被判定在幾何外部，產生空心洞。此外尾端過期節點半徑歸零，退化為重合的線段。
   - 排解：`LaserRibbon` 明確調用 `SetFilledRegionDetermination(CanvasFilledRegionDetermination.Winding)`（非零環繞填滿），並在構建前濾除已過期與微小退化節點，徹底消除自相交造成的空洞斷落。

2. **螢幕畫布雷射移動卡頓**：
   - 症狀：一般畫布雷射極其流暢，但螢幕畫布雷射移動時有明顯頓挫感。
   - 原因：螢幕畫布依賴 `WS_EX_LAYERED` 透明分層視窗與 `GetPixelBytes` 進行 GPU→CPU 像素回讀。原 `RenderLaserTrail` 每幀在 `ds.CreateLayer` 裁剪層內建立 `CanvasCommandList` 並執行 `GaussianBlurEffect` 雙通道 GPU Shader，使得 CPU 在回讀前必須等待 GPU 管道刷新（Pipeline Stall），幀率驟降。
   - 排解：移除每幀臨時 CommandList 與高斯模糊 Shader，改採兩層柔和向量光暈 ribbon（外光暈 2.5x / 內光暈 1.55x）直接以向量幾何與 Alpha 混合渲染，完全不使用額外 GPU 中間紋理，消除了 GPU 停頓。

3. **雷射設定面板阻塞畫布點擊與覆蓋工具列**：
   - 症狀：螢幕畫布開啟雷射設定時錨定於頂部左側 `_mode` 按鈕，遮擋常用工具；調整滑桿後點擊畫布不會自動套用且被阻擋。
   - 原因：螢幕畫布浮窗錨定對象固定傳入 `_mode`，且只有在點擊「套用」按鈕時才把滑桿數值存入 `_laser` 物件；指標進入 `OnPointerCore` 時先被雷射分支攔截，未關閉 `_chromeFlyout`。
   - 排解：錨定對象改為雷射按鈕（若無則更多按鈕）；移除「套用」按鈕，參數變更即時生效；`OnPointerCore` 在點擊時主動提交並關閉浮窗，主畫布亦設定 `DrawingArea` 穿透，點擊畫布即時套用並進入作畫。
