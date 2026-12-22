# Windows 開發決策

## 2026-12-22 — Windows 1.1.7 文字編輯與商店封裝

移除文字格式的手動範圍切換。讀取工具列狀態只取目前範圍，變更格式時若無選取就擴展獨立 Story 範圍，保留原輸入點。色輪合併待處理輸入，提交前排空，文件格式不變。

[驗證與封裝紀錄](STORE_RELEASE_1.1.7_2026-12-22.zh-TW.md)

## 2026-12-20 — Windows 1.1.7 文字操作、停筆與擦除

打字機與便條紙共用編輯頁面，字元作用範圍顯式切換，重新選字限縮範圍，對齊與背景屬整個方塊。HeldInk 以顯示 DIP 決定停筆，預覽保留原始取樣，放開才產生一次歷史。閉合形狀沿用原筆刷筆跡，無格式遷移。擦除預覽只刪除或插入片段，保留其他物件順序及身分，故可只記錄前後變動位置與深拷貝。混合交易沿用完整快照。局部重繪固定全螢幕座標，保留原畫面比較精度。[開發紀錄](INK_TEXT_1.1.7_2026-12-20.zh-TW.md) · [檢測計畫](CANVAS_EXPERIENCE_PLAN_1.1.7.zh-TW.md)

## 2026-12-16 — Windows 1.1.6 畫布效能改善

重用最近一次稀疏視野前，必須仍是同一排序來源、相同世界座標視野，且逐一核對邊界版本。頁面與可見性在列舉時即時判定。擦除候選緩衝只屬於本次手勢的循序工作執行緒。 [本批紀錄](CANVAS_PERFORMANCE_2026-12-16.zh-TW.md)

## 2026-11-21 — 文字分頁與排版重整

Windows 1.1.6 文字編輯改三分頁及明確格式範圍，字色／選字螢光底色／方塊背景分開。螢幕側欄編輯時展開完整寬度，分頁切換同步視窗高度；直排及上中下對齊有共用renderer即時預覽，原生輸入維持橫排。按格式區段讀取代替逐字原生查詢，20000字測得1區段。Core6918／Optimization68、九步原生與資料驗證通過，真實手感待試用。[本批紀錄](TEXT_RIBBON_2026-11-21.zh-TW.md) · [驗證摘要](TEXT_RIBBON_VERIFICATION_2026-11-21.json)。

## 2026-11-21 — 螢幕畫布與文字編輯

Windows 沿用 1.1.6。修正螢幕畫布 Delete、右側握把及文字編輯時失去握把；共用格式列採色圓，新增對齊、格式複製與文字方塊外觀，兩畫布支援外部純文字貼上。Core 6,915／Optimization 68、九步本機驗證通過；隔離場景實際 Delete／拖動及色圓目視通過。ARM64 與混合 DPI 跨螢幕待驗。[本批紀錄](SCREEN_TEXT_EDITING_2026-11-21.zh-TW.md) · [驗證摘要](SCREEN_TEXT_VERIFICATION_2026-11-21.json)。

## 2026-11-20 — Windows 架構與開發驗證改善

參考 Lauren Tan 原始演講檢討依賴、熱路徑、手勢、保存、影像、體積與 CI。共用影像讀取及 EXIF 預覽、集中診斷模式、加入 Roslyn 政策與 Verify-Development。主視窗離開／關閉明確等候 native popup 關閉。Core 6,903／Optimization 68、本機 x64 原生測試通過。日常 push 跑核對，PR／手動另製作兩架構產物。[完整檢討](ARCHITECTURE_REVIEW_2026-11-20.zh-TW.md) · [開發流程](DEVELOPMENT_WORKFLOW.zh-TW.md)。

## 2026-11-18 — Windows 1.1.6 長圖匯入與解析度適應

原圖匯入先讀取像素尺寸與編碼資料，預覽受裝置貼圖尺寸限制。冒煙驗證重現舊方法無法載入 3840 × 18382 PNG，並驗證檔案／點陣圖匯入、右鍵解析度適應、裁切、復原及重開渲染。[本批紀錄](IMAGE_RESOLUTION_2026-11-18.zh-TW.md)。

## 2026-11-16 — Microsoft Store 1.1.5.0 正式套件

已依使用者要求封裝 1.1.5／1.1.5.0。自包含 x64／ARM64 及合併套件完成，核心 6,903 項、最佳化 68 項通過。合併包 198,338,228 bytes，來源 79e3332，待使用者上傳。[封裝紀錄](STORE_RELEASE_1.1.5_2026-11-16.zh-TW.md) · [十語更新說明](STORE_LISTING_UPDATE_1.1.5_2026-11-16.zh-TW.md)。

## 2026-11-16 — 文字格式重開、清除確認與油漆筆刷圖示

原生編輯器載入後才還原文字片段，避免 WinUI 預設格式覆蓋。「清除本頁」改用中央確認視窗，油漆筆刷在彩色圖示模式同步使用目前筆色。[本批紀錄](TEXT_REOPEN_CLEAR_PAINT_2026-11-16.zh-TW.md)。

## 2026-11-16 — 文字編輯分頁、箭頭粗度與清除選單

文字及便條紙在原位編輯，暫用工具列的編輯文字分頁，隱藏重疊畫面及物件操作。實心箭頭粗度同步調整頭部，獨立尺寸收進進階。清除本頁統一提供全部清除、僅清除筆跡與取消。[本批紀錄](EDITING_TOOLBAR_2026-11-16.zh-TW.md)。

## 2026-11-16 — 文字、筆刷吸直與箭頭

兩種畫布共用原生即時文字格式列，反白套用格式，點畫布提交，字型取自 Windows。螢光筆與油漆筆刷共用停筆吸直；新箭頭以無接縫實心輪廓呈現，舊箭頭保持可編輯。[本批紀錄](TEXT_INK_ARROW_2026-11-16.zh-TW.md)。

## 2026-11-14 — 清除筆跡

一般與螢幕畫布可從「更多」清除目前頁面的未鎖定手寫筆跡。保留圖面、其他頁與共用物件，一次復原可恢復整批。新版鋼筆吸直線可辨識來源；未標記的舊直線保留。[本批紀錄](CLEAR_INK_2026-11-14.zh-TW.md)。

## 2026-11-14 — Windows 1.1.5 開發系列

接續作品垃圾桶變更，以 1.1.5 進行後續開發及試用。組件及 Store manifest 使用 1.1.5.0，正式封裝與上架依使用者後續指示。現有 1.1.4.0 商店合併包已比對原 SHA-256。[本批紀錄](DEVELOPMENT_VERSION_1.1.5_2026-11-14.zh-TW.md)。

## 2026-11-14 — 作品垃圾桶保留政策

新項目移入時起算 30 天。舊項目以持久化遷移日提供完整寬限期。手動刪除有明確確認；無法辨識、讀取或安全刪除的項目留待重試或救援。[本批紀錄](LIBRARY_TRASH_2026-11-14.zh-TW.md)。

## 2026-11-14 — 正式 Store 1.1.4.0

採用既有 1.1.4 開發候選與已使用的自包含雙架構封裝流程。使用者接續送審。[紀錄](STORE_RELEASE_1.1.4_2026-11-14.zh-TW.md)。

## 2026-11-13 — 頁面影像與局部畫面更新

保留所有頁面原圖，只限制一般畫布即時 GPU 快取到目前頁面及共用圖。螢幕畫布優先縮減讀回矩形並保持原始 DPI 與座標。[本批紀錄](PDF_SCREEN_PERFORMANCE_2026-11-13.zh-TW.md)。

## 2026-11-13 — 移除區域螢幕畫布

區域作畫沒有改變 OBS 的視窗擷取邊界，依使用者指示移除。既有區域檔可由首頁匯入 .heiban。[本批紀錄](REMOVE_SCREEN_REGION_REVIEW_2026-11-13.zh-TW.md)。

## 2026-11-13 — 獨立 OBS 擷取視窗

以固定標題及白底輸出註記，桌面像素不進輸出。OBS 視窗擷取以標題嚴格匹配。[本批紀錄](OBS_SCREEN_CANVAS_2026-11-13.zh-TW.md)。

## 2026-11-13 — 區域會話的資料與定位

以實體像素選框限制會話。每組區域座標及尺寸用個別恢復檔，全螢幕續用原路徑。工具列用區域內四邊停靠與分組，區域外維持桌面正常操作。[本批紀錄](SCREEN_CANVAS_REGION_2026-11-13.zh-TW.md)。

## 2026-11-13 — 1.1.4 開發版的反射與固定輪盤

Windows 作品以可選 flipX／flipY 表示以中心為基準、旋轉前套用的局部反射。UI 水平及垂直指畫布方向，逐一反射所選物件。Undo 與文件快照涵蓋旗標，原圖及裁切參數保留。固定輪盤格位以設定或預設配置管理。暫訂 1.1.4 用於 Windows 程式與免安裝試用。正式 Store manifest 仍記 1.1.3.0。[開發紀錄](INTERACTION_1.1.4_2026-11-13.zh-TW.md)。

## 2026-11-08 — 彩色預設與正式 1.1.3

使用者指定預設彩色圖示與正式 1.1.3 發行套件。新偏好、缺失／未知圖示風格和還原預設使用 duotone，明確保存的 classic 選擇繼續沿用。正式封裝沿既有 SelfContained 路徑，產品 1.1.3／Store 1.1.3.0。[完整紀錄](STORE_RELEASE_1.1.3_2026-11-08.zh-TW.md)。

## 2026-11-06 — 共用尺與三段工具列比例

舊尺設定保留原本的寬度比例作首次 DIP 長度推算。之後兩畫布共用實際長度並保存於教學偏好。小、中、大以 85%／100%／120% 表示，既有偏好預設為中，文字最小 10 DIP。[本批紀錄](RULER_TOOLBAR_SIZE_2026-11-06.zh-TW.md)。

## 2026-11-06 — Microsoft Store 更新通道

使用者採用商店提供更新。Windows 主程式及新封裝移出自建背景更新與獨立 updater，舊來源與舊交付歷史保留。共用框架 Store 候選只作體積和靜態相依比較。安裝、升級、ARM64 實機與正式版號另行驗收。[本批紀錄](STORE_COMPACT_TOOLBAR_2026-11-06.zh-TW.md)。

## 2026-11-05 — Shift限制與磁鐵優先、發行範圍

依使用者要求新增八向線／箭頭與正形；Shift製圖優先於磁鐵，避免第二點吸附破壞正形。保留既有逐頂點三角／四邊、不把曲線當正形、不變文件v1契約。螢幕尺即使隱藏仍從更多恢復；筆刷與雷射共用圓色票、只拖曳排序＋右鍵移除。本批保持1.1.2試用，不覆寫已提交Store三包。後續瘦身／DPI共用尺／輸入量測依[審視](WINDOWS_REVIEW_2026-11-05.zh-TW.md)另批實施。

## 2026-11-05 — 圖形保留精準十字，畫筆保留筆尖

使用者明確要求圖形改回原本。原版／A的十種幾何工具皆採舊黑白十字＋旁掛工具圖案，不把矩形頂點、箭頭尖或圖形中心當cursor落點。畫筆、螢光筆、油漆筆刷、橡皮擦及雷射維持前批指定定位。兩host同步、1.1.2不進版、不改Store包。詳[修正](SHAPE_CURSOR_RESTORE_2026-11-05.zh-TW.md)。

## 2026-11-05 — 快選前六色與藤條取樣選擇

維持1.1.2，不作新Store包。六色上3下3放筆刷右方、始終讀已存palette前六，不另建預設／重填刪除色，兩畫布共用。管理拖曳／前後箭頭／右鍵可排序，保持現有schema與未知欄位。管理色票本體只排序，完成後點色才套用，避免拖放誤改筆色。聲音按來源第1／3／4擊，省略第二，不把3聲串成一次點擊長檔；第3擊完整自然碎裂尾音，不疊舊合成音。裂紋縮.62加18粒小屑，仍短暫且無文件物件／Undo。完整來源MP3不進產品／repo，只有三excerpt、SHA與重建腳本。詳[理由與驗收](CANE_IMPACT_QUICK_PALETTE_2026-11-05.zh-TW.md)。

## 2026-11-05 — 工具接觸點即游標落點／裂紋不改作品

原版與A同概念不同anchor；以原生hotspot解決偏差，不平移輸入／永久物件。雷射小點為定位cursor，實際光點尾跡仍只左鍵按住顯示。藤條保留右下握柄跟手，裂紋在45度敲擊尖端；1.2秒內首擊36DIP三次，逾時／換工具模式／離開重置，局部效果1.2秒淡出、沿用靜音，沒有新設定與文件格式。拉直兩host共用0.8秒常數，100ms檢查及12DIP移動門檻保留。維持1.1.2開發，不覆寫已存在正式Store包。詳[本批](CURSOR_TIP_CANE_CRACK_2026-11-05.zh-TW.md)。

## 2026-11-04 — 彩色筆身表示實際筆色／形狀紫色識別

依使用者回饋，A細描邊、鋼筆／螢光筆本體用目前RGB而非固定工具色；形狀類直線／箭頭仍為紫色，不混用筆色。底下只有當前工具顯示色線，螢光筆圖稿額外色痕移除。原select只改圖示加入範圍框，不改游標或選取幾何。UI可變色用現有SolidColorBrush、不做每色點陣圖；輪盤有界cache原位取代。保持1.1.2、不新增作品格式或設定欄位。詳[本批紀錄](ICON_COLOR_REFINEMENT_2026-11-04.zh-TW.md)。

## 2026-11-04 — 共用圖示風格與互補模式圖示

toolbar.json加IconStyle，classic預設、duotone為使用者選A；缺值／未知值回classic，未知其他欄位保留，不變.heiban作品schema。ToolIcons保留原游標Paths，新的A用SVG資源；兩host保存後同步，預覽不改全域，取消不生效。Radial共用同資源、切風格清GPU SVG、設定時預載XML移除固定尺寸以讓viewport／hover縮放正確；畫圖不讀檔。ModeWindow常數共用，同一窗框只換ModePointer／ModePen，操作輪盤顯示作畫目標。使用者指定本系列1.1.2，未要求新Store。詳[證據與邊界](ICON_STYLE_A_AND_MODES_2026-11-04.zh-TW.md)。

## 2026-11-04 — 穿透操作模式的右鍵事件所有權

WH_MOUSE_LL只在active screen operate及偏好啟用時安裝；獨立message-loop thread以Core狀態機暫存down／擁有up，短按標記補送、長按送既有輪盤。早期右拖交還原生，組合鍵、同程序、較高／未知integrity直接放行，失敗保留錯誤並停本次hook。UI只保留最新move、離散起訖有序，epoch清除跨會話舊事件；停止需drain已吞release。無.heiban格式變動，toolbar.json加預設true的OperateRadialEnabled。生成圖示提案只在私人repo，不接App Assets。詳[驗證界線與設計](OPERATE_RADIAL_AND_ICON_PROPOSALS_2026-11-04.zh-TW.md)。

## 2026-11-02 — 物件平移預覽與Z段繪圖快取

平移與控制點編輯分開：ObjectDragPreview保存同document／epoch／generation／page的物件參考，Move只offset；放開一次Begin／Move／Commit，取消丟預覽即可。繪圖順序以static/moving連續段保存，不把選取一律提到最上。ObjectDragRenderer靜態段最多兩bitmap／總64MiB，其餘command list；GPU維度超限也用命令，版面／DPI／device變更重建與釋放。dynamic段保留原renderer與圖元快取，已排序run不每frame重排。一般拖動直接PresentInteraction，螢幕仍局部patch/readback並支援patch origin；取消標記committed需還原。無作品格式變更，resize/rotate不套用平移路徑。詳[OBJECT_DRAG_AND_CANE_SETTINGS_2026-11-02.zh-TW.md](OBJECT_DRAG_AND_CANE_SETTINGS_2026-11-02.zh-TW.md)。

## 2026-11-02 — 點選與精確幾何分離／教學音效偏好

HitSelection只供選取相關UI，用旋轉local外框與螢幕等效padding，線／箭頭附精確備援；不能把寬鬆區域套到擦除／磁鐵／框選。反向實際升序繪製cache確保同Z視覺最上；Ctrl加減不啟動拖動交易，既選群組普通點up才折回單選，拖過3DIP維持原群組移動。CaneMuted加入既有toolbar.json，不變.heiban作品schema；未知偏好欄位保留。兩host經owner保存同步，CaneSound最終guard保護MediaPlayer與PlaySound fallback。截圖toast僅成功Flush後、非modal／不吃輸入，timer關窗停止。詳[SELECTION_FEEDBACK_CANE_MUTE_2026-11-02.zh-TW.md](SELECTION_FEEDBACK_CANE_MUTE_2026-11-02.zh-TW.md)。

## 2026-11-02 — 文件截圖與互動預覽邊界

畫布範圍截圖是文件渲染命令，不讀螢幕：有邊界用完整當頁，無邊界用獨立短暫crop狀態。PointerMoved只記端點與預覽，放開才clone可見當頁一次並建立bitmap；與PNG匯出共用離屏renderer。標準DataPackage Bitmap＋Flush支援離開來源stream後貼上；40M像素與GPU維度自動限縮解析度、不裁掉文件範圍。epoch與頁碼在async前後驗證，不跨作品複製。螢幕畫布沒有此文件範圍命令。marquee只改選取，不破壞committed scene／文件generation；完成仍按物件幾何比對。診斷hook只可在HeiBanValidationBuild編入，正式Store同時指定仍拒絕。無.heiban格式變更，未知欄位與既有作品不遷移。詳[CANVAS_CAPTURE_AND_SELECTION_PERFORMANCE_2026-11-02.zh-TW.md](CANVAS_CAPTURE_AND_SELECTION_PERFORMANCE_2026-11-02.zh-TW.md)。

## 2026-11-02 — 框選回歸需覆蓋實際事件路由

直接依序測Begin／Update／Complete不能抓出PointerMoved誤接Complete。加入僅HeiBanValidationBuild可編入的routed event觀察器，於實際生產事件處理後記錄手勢與preview生命週期，透過獨立合成畫布做真實拖曳。正常交付不編入觀察器，仍禁止Store診斷組態；保留Core幾何測試作不同層級證據。

## 2026-11-01 — 1.1.0 子集合偏好、命令交易與選單向量

螢幕工具列編輯僅合併可編輯子集合，不能以過濾後清單取代跨平台工具偏好。插入命令等待已結束手勢提交且驗證DocumentEpoch，不移除Generation護欄；仍按住的手勢不被延遲命令取消。隱藏WinUI樹重掛保留明確Children擁有者（弱鍵），不依賴未載入時的Parent。MenuFlyout的IconElement改用SVG ImageIcon保存原創開放描邊，避免PathIcon填色；工具列既有向量與操作入口沿用。驗證hook僅在明確HeiBanValidationBuild編入，與HeiBanStoreBuild同時指定會拒絕建置。Store維持SelfContained；FD與更大幅拆分另驗，不為宣稱減肥破壞安裝相容。


## 2026-11-01 — 工具列回歸經典邊界停靠／螢幕自訂工具列即時套用／浮動視窗純美化按鈕

1. **撤除圖釘與方向按鈕，回歸經典邊界停靠**：
   依使用者指示徹底移除釘子與方向旋轉按鈕，避免在緊湊工具列上增加認知負擔與複雜狀態。停靠行為完全回歸上下左右自動邊緣吸附，垂直停靠時分頁外側排列保持有效。

2. **自訂工具列「套用」即時更新**：
   `ScreenCustomizeToolbarWindow` 底部增設「套用」按鈕，執行順序與「儲存」相同（持久化偏好並觸發主工具列刷新），但保留視窗不關閉。滿足使用者在自訂工具列時希望立即預覽排布結果並接續調整的需求。

3. **螢幕浮動視窗徹底去除系統原生標題列與雙重按鈕衝突**：
   在所有螢幕畫布的獨立頂層視窗（`ScreenFloatingToolWindow`、`ScreenCustomizeToolbarWindow`）上，均對 `OverlappedPresenter` 呼叫 `SetBorderAndTitleBar(false, false)`，徹底封鎖 WinUI 3 原生標題欄及系統右上角控制按鈕的繪製，解決原生與 XAML 美化按鈕疊加衝突的問題。視窗拖動統一由自訂標題欄攔截指標並發送 `WM_NCLBUTTONDOWN`（0x00A1, 2）委派給系統非客戶區拖動處理，維持標準平滑拖動體驗。收折按鈕以 `AppWindow.Resize` 動態收合至標題高度（38px），避免空窗遮擋。

## 2026-11-01 — 螢幕輔助教學工具獨立頂層視窗與工具列自由懸浮排布

螢幕畫布的輔助教學工具（計算機、計時器、自訂工具列）全面採用獨立頂層視窗（`ScreenFloatingToolWindow`、`ScreenCustomizeToolbarWindow`，設定 `OverlappedPresenter.IsAlwaysOnTop = true`），不再依賴附著於工具列按鈕的 `Flyout` 或被束縛於 60px 工具條的 `ContentDialog`。這使得使用者在進行螢幕標註與操作其他視窗時，計算機與計時器保持常駐，可隨時在多螢幕自由移動拖曳，並在不關閉工具的前提下將運算結果或時間戳記一鍵插入螢幕畫布；自訂工具列亦獲得寬敞的 520×640 空間，避免被緊湊工具列邊界壓縮。

工具列新增圖釘（向左傾斜表示解鎖自由拖曳，向下表示固定）與橫豎方向旋轉按鈕；在自由模式下放開工具列直接記憶螢幕自訂座標（`_isFreeFloating`），不再強制邊界吸附；原四向停靠（上下左右）保留於選單。螢幕尺採用物理尺度（預設 640 pt，不再膨脹至全螢幕 90%），尺身中間標誌改為四向移動箭頭（`IDC_SIZEALL`），兩端邊緣支援左右雙向拉伸伸縮（`IDC_SIZEWE`，單邊拖拉時對側固定，貼合伸縮尺文具隱喻），兩端把手負責精確旋轉。工具列垂直停靠時，分頁按鈕並排於外側（靠畫布側），不再直向堆疊擠佔垂直按鈕空間。

## 2026-10-31 — 輪盤工具箱及區域擦除

採八格、兩套記憶，螢幕固定操作格；工具交換是持有工具與槽位的交換，設定／Undo命令不交換。短右鍵保留舊選單，螢幕延遲至系統雙擊時限，原生雙擊只在前手勢不是輪盤時切操作。非模態自訂避免ContentDialog阻擋上方圖示drag，另提供鍵盤選單。

擦除採保守changed-object damage＋可重用GPU暫存面，避免opacity layer透明覆寫語意與每批全屏readback；不丟樣本、不把多筆永久合併來隱藏成本。未知／無界幾何全屏回退。正式版本與Store依賴模式不變；手感驗收由獨立試用接續。


## 2026-10-31 — 擦除worker候選／只讀起始預覽／增量形狀與owned保存

擦除索引只在worker第一次Apply建立，>=512物件啟用，256格／64membership上限，無界／大物件保守global，片段增刪同步更新；密集候選回退倒序slot，避免逐個IndexOf退化。精確擦除沿用原幾何，circle／footprint共享保守bounds。UI起始preview只讀主文件，worker保留一份獨占clone，改變由publisher隔離發布；epoch／cancel仍把關。AppendShape與AppendInk共用added-object memento，保留不同selection與型別入口；一般混合交易仍完整snapshot。SaveOwnedSnapshotAsync僅接收已隔離且保存期間不再讀寫的snapshot，保留普通SaveAsync、revision衝突、原子寫入與失敗行為。

兩host共用ToolbarUi.Brush基本控制與範圍，DPI／編輯交易仍host負責。框架相依只可用DevelopmentLabel，正式預設SelfContained不變；SDK ML native抑制同步到publish資產清單，並核對manifest framework provider，不能手工刪未知DLL。[實作／限制](PONYTAIL_IMPLEMENTATION_2026-10-31.zh-TW.md)。

## 2026-10-29 — 明確核准1.0.18與雙架構來源一致性

本批依使用者明確版號回覆正式進1.0.18／1.0.18.0，產品身份與資料格式不變，沒有自動開下一版。csproj／manifest／StoreIdentity／十語指南同步；相同來源commit下製作x64＋ARM64未簽章Store bundle，二進位PE內嵌ProductVersion亦必須對應同一來源。只看檔名、manifest或事後sourceSnapshot不足以排除編譯前commit順序錯誤，故加讀四份EXE／DLL版本資源；錯誤候選留本機證據，重包不改程式來源、不覆寫歷史版本。來源及提交資料推GitHub；包交使用者上傳，不以封裝成功宣稱認證／發布。 [證據](STORE_RELEASE_1.0.18_2026-10-29.zh-TW.md)。

## 2026-10-29 — 固定工具、可見輪廓布局與選取圖層交易

ToolbarPreferences.FixedTools是結構規則，三項永遠可見／勾選，排列、正規化、重設與自訂同源；CaneVisible只控制右下快捷。Arrange三按鈕同層，不再為某個頁面重掛藤條。BoardEraserGeometry的6項affine包含45°旋轉、host fit與中心偏移，Core輪廓／Win2D Matrix3x2／XAML Matrix.OffsetX,Y共享；Cane alpha hull只讀校正供可見底緣／尺度，旋轉後透明padding保留點擊區。雷射採同一ProfilePalette與PaletteEditor，選色只改laser，沒有每點指標訂閱。LayerReorder.MoveSelection只移動當頁可編輯選取、保留選取和未選取內部順序；全域當頁slots替換後一次正規化ZIndex與Undo，無實際變更不新增Undo，不跨舊文件／頁面回呼。原拖曳排序API保留。無新作品欄位或PNG／WAV。 [日誌](TEACHING_TOOLS_2026-10-29.zh-TW.md)。

## 2026-10-29 — 姿態基準與音效來源契約

CanePose按水平線定義休止45°／揚起75°，素材方向以tip／grip及實際bitmap比例補償，快捷ImageOpened與共用renderer一致；缺圖向量亦45°，握點／PNG原比例保留。時間曲線沿用35ms揚起、75ms接觸、260ms回彈，最大回彈8°。聲音資產固定0.26秒單次摘錄、48kHz PCM16；75.729ms峰對應動畫接觸，不改音高／速度。Source JSON與notice是實際素材來源，舊合成器只輸出.build歷史檔，避免覆蓋主素材。整段參考MP3不進repo，無文件schema／Undo變更。音訊分析與App驗收分開記錄。 [日誌](CANE_SAMPLE_2026-10-29.zh-TW.md)。

## 2026-10-29 — 持續握持工具與單次提示分離

CaneFeedback.Point表示休止握點，StartedAt只控制一次揮動；移動、按住與揮動完成不提交永久物件。主畫布即時呈現位置、僅動畫期間timer；screen有最後動畫影格旗標、舊新damage與native leave清除，不能因手持圖常駐導致永久全屏重畫。Sprite保留原比例，以右下握柄(.92,.90)旋轉；兩host共用原創圖，缺圖回退向量。CaneVisible為optional工具偏好，缺值true，與工具Common／VisibleTools分開；右鍵／更多保存同一profile，clone保留未知欄。常用槽置中，cane不對應管理頁。MediaPlayer預載SoundEffects、不開網路，MediaFailed記有限診斷並退回生命週期固定的memory PlaySound，停止與釋放防止晚到播放。這不是實機音效通過證據。 [日誌](CANE_REFINEMENT_2026-10-29.zh-TW.md)。

## 2026-10-29 — 藤條為單次暫態提示

CaneFeedback只保存單一位置／起始時間，點擊替換、不累積點或Undo；兩畫布在命中測試前攔截輸入，使用同一Win2D向量動畫。主畫布動畫timer僅有效期啟用；螢幕畫布合併前後保守damage並在最後清除，不使永久scene失效。音效為可重建原創PCM WAV，WinMM非同步播放；缺檔靜默回退、快速再點取代前音，不調整系統音量。快捷只選用，不發聲；一般畫布板擦旁獨立click target，與板擦拖動區域分開。管理按鈕可移至常用雷射旁，切頁先detach，舊偏好一次發現新工具且保留使用者後續隱藏／Common選擇。無新文件欄位或依賴套件。 [日誌](CANE_TOOL_2026-10-29.zh-TW.md)。

## 2026-10-29 — 游標資源與雷射輸入邊界

ToolCursor共用ToolIcons原向量，按工具／DPI實體size快取owned HCURSOR；software surface首次生成後釋放，不綁定文件GPU或指標每點重建。失敗快取cross fallback，ShapeCursor保留操控柄優先權；主host沿用ProtectedCursor拷貝，native overlay沿用WM_SETCURSOR，退出釋放owned資源。LaserPointerEngine新增暫態Press／MovePressed／Release，捕捉與實體左鍵由host把關；按住保留靜止光點，放開連尾跡即清除，不走文件／Undo。保留原Add／EndTrail供既有合成使用，UI入口不再以hover呼叫Add。雷射路由先於右鍵／double選取，兩host圖層入口亦拒收laser選取。 [日誌](TOOL_CURSOR_LASER_2026-10-29.zh-TW.md)。


## 2026-10-24 — 核准Store 1.0.17.0（封裝中）

本次使用者明確回覆「採用1.0.17／1.0.17.0」，可以提高Windows正式版號與製作商店套件。身份、免費策略與受限功能模型不變；核准只適用此批，不推論後續版本或自行送審授權。 [本批日誌](STORE_RELEASE_1.0.17_2026-10-24.zh-TW.md)。

## 2026-10-24 — 單一捲動擁有者與活動色線

筆刷／色盤Flyout的限高與捲動由原生FlyoutPresenter負責，Content不再嵌套另一ScrollViewer；其他視窗不作全域替換。ColorIcon以當前工具key與共用ShapeTools判斷活動筆色線，Opacity隱藏保留量測空間；非活動色線不重建chip。只更新Chrome狀態，不進入指標／Draw熱路徑，不改文件schema與獨立工具記色規則。 [日誌](BRUSH_FOCUS_2026-10-24.zh-TW.md)。


## 2026-10-24 — 共用profile色盤與工具筆色顯示

移除材質名稱選單而保留BrushKind資料，避免有名稱但無效果的誤導；不重寫材質引擎，不改文件schema。色盤用獨立palette.json、不擴充會覆寫未知欄位的teaching.json；壞檔／未來版本保留原byte並停用增刪，空列表不自動重填。依本次要求將laser與select強制常駐，只補laser常用項；修正ToolbarPreferences手工複製DefaultCommonRevision遺漏。主／螢幕的實際筆色仍各走原樣式邏輯，不暗改獨立記色規則。 [日誌](BRUSH_PALETTE_IMPLEMENTATION_2026-10-24.zh-TW.md)。

## 2026-10-24 — 畫布初始化與可選工具資源隔離

可選資源不得阻擋文件畫布；免安裝與Store共用BaseDirectory唯讀stream，不靠ms-appx解析工具PNG。失敗先保留畫面與可見恢復入口，避免輸入繼續新增不可見物件。維持既有即時呈現／240Hz上限、文件schema與一手勢一Undo；不因修復回退到每筆延遲顯示。舊包重現、新包正常流程與XAML＋缺圖故障注入分別記錄，沒有實測的裝置重建／OOM／ARM64不標已驗收。 [本批日誌](CANVAS_RECOVERY_2026-10-24.zh-TW.md)。

## 2026-10-24 — 擦除隔離預覽與Mac雷射參考

沿用現有CPU幾何擦除，不永久合併筆畫／扁平化原稿、不改文件schema。移除額外排程等待與存活物件重複snapshot，以readonly UI複本保留幾何快取；完整scene重建、首次隔離快照及screen回讀尚未消除。參考最新GitHub Mac雷射來源26ea834cfe65d1a479b7cb549980461645ef6bf0，Windows兩畫布共用輪廓／柔光算法，不複製另一套工具引擎，Mac來源不修改。使用者對前批畫筆的正面感受與本批擦除待驗收分開；未量測50ms，不作性能保證。 [日誌](ERASER_LASER_PAN_2026-10-24.zh-TW.md)。

## 2026-10-24 — 先移除XAML呈現等待，保留比較路徑

使用者負面手感回報推進新呈現host，保留HEIBAN_RENDER_PATH=xaml與Compare-XamlRendering.cmd，人工比較固定solid batch16。小批次不改文件或曲線，最新尾段永遠畫出。先不預測輸入或更改平滑契約；schema3時間只涵蓋App事件到Draw／Present，OS佇列與螢幕光子不可由此推論。swap chain會增加顯存，仍需4K及DPI／透明筆實機驗收，不作已達50ms承諾。 [日誌](IMMEDIATE_INK_2026-10-24.zh-TW.md)。


## 2026-10-23 — 畫筆即時預覽與收筆分離（x64編譯成功，待實機）

本批不將作品扁平化或把多筆永久合併；保留逐筆Undo、選取、局部擦除與v1文件。同步提交輕量物件後延遲JSON，不建立可能與保存／Undo競爭的背景提交佇列。減輕已確認hot path；獨立input/render thread待新的端到端證據再規劃。沒有正式進版、Store重打包或發布授權推論。 [本批日誌](INK_PIPELINE_2026-10-23.zh-TW.md)。

## 2026-10-22 — Store 1.0.16.0更新包完成（待使用者上傳）

使用者明確核准本次Windows 1.0.16／1.0.16.0進版。僅提高產品／套件版本，保持Store產品身分、免費政策與runFullTrust模型；正式封裝核同不等於Store已認證或發布。舊商店包保留，提交由使用者接續。版號核准僅適用此批，後續仍依進版政策。 [本批日誌](STORE_RELEASE_1.0.16_2026-10-22.zh-TW.md)。

## 2026-10-22 — 常用清除、圖示與圓形橡皮擦（x64試用完成，待實機）

兩種圓形橡皮擦共用CircularEraserGesture處理批次／preview／完成，UIhost僅負責座標、timer與一筆Undo；沿用板擦worker，避免重新建立一套幾何擦除引擎。主資料只在釋放且flush後變更，generation／epoch不符拒收；取消丟棄preview。維持現有圓形範圍與partial/whole模式，未知物件／sample欄位保存，無文件schema遷移。常用追加一次即可，之後使用者移除仍尊重。 [本批日誌](ERASER_TOOLBAR_ALIGNMENT_2026-10-22.zh-TW.md)。

## 2026-10-22 — 工作列圖示粉色底板（x64試用完成，待實機）

保留原Logo與透明圓角，修正Shell資源宣告／變體；不把Shell底板誤當原圖去背而重畫品牌。Store以同一Square44x44Logo base name的targetsize/default/unplated/lightunplated資源提供，沿用既有PNG glob及manifest transparent。桌面ICO同原PNG衍生，保留32bit alpha與AND mask。沒有文件格式或使用者偏好遷移。 [本批日誌](TASKBAR_ICON_2026-10-22.zh-TW.md)。

## 2026-10-22 — 自由筆跨越舊筆跡凸凹（x64試用完成，待實機）

磁鐵是幾何建構輔助，不修改自由畫筆／螢光筆／油漆筆的逐點軌跡。兩畫布使用MagnetSnapIndex.SupportsConstructionTool同一政策；圓規中心移動明確允許吸附。既有筆跡仍可作幾何工具參考；尺規投影與停筆直線辨識獨立。無文件schema遷移，舊作品與使用者磁鐵偏好不修改；不把這次邏輯修正宣稱為所有卡頓已解決。 [本批日誌](FREEHAND_MAGNET_2026-10-22.zh-TW.md)。

## 2026-10-22 — 真實採樣、轉角與板擦卡頓（開發候選）

同筆刷／色／粗細可作顯示處理分批，現有主scene已共同快取完成筆畫。本批不永久合併原稿或新增群組schema，保留逐筆Undo／選取／局部擦除。優先消除全掃重算與UI同步擦除，轉角與GC因果依數值再判斷。原始數值採樣存私人repo，公開只有不含作品資料的基準與SHA；未知JSON欄位／既有作品不更動。 [本批日誌](ERASER_AND_INPUT_QUEUE_2026-10-22.zh-TW.md)。

## 2026-10-22 — 畫筆與工具切換停頓追查（待實機採樣）

不把UWP InkCanvas／InkPresenter直接當WinUI3替換件。本批先消除已確認的hot-path重複工作與提供手動本機採樣；若數據仍指CanvasControl排程或screen readback，再規劃CanvasSwapChainPanel／HWND合成，不在未量測時整套更換渲染引擎。文件JSON格式不改；新筆SetCompletedInkPoints持有深拷貝點列與相同serialized points，snapshot未知欄位保留。 [本批日誌](INK_LATENCY_2026-10-22.zh-TW.md)。

## 2026-10-22 — 常用工具與完整無邊界指南（x64試用完成，待實機）

操作指南v2另用heiban-windows-quickstart-v2與quickstart-v2.json，保護前批v1可能已編輯的作品；刪除後marker保留而不重建。沿用文件既有infinite／page／pins欄位，無schema遷移，未知欄位仍由原codec保留。截圖非必要，本批採完整文字與原生可操作範例，未新增App截圖。 [本批日誌](TOOLBAR_GUIDE_2026-10-22.zh-TW.md)。

## 2026-10-22 — 四項繪圖操作改善（開發中，未進版）

工具列預設全開，完全未變更的舊精簡預設升級展開，自訂顯隱／順序保留；恢復預設亦全開。首次使用加入十語三頁可編輯「操作說明 · 工具練習」作品，以固定ID與marker避免重建或覆寫。畫筆／螢光筆／油漆筆刷完成不自動選取，V可選、雙擊開詳細。新增單物件ink Undo紀錄，減少逐筆全文件快照與UI刷新；主畫布可將新筆跡接入相同viewport的scene，其他操作完整重畫。板擦沿原斜長軸縮短20%、厚度／左高右低保持，hit path／擦面共用矩陣。十語指南同步，沿用1.0.15來源metadata的開發候選，不代表新正式進版或Store更新。中途x64 build 0warning0error／56.18秒；App、實作測試、性能與硬體驗收未執行。[本批日誌](DRAWING_FLOW_2026-10-22.zh-TW.md)。

## 2026-10-15 — 使用者核准本系列商店更新（1.0.15.0封裝中）

使用者試用後明確指示再次更新Microsoft Store，採下一未使用版號1.0.15／1.0.15.0；同時更新App、manifest與StoreIdentity，保留歷史候選與上架包。包含本系列繪圖／磁鐵／PDF與PowerPoint圖片頁交換、工具列及原創鏡像板擦、十語UI／手冊與自動存檔設定。Package-Store增加FormalVersionApproved記錄旗標，預設仍未核准；本次不另增功能、不改作品格式。實作測試未執行；使用者同意更新不等於Microsoft認證通過，實際提交狀態另記。[本批日誌](STORE_RELEASE_2026-10-15.zh-TW.md)。

## 2026-10-15 — 更多板擦入口與左高右低鏡像（封裝中）

工具列更多新增「顯示板擦」勾選項，保存偏好、失敗還原；右鍵隱藏共用保存入口。保留原創PNG，僅Image中心ScaleX=-1呈現左高右低；共用12點輪廓x→1-x，抓取／提示／擦除同步。十語手冊重新產生25章62段，版本仍1.0.14候選。未執行App／實作測試，待使用者實測。[本批日誌](BOARD_ERASER_ENTRY_MIRROR_2026-10-15.zh-TW.md)。

## 2026-10-15 — 板擦視角以磁吸平貼板面為準

使用者最新覆寫：必須垂直看向板面、只有平面內斜放，不能商品透視。重新純文字生成紙白／霧綠原創圖，未以參考照片作生成輸入或收進專案。覆寫前批felt底面偏移，抓取／輪廓／擦除共用12點alpha凸面；不重複旋轉圖片。保留前批歷史，版本仍1.0.14候選，不提交Store／Release。

## 2026-10-15 — 板擦採原創紙白／霧綠斜放設計

使用者明確覆寫：不要直接用他人圖片，要生成符合黑板風格。最終imagegen使用全新文字生成，不附照片；照片只保留在使用者訊息，未收進公開或私人庫。專案只保留一張最終PNG，舊圖存Git歷史。擦面依最終圖的約20度長邊與圓角felt投影校準，18點凸輪廓共用於提示／擦除；不是只改圖片而沿用水平矩形。中途29度商用外觀相似圖不作最終成品。維持1.0.14候選，試用獨立label，不提交Store或Release。

## 2026-10-15 — 八項實測修整的操作決定

圖文分頁上下單行、左右單列；寬螢幕延伸，窄螢幕改工具組切換，不追加繪圖工具排數。使用者常用工具獨立CommonTools保存，加入常用同時顯示該工具，分類分頁仍可找到原類工具。板擦預設一般畫布右下角，拖曳擦除／放開回位，右鍵模式及隱藏、首頁設定重開；像素選項沿用局部筆跡語意，不宣稱可修改匯入頁面元素或圖片像素。板擦手勢只提交一筆Undo，取消不觸動原文件。

中心式圖形的首點定義為中心，矩形首點定義為角；磁鐵從首點及hover一致提供幾何參考。應用程式內介面固定品牌淺色，OS選檔不客製。生成PNG為本地資源，完整提示及來源保本批日誌。候選版與正式發行仍分開，本批不提高版本、不提交Store／Release。

## 2026-10-15 — 本批九項繪圖與交換需求

PDF／PPT頁面作為靜態圖片筆記匯入；PPT／PPTX採本機桌面PowerPoint轉換，不綑綁大型Office轉換器，也不以部分OOXML文字解析宣稱版面相容。原始元素不可編輯，動畫／字型／密碼限制在UI與十語手冊明示。筆記PDF可匯出全部頁面，原生作品JSON不改格式。

磁鐵預設關閉、工具列按鈕可切換，吸附現有筆跡樣本／線端點／形狀頂點，距離約10個畫面DIP，已有形狀及鎖定形狀均可作目標，隱藏物件不吸附。不是格線自動對齊或移動原筆跡。工具列保留icons預設，也提供圖文分頁；選取常駐。建立後只保留控制點，詳細屬性以雙擊開啟，繪圖工具連續保留。十語手冊使用本機示範作品的實際Windows視窗圖，圖片用正體中文示範並有各語說明。

仍沿用1.0.14開發候選，獨立label免安裝包；完整實機驗收與正式進版由使用者決定。本批不提交Store或GitHub Release。

## 2026-11-01 — 螢幕畫布工具列架構全面對齊一般畫布

依使用者指示，確立螢幕畫布工具列之架構邊界原則：
1. **雙畫布工具能力對等**：除「圖釘」（`pins`，因螢幕畫布不含視角平移縮放）與「鎖定視角」（`viewLock`）維持由一般畫布獨佔外，所有一般畫布之工具（包含尺規、圓規、計算機、計時器、膠帶、圖片匯入、停靠選單、延伸直線）均為螢幕畫布所支援，並由各自的視窗管理獨立的 Direct2D 渲染與互動狀態。
2. **螢幕畫布專屬控制項邊界**：螢幕畫布僅額外具備 1. 「作畫／操作穿透切換」按鈕（`_mode`）與 2. 「結束螢幕畫布」按鈕（`_closeButton`），其餘概念、工具列排序與自訂視窗體驗與一般畫布完全一致。
3. **色彩單一入口**：移除螢幕畫布特設的獨立「調色盤」按鈕，雙畫布均以「筆刷與物件設定」面板作為顏色與樣式之唯一配置入口。

## 2026-10-13 — 共用直線辨識幾何、分離宿主持筆計時

screen補上普通畫布已提供的停筆一秒近直線吸附。公用Core StraightStrokeRecognizer只判幾何與screen長度門檻，普通畫布保留WindowsInkCoordinator的pointer sample／hold狀態，screen保留native overlay像素點、DPI尺度與自己的DispatcherTimer。Timer只在持筆期間每100ms檢查，靜止滿一秒且符合幾何才吸附；成功只在活動預覽呈現端點，放開後新增一個line物件；取消及結束都停timer。尚未編譯或實機驗收，若DPI／手寫筆交互不符，優先在宿主adapter校正，不複製第二套幾何規則。

## 2026-10-13 — Screen工具能力不再維護第二份catalog

Screen工具按鍵順序與名稱由一般`ToolbarPreferences` catalog提供；Core policy只列出screen確實接線的能力，再做宿主篩選。新增一般工具不會自動在screen出現，必須先補screen session adapter，避免空按鈕／無作用命令。兩個視窗仍獨立建立XAML與session。填色移入screen的「圖形」選單，沿用原fill設定及Undo，不再佔一格專用chrome。詳[本機優化日誌](WINDOWS_OPTIMIZATION_BATCH_2026-10-13.zh-TW.md)。

ShapeTools選單目錄同時供兩個宿主選形及screen輸入型別檢查使用；選單仍可按宿主呈現不同layout，但順序／labels／keys不再分別編碼。

## 2026-10-13 — 共用直線辨識幾何、分離宿主持筆計時

screen補上普通畫布已提供的停筆一秒近直線吸附。公用Core `StraightStrokeRecognizer`只判幾何與screen長度門檻，普通畫布保留`WindowsInkCoordinator`的pointer sample／hold狀態，screen保留native overlay像素點、DPI尺度與自己的DispatcherTimer。成功只在活動預覽呈現端點，放開後新增一個line物件；取消及結束都停timer。尚未編譯或實機驗收，若DPI／手寫筆交互不符，優先在宿主adapter校正，不複製第二套幾何規則。

## 2026-10-13 — 焦點恢復輪詢不佔用繪圖節拍

螢幕畫布16ms渲染更新不再每幀呼叫`GetForegroundWindow`。焦點記錄獨立為250ms timer，並在進入操作穿透及停止保存前同步取樣；渲染節拍仍專注暫態更新與提交。此項只減少閒置原生API輪詢，未驗證實測流暢度或焦點交接。

## 2026-10-13 — 工具列共用先保留偏好schema與宿主邊界

依使用者GO，新增純Core `ToolbarContentPolicy`，一般與螢幕畫布讀相同`toolbar.json`順序／顯隱，不更改schema；screen policy排除pins與viewLock，物件鎖定仍留screen context menu。每個Window自行建立controls，screen自訂只展示目前已有handler的共同工具。此批不把不完整功能先放進catalog；沒有建置／測試前不宣稱工具齊全。下一階段需為尺規、圖片匯入、圓規、計算機、計時器與共享設定UI建立session-aware adapters，再擴充能力集合。

## 2026-10-13 — 下一批工具catalog以一般畫布為準（規格，尚未實作）

使用者要求screen與一般工具一致，screen省圖釘與圖面zoom。共同catalog／設定UI／命令描述，依一般偏好計算顯隱／排序；screen固定桌面座標省視角導航，物件鎖定仍保留。screen穿透／退出／DPI／保存owner各自管理，同一XAML元素不跨parent重用。尺／圓規／計算機等需真實接線才完成，不只放圖示。

目前仍factory共用＋不同清單；新spec非已交付架構，工具維護減重／SDK包體／性能分開證據，A／B候選政策維持。詳[WT工作清單與取捨](TOOLBAR_AND_SIZE_REVIEW_2026-10-13.zh-TW.md)。

## 2026-10-13 — Store減重採候選比較，尚未決定修改部署

計劃採用同來源／同版號／同架構對照，BASE／A必要元件／B共享SDK分開，A與B成功後才另評估C。Store已無Updater，U方案僅官網／免安裝。保留C#／WinUI／Win2D與WebView2 PDF，.NET保持自包含作保守比較；正式變更仍須Windows端實作及安裝／功能／WACK證據，未採納A或B為已交付架構。

原正式版本／label／保全政策維持。體積只記測量、記錄或推估，首次依賴下載亦計入，不將共享框架說成成本消失。詳[減重計劃](WINDOWS_SIZE_REDUCTION_PLAN_2026-10-13.zh-TW.md)。

## 2026-10-12 — 手冊隨介面語言、候選沿用版本

使用者要求十語使用說明，完成後使用者提交更新。先沿用現有1.0.14 metadata，以guides-2026-10-12標記新開發候選；正式版本決定與Store提交仍由使用者在整批驗證後決定，不因這批手冊新增自動進版。十語頁完整離線、同一模板、25章55段相同契約；頁內切語只影響閱讀，不修改App設定。zh-TW預設及fallback，zh-CN NLS及地區用語，ar RTL，母語與實機項目保持待確認。Store新DevelopmentLabel路徑保留原包與報告。

## 2026-10-12 — 正式進版須完成整批驗證並由使用者決定

覆寫本日先前自動遞增1.0.13／1.0.14決策。開發與試用批次採日期／commit／標籤，不因實作、編譯或封裝而進版；整系列功能完成、當次授權測試與實機／回歸驗證的證據整理後，由使用者決定進版與版號。未驗收或未核准候選不列推薦Store提交包；封裝防覆寫限制不能作為自行提高版本的理由。现有metadata與二進位不假改歷史，先保留1.0.14開發狀態，不再提高。詳RELEASE_POLICY_2026-10-12.zh-TW.md及windows/AGENTS.md。

## 2026-10-12 — 使用者選擇退出保存為預設

使用者明確要求auto-save預設off，覆寫先前無條件15秒／screen debounce預設。沒有此新偏好的現有用戶亦off，明確on者不在每次版本更新重設。手動及離開／關閉保存仍保留；設置明示當機／斷電／強制終了可能丢未保存內容。正常退出有非假百分比ProgressRing、輸入凍結及保存屏障，失败不退出。小畫家流暢度為後續量測目標，不把這次開關當性能達標。

另增產品1.0.14／MSIX1.0.14.0，前一候選1.0.13.0保留；使用者仍需選最新更新包提交，沒有Store認證／發布動作。

## 2026-10-12 — 優先可提交更新與保守減重

使用者希望快速更新Store，允許Windows共用重複功能與改善流暢度。本批先集中ToolbarUi建立政策，保留主／螢幕宿主差異；不重寫渲染引擎。產品採下一正式1.0.13、Store1.0.13.0（最後0），上架1.0.12.0不覆寫。套件先完成可供檢視，上傳／認證及發布另由使用者進行。高風險圖塊cache／命中索引／待機喚醒先列待辦，無新測試授權，不自行跑App／WACK／性能量測。

## 2026-10-11 — 十語即時UI與預設

使用者確認zh-TW、zh-CN、en、ja、ko、es、fr、de、pt-BR、ar。固定正體中文為初次預設，允許首頁手動切換，成功原子保存後才更改UI。採嵌入JSON＋附加資源鍵，以即時更新自製文字並保留文件／設定碼；不把已翻譯顯示值當資料枚舉。阿拉伯語只改閱讀方向，不能鏡像畫布或截圖座標。手冊先明示正體中文；581項十語資源的完成不等於母語或原生UI驗收。Store來源manifest新增十語宣告，送審二進位仍是舊版，不能覆寫1.0.12.0提交。

## 2026-10-11 — 使用者更正與舊試用清理授權

- 一般畫布使用XAML ProtectedCursor，舊SetCursor／WM_SETCURSOR bridge策略由本節覆寫。使用者回報螢幕畫布成功是實機證據；主畫布新方式只編譯／静態核對，實機待試用。
- infinite 不顯示尺寸且保存null；fixed第一次為16:9，保留後續自選；notebook尺寸原預設不變。背景UI共用五種code，未知值保留，取消不寫文件。
- 本次使用者明確指定windows/dist/trials舊未發布版本可清除，覆寫以前「保留所有試用包」決策。新包成功後才清舊包；已發布Release／Store及其他dist不清。舊Data／unknown／modified files先保留至独立local dist備份，不上Git。
- GitHub只保存程式／小型證據文件，trials原已ignored、沒有tracked runtime二進位；不重寫Git歷史，不刪正式Release。私人摘要新增更正段與目前狀態，舊原實作紀錄仍是歷史，不聲稱其實機成功。


## 2026-10-11 — 使用者回饋覆寫與相容邊界

1. 螢幕工具列可增加行／列，不用捲軸藏工具；原「僅中段捲動」決策由本節覆寫。
2. 拖曳浮層／插入線只屬視覺狀態，保留放開提交與單步復原；取消及 ListView 重建要先復原原列 opacity。
3. 箭頭頭部長／寬仍獨立，輪廓線寬改為 StrokeWidth；覆寫 UX_ALIGNMENT／DOCUMENT_ADDITIONS 中固定 2 的舊政策。既有作品不遷移 JSON，重繪／SVG 外觀依新政策；頭部仍連續線。
4. layers 首次在 visible／hidden 均不存在時補入可見；自訂隱藏後不強制再顯示，不改既有工具順序。
5. 清理僅限已確認無正式入口引用的一次性編輯腳本與無用固定尺寸常數；SHA／bytes 清單與失敗原因留紀錄，保留交付產物與作品。對話以需求／決策／覆寫／證據／待辦壓縮存私人庫，不公開完整產品管理或聊天內容。


## 2026-10-11 — 選取模式、物件屬性與圖層分離

首頁採 Single 一般反白，使用者開啟多選才切 Multiple 並顯示批次列／卡片圓形勾選；雙擊與右鍵開啟保留。Inspector 按物件型別分組，刷子入口選到物件時共用同一 Inspector，避免兩套不同屬性。圖層為獨立面板；灰色把手只預覽目標，放開一次正規化全文件 Z 次序並提交，隱藏／其他頁物件相對順序保留。

尺以當前 Canvas 寬度的百分比計算 DIP，預設 90%、可設 20–150%，不把 4K 實體像素当 DIP。螢幕工具列量測三個 StackPanel 再依 DPI 換成視窗像素，僅中段捲動。停筆一秒只辨認近直線，離開 12 DIP 停筆範圍恢復原筆跡；不在計時回呼寫永久物件。

箭頭沿用可選 headLength/headWidth，缺值採 16／10 世界單位，頭部連續 2 單位輪廓，線寬／虛線只改 shaft；同步 native、SVG、命中、框選。圖釘增加可選 color/textColor，schemaVersion 不升級；舊值仍相容，Mac 尚未支援這兩個欄位，限制必須明記。

## 2026-10-11 — 第二批限定渲染候選索引

選簡單網格，保留原ordered scan退路；不先承擔各型別精確hit／擦除／curve bounds或GPU tiles生命週期。低密度視野可以縮減要進renderer的集合，密集場景退回原路徑；沒有聲稱所有場景都更快。固定bounds線性掃描只作immutable synthetic下界，欠缺mutation契約；未選用四叉樹，尚無足夠證據證明其更新／記憶體成本值得增加複雜度。

實測九欄record比對比直接掃描更慢，明確欄位比對收益有限；因此相關setter加非序列化counter以保持直接交易修改相容，O(n)掃counter而非多欄。單物件移動增量更新，Z/list／Undo替換重建；高頻筆點／永久文件交易不變。複雜型別保持global candidate＋既有renderer，不把既有culling相容測試稱全型別精確空間索引。實測／失敗／限制見[本批日誌](PERFORMANCE_BATCH2_2026-10-11.zh-TW.md)。

## 2026-10-10 — 第一批選擇保守順序快取

保留public mutable List／ZIndex契約，用O(n)無配置scan捕捉交易內改動，再僅於order改變時穩定排序；不先把模型改成全面mutation通知，也不把全部文件掃描稱空間索引。RenderPreview不建立order；命中唯讀資料與永久手勢交易不變。源碼／原始結果見[本批紀錄](PERFORMANCE_BATCH1_2026-10-10.zh-TW.md)。CPU配置與耗時有收益，但native viewport重建未一致改善，下一批才按證據比較04／05；沒有先換小畫家式backend或丟輸入點。

現有螢幕快取copy在此GPU出現最大1色階的strict mismatch；選同format／96DPI的GPU bitmap區域複製，保留零容差與layered-window傳輸，沒有以放寬檢查掩蓋失敗。此選擇尚需其他GPU／DPI／device lifecycle驗收；Store送審套件是原版快照，本批source不自動替換它。

## 2026-10-10 — 私人產品管理另用獨立 repo

公開 HeiBan 的技術來源／必要套件 manifest 继续維護。產品管理與跨電腦交接使用獨立 PRIVATE HeiBan-private，不把公開庫分支或子目錄視作私人區域，也不把私人 repo 放成公開 submodule。公開平台入口只連到私人庫；有權限的開發者先取回／讀取紀錄，再核最新平台來源。身份／價格／進度變動兩庫依職責分别提交，不保存密碼／權杖／私鑰。前述公開產品身分屬安裝必要中繼資料，未改寫既有公開歷史。

## 2026-10-10 — 已取得正式 Store 身分，選 SDK single-project MSIX

使用者提供 DD7EC7CF.HeiBan／正式 Publisher／純潔的熊／HeiBan 黑板及產品 9NV8T7RKV4MZ。保存必要公開套件身分，不保存其他帳戶 ID。使用原生 SDK MSIX 管道，不直接壓縮 Unpackaged ZIP；Store 與 EXE／Portable bin／obj 隔離。首份 package version 1.0.12.0，產品 preview.6 保留；後續重送更高版本須提高套件版本。MSIX／bundle 未購買 CA／未自行公開側載，交 Store 重新簽章。只使用 runFullTrust，不先增加 unvirtualizedResources 或承諾資料庫共用；首次移轉／解除安裝保留須驗收。

## 2026-10-10 — 商店身分與第一版移轉前置

正式 MSIX 必須使用 Partner Center 指派的 Identity Name／Publisher／PublisherDisplayName 及使用者保留名稱，不猜測。商店對 MSIX 重新簽章，因此不購買 CA 憑證作為商店前置。EXE FileVersion 與 Store 套件版本分開；取得身分後建立遞增的四段套件版本。首次從 Inno／Portable 遷移、資料重新導向及商店解除安裝生命週期需實際驗收，不能套用獨立版的作品保留結論。GitHub 來源同步不等於 Release 或 Store 更新。

## 2026-10-10 — GitHub 與 MSIX 更新責任

- 現有每使用者 Inno 安裝版及 Portable 使用 GitHub Releases（清單，不能用排除預覽版的 latest）；固定 VirginBear/HeiBan、windows-v 語意版本及程序架構／包類型。preview.6 預設接收預覽，可在更新設定停用背景更新或預覽。只在 App 開啟期間檢查，沒有系統排程／常駐服務。
- 不另外購買 CA 憑證作為 GitHub 更新前置；驗證 GitHub HTTPS／asset SHA 與大小，只描述平台來源與完整性，不當作獨立簽章。Microsoft Store 的 EXE／MSI 路線仍需可信任簽章；MSIX 路線由商店免費簽章／託管／更新，後續需真實 Store Identity／Publisher。
- 主視窗保存作品／教學設定／螢幕註記成功後才交接，helper 等父程序退出再套用；租約與短期互斥鎖阻止新舊同一安裝重疊替換，舊版沒有租約時補查程序。交接 work lock 重試，不強制終止使用者程序。別的視窗未關閉時保留 pending。
- Portable `update-files.json` schema：`Version` 是產品語意版本、`Files` 是相對路徑 → SHA-256 映射；排除 Data／portable.dat／清單本身。封裝時記錄全部程式檔。更新前核對舊／新清單與來源 hash，遇到修改過的已知檔、未知檔名衝突、junction 或壞路徑時改手動處理。普通失敗還原已移動程式檔；停電／強殺不宣稱完成 crash recovery，備份保留供修復。
- Installer 交原 Inno 靜默升級，不跳過其註冊／解除安裝資訊，不變作品根。helper 從安裝目錄外的個別安裝 cache 執行，pending／偏好／結果不放在作品 JSON。保留未知更新偏好欄位。更新不自動重啟，不阻止離線使用。
- `major.minor.patch-preview.N` 以語意排序，stable 高於同版 preview；Windows FileVersion stable 的第四碼為 0，不能用純數字判斷是否已轉正式。待更新架構及 installed／payload 的 PE Machine 均核對。
- 有 MSIX package identity 時不使用 GitHub 檔案替換；本批未製作商店包，不把 identity 偵測分支當作商店驗收。正常關閉／隔離 smoke 及 synthetic 更新檢查不等於實際發布後的網路／硬體驗收。

## 2026-10-10 — GitHub Windows下載只保留最新二進位

使用者明確要求更新及清理GitHub舊版本。先推相應Windows來源，draft上傳並核SHA／size後公開，確認未登入下載可用再刪已替代的Windows二進位及舊HTML。保留歷史Release／tag與SHA／manifest文本，不改寫Git歷史。原本機包與公開授權ZIP分開，公開manifest指向精確source commit，source tag不移動；Mac由其平台另行更新。


## 2026-10-10 — preview.5：右鍵用於物件操作

使用者最新要求取消右鍵切「操作」，取代preview.4的舊偏好。決定右鍵命中物件開編輯／複製／刪除，已選命中保留多選；空白取消手勢但維持作畫。穿透只由模式控制／Ctrl+Alt+D明確切換。移除物件選單的穿透項目，避免物件操作時意外把滑鼠交給下方App。保留歷史preview.4紀錄，最新行為由本條與手冊定義。


## 2026-10-10 — 螢幕物件編輯與右鍵

按使用者最新試用要求，螢幕右鍵任何位置直接切穿透；複製／刪除／文字與層級選單保留在更多 → 選取物件。色圓／線條／填滿在select時修改所選未鎖定物件，其他繪圖工具只改新物件預設；滑桿300ms合併一筆交易、換工具／穿透／保存前提交。填滿只套用有填色語意的圖形。

RegionScreenshotService保留原byte[] API供普通畫布，用CapturedRegion回傳實體桌面選區；螢幕截圖直接加入screen session，座標減去overlay原點，不寫主作品或另存截圖資料夾。Undo／Redo補載內嵌圖片，防止scene Prune後重做缺圖。Shift按主位移軸限制水平／垂直，預覽與提交及A/B端點一致。

首頁單擊選取、Ctrl／Shift多選、雙擊開啟，明確多選按鈕仍支援逐一勾選；批次移到垃圾桶保留原稿與還原。矩形／圈／直線／框選暫態只傳輸舊新bounds合併區域，無手勢換工具不重刷整屏；保留模式alpha全幅刷新與實際內容變更的scene重建。

## 2026-10-10 — 使用者指定CAD框選與預選樣式

方向只依X差，不受往上／往下拖曳影響；包含框藍色實線，碰觸框綠色虛線。框選不使用物件空白AABB誤命中，曲線依同一平滑渲染細分。顏色／線條控制是明確使用者意圖，換工具不得以舊配色蓋回；既有工具特有粗細／透明度不因此被抹平。

圖釘稱「圖釘」，畫布直接編輯，不另開改名對話框。樣式選單不能只檢查Icon非null：PathIcon填滿閉合區域，open path沒有可見筆畫；按鈕／選項要顯示當前值。快捷列原地更新樣式並依model引用重綁，避免同步顯示與操作目標分離。

## 2026-10-10 — 已量測熱點先修正，保留文件契約

以真實原生同機基準和像素等價驗證支撐性能修正。快取永久scene／排版，pointer preview避免逐點JSON；保留文件格式、未知欄位、單筆Undo與資料保存保護。snapshot共享immutable payload、隔離mutable model，hist64／32MB仍保留。新增mutable model欄位時需同步Snapshot與隔離檢查。

保存／縮圖只操作自己的snapshot；DocumentEpoch防切文件回寫。autosave與偏好移到背景／空檔，並不以省略保存提高速度。最終中位與P95只列同VM管線時間，第一輪仍有尖峰；不宣稱端到端延遲、固定fps或所有硬體已驗收。螢幕工具列配置繼續Mac1.0.12基準。


## 2026-10-10 — 基準1.0.12、緊湊列與文字交易

使用Mac Release1.0.12／20261010.4實際來源對齊橫直圖示配置、色圓面板與文字操作。Windows保留Ctrl鍵慣例（Ctrl+Enter完成）及使用者指定的截圖直接回貼／Ctrl+Alt+K清空，未改Mac來源。原生WinUI控制項樣式、材質與平台字型會有細節差異，不宣稱逐像素相同。

新增文字用草稿避免空物件或取消也留下Undo；右鍵面板焦點轉移不自動提交，點畫布／換工具／截圖／保存／結束才提交。多選文字只套用明確指定欄位，保留未改混合值、RichTextSpans與未知欄位；對文字／便簽、當頁、未鎖定範圍一筆Undo。螢幕使用實體像素儲存，8～144pt字級限制及批次設定先乘DPI，編輯器反向換算。

2026-10-10追加：發現共享Mac來源已更新1.0.9／20261010.1（其他工作變更），本輪以此快照跟進UI，不改Mac。Windows升1.0.9-preview.1；作品庫按Mac重排並補上收藏／多選，視角與頁面收左下膠囊。螢幕四邊停靠與直排重排既有控件，避免重建丟值／handlers；右鍵物件編輯優先於穿透，空白才切操作；一鍵清除不確認但一筆Undo，Ctrl+Alt+K避開Windows保留的Ctrl+Alt+Delete。


2026-10-10：依使用者作畫不順回報，先量測渲染管線。保留真實桌面與獨立session，改committed快取及dirty-region更新，不用降低螢幕解析度掩蓋瓶頸；曲線範圍含控制點overshoot、收筆含整段、雷射含前後範圍，確保刪除／消退不殘留。原生像素比對優先於純耗時；時間僅列同VM測量，不承諾fps／端到端筆延遲。


## 2026-10-10 — Mac 1.0.8 功能、緊湊螢幕工具列與清理

- 依使用者截圖對照，把螢幕工具列改為720×80 DIP兩排／720×48 DIP單排，頻繁工具圖示化，六色票與滑桿常駐；低頻命令移更多。使用原生DesktopAcrylicBackdrop，支援不足由Windows回退材質。模式切換保留z-order，不能讓疊層遮住控制列。
- 基準取 Mac 現行可操作功能；Mac 本身未交付的 Google／結構化／PDF 匯入等原型不冒充完成。Windows版本獨立編號1.0.8-preview.2，不共用Swift或改Mac來源。
- 圖層以中文類型序號、文字摘要或Name展示；所有命令仍用物件ID。Name／brushKind／tape狀態與既有Mac契約相容，未知欄位保留。
- 批次編輯提交一筆交易且保護鎖定物件；暫態雷射以有界樣本與計時器渲染，不保存筆跡。
- 螢幕畫布採原生透明Win32疊層＋獨立WinUI控制列，不用桌面截圖充作靜態背景。獨立session／lease／恢復檔，來源board/page只作截圖置入目標。
- 富文字使用 Win2D CanvasTextLayout 的 range 格式與 character regions，SVG用foreignObject保存換行／格式；其閱讀器相容性明列。PDF利用WebView2，圖片仍內嵌，不引入額外PDF字型套件。
- 直接把JSON附在PDF %%EOF之後會破壞strict parser；改合法incremental stream/xref，同Macmarker與base64不變。
- 使用者明確授權清理無用舊Windows包。先完整備份作品／垃圾桶／設定並驗證SHA，才刪舊程式、暫存、重複鏡像；只保留最新四包、當前部署及文字紀錄。保留SDK／Inno工具、所有AppData／Documents與獨立作品備份。

## 先前紀錄（歷史）


## 2026-10-09 — 螢幕畫布入口

依使用者追加要求，W-S01採右上導覽列獨立螢幕圖示，位於閱讀／編輯與圖釘之間；首頁提供完整名稱按鈕，工具列更多提供同一命令。入口隨既有導覽收合，不擴大常駐工具列；共用一個螢幕註記session。首頁無作品啟動與作品綁定截圖回貼分別定義目標流程。此輪只補實作規格，透明視窗／功能／入口尚未接程式；preview.5狀態不變。


## 2026-10-09 — preview.5 自有截圖與試用封裝

- 使用者授權直接交付可在模擬機試用的版本；更版為0.1.0-preview.5。保留舊作品與既有封裝，不執行第2～5批。
- 截圖採獨立Win32區域框選與GDI桌面快照，回傳記憶體BMP給既有圖片解碼／Undo流程；不寫截圖資料夾、不用全域剪貼簿版號推斷來源。框選UI不進入裁切結果。
- 請求綁定文件、頁面與視野中心；切文件、翻頁、首頁、Esc、關閉及逾時取消原生框選。舊請求只清除自己的watcher與取消源。
- 圓規調半徑把手改為半徑65%處，鎖定後停用，讓筆尖可被命中；arc端點先於resize命中，角度以先前端點展開並保持掃弧方向。
- PowerShell封裝腳本保存UTF-8 BOM，兼容Windows PowerShell5.1與pwsh7的中文解析。


## 2026-10-09 — 以最新來源分批開發

- 最新主計劃為 [WINDOWS_DEVELOPMENT_PLAN](WINDOWS_DEVELOPMENT_PLAN_2026-10-09.zh-TW.md)。舊W-V計劃／交付報告保留歷史，不再限制新正式工具的範圍。
- 延用 [現行原生架構](ARCHITECTURE.zh-TW.md)，Windows／Mac／Web 程式、資源、產物分開。Mac1.0.8提供操作及文件語意參考，無共享Swift實作。
- 第0批先修目前來源及原需求；每批可交付本機版本，不等待雲端完成。Antigravity做程式，Codex在使用者交回後審查／Windows驗收／封裝。
- 永久內容、暫態預覽、工作區狀態分離；新增模組與schema先定邊界，工具有UI／建置／互動證據才算交付。計算機／計時tick不修改作品，雷射／HUD不持久化。
- 截圖目標為直接插入可編輯圖片；剪貼簿版號僅證明有變動，結果來源需要可辨識的請求。App自有擷取可作必要替代，具體Windows API選擇待實作時驗證。
- 透明螢幕畫布是獨立session與恢復資料，共用工具／renderer，保留真實底層操作；不能用靜止截圖代替。
- 資產引用與差異歷史為後續規劃，尚未遷移現有嵌入格式；任何實作先保全原圖、未知欄位與可攜性。
- 本輪不更版、不更改依賴、不封裝、不清理產物。計劃決定不表示相應程式已落地。

## 2026-10-09 — 第 0 批修復與第 1 批實作決策

- **WinUI 型別契約解耦**：C# 語法規定 `??` 兩側必須有一方可隱式轉換至另一方。為徹底防止 WinUI 3 中 `Button` 與 `StackPanel` 混用引發 CS0019 編譯錯誤，全域以 `GetToolAnchor(key) => _toolButtons.TryGetValue(key, out var btn) ? btn : (FrameworkElement)Tools` 統一收斂；`MenuFlyoutItem.Icon` 統一使用 `ToolIcons.CreateIcon(name)` 返回合法 `PathIcon`（`IconElement`）。
- **選取快速列渲染解耦**：繪製與 UI 控制項完全分離，嚴禁在 `CanvasSurface_Draw` 中重新排隊清空重建按鈕；分立 `RebuildSelectionBar`（僅選取對象改變時觸發）與 `UpdateSelectionBarPosition`（移動/旋轉/縮放時僅平移 Transform），徹底解決拉動 Slider / 開啟 Flyout 時被 60fps 繪圖回調強制關閉的問題。
- **截圖非同步安全狀態機**：`ScreenshotCaptureCoordinator.State` 改為純讀取屬性，逾時由 watch tick 推進，消除狀態突變副作用；以 `BeginProcessing` 守護多階段解碼；`CancelIfMatching` 防止舊請求例外誤殺新請求；置入方法回傳 `bool`，真正寫入文件才發布成功狀態。
- **圓規與 arc 資料模型相容**：Mac 與 Windows 統一採 `type: "arc"`，並將 `ArcRadius`、`ArcStartAngle`、`ArcSweepAngle` 作為第一公民具名欄位，支持 Direct2D 開口圓弧路徑與整圓退回繪製，並全面納入橡皮擦與包圍盒計算。
- **工具偏好與自訂排序**：工具偏好儲存使用使用者自訂順序；`ShowCustomizeToolbarDialog` 具備 ↑/↓ 排序與 CheckBox 顯示切換，精簡工具列預設 8 項，新工具預設收納至「更多」，保全使用者排版習慣。


## 2026-10-09 — 公開 GPL 來源與限定 Windows SDK 例外

使用者明確選 GPL-3.0，並同意限定平台元件的 GPL 第 7 節連結／散布例外。HeiBan 與衍生仍須提供相應原始碼；Microsoft SDK／runtime 保持原始條款。精確 nupkg license／notice 及第三方版本清單收入公開文件與 ZIP，安裝／使用前要求閱讀並同意該元件條款。

原 preview.5 二進位 payload 不改動；Installer ZIP／Portable 另放 dist/public，重新計算公開包SHA而原 dist保留。最新來源手冊另供下載，未聲稱替換原 App 內手冊。公開 UI 功能／性能未重驗，保持 prerelease與已知限制。
