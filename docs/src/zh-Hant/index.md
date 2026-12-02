# CSManager 手冊

CSManager 是一款 Windows 桌面應用程式，可用於搜尋、瀏覽、編輯與輸出 American Mineralogist Crystal Structure Database (AMCSD) 及 Crystallography Open Database (COD) 所提供的晶體結構。程式內建收錄約 2 萬筆的 AMCSD 資料庫，並可依需求線上取得超過 50 萬筆的 COD 資料庫。讀入的晶體可以 CIF / AMC 格式匯入與匯出，並可將所選晶體傳送至 PDIndexer 或 ReciPro 等相關軟體以進行連動。

## 授權與執行環境

本軟體為依據 [MIT 授權](https://github.com/seto77/CSManager/blob/master/LICENSE.md) 散布的免費軟體。您可以自由複製、散布、修改及商業使用，但再散布時請一併附上著作權聲明與授權全文。本軟體不提供任何擔保，對於因使用而衍生的任何問題，作者概不負責。

以下執行階段需求適用於從此原始碼樹建置的 .NET 11 版本。對於已發布版本，請遵循該版本註明的需求。可攜式 ZIP 套件包含執行階段。

執行時需要可執行 **.NET Desktop Runtime 11**的 Windows OS。

意見與需求請透過電子郵件 (seto.y@omu.ac.jp) 或 GitHub 的 [Issue](https://github.com/seto77/CSManager/issues) 提出。

## 主要頁面

- [主視窗](0-main-window.md)
- [資料庫讀取](1-database-loading.md)
- [晶體清單](2-database-table.md)
- [搜尋](3-search.md)
- [晶體資訊](4-crystal-information/index.md)
- [匯入與匯出](5-import-export.md)
- [與其他軟體的連動](6-interoperation.md)
- [選項與語言](7-options-language.md)
- [疑難排解](troubleshooting.md)
- [版本說明](release-notes.md)
