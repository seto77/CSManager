# 更新履歴

<!-- 261202Cl 新設: GitHub の Release ページと Version.cs の History には 1 行の要約だけを載せ、各版の詳細はこの頁に書く (作者指示。ReciPro・PDIndexer と同じ)。
     正本は日本語と英語。ほかの 9 言語の頁は、英語の頁の本文を取り込む。
     「それ以前の版」は CSManager/Version.cs の History から機械で写した (まったく同じ行の重複は 1 つにした)。
     v.1.913 の節は、公開した Release の本文 (英語) を訳した。次の版の番号と日付は、公開のときに入れる。 -->

CSManager の各版で何が変わったかをこの頁にまとめます。GitHub の [Release ページ](https://github.com/seto77/CSManager/releases) には各版の 1 行の要約とダウンロードのリンクだけを載せ、詳細はここに書きます。

## v.1.914 (2026-12-02)

結晶データベースが、粉末回折線を収めた新しい形式 (cdb4) になり、COD は取り直しになります。.NET 11 で動くようになりました。新旧の版のあいだでは結晶を受け渡せないので、ReciPro・PDIndexer・IPAnalyzer も一緒に更新してください。

### データベース

- **形式 (cdb4)**: 結晶ごとに、強い d 値 16 個の一覧の代わりに、粉末回折線 (d > 0.8 Å) の位置と X 線の強度を収めました。`.cdb`・`.cdb2`・`.cdb3` は読めません。`.cdb3` で保存したデータベースは、元の CIF・AMC ファイルを取り込んで作り直してください。
- **AMCSD と COD**: 同梱の AMCSD (21,588 件、約 7.5 MB) と COD (534,955 件、約 970 MB) を、新しい形式で作り直しました。
- **COD のダウンロード**: 手元に無い、壊れている、または配布元のものと違うときは、確認せずにダウンロードし、取得したファイルを照合します。この版で初めて COD を読み込むときは、以前に取得していても取り直すので、終わるまでウィンドウを閉じないでください。途中で切れたときは、次に読み込むとき、一致しないファイルだけを取ります。配布元で中身の変わらないファイルは取り直しません。配布元につながらないときは、手元に新しい形式の正しい COD があれば、それを読み込みます。
- **結晶の追加**: 結晶を追加・入れ替え・インポートするときに、回折線を計算します。原子の多い結晶では時間がかかることがあります。

### 検索

- **d値**: 収めた回折線から Cu Kα で強い 16 本を選んで照合するので、見つかる結晶が以前と変わることがあります。以前は各結晶の最初の約 200 個の反射しか調べず、単位胞の大きい結晶の強い線を落としていました。今は d = 0.8 Å までの反射をすべて調べます。
- **散乱因子を無視 (修正)**: 長い軸を持つ結晶で、指数の大きい面の一部を検索していませんでした。

### 結晶

- **三方・六方の座標 (修正)**: 結晶を読むとき、1/12 の倍数に近い座標の符号・整数部・指数が落ちることがありました (−0.3333 が +1/3 になるなど)。AMCSD の 25 件と COD の 925 件で、化学式と密度を直しました。
- **負の原子変位パラメータ (修正)**: 負の B (負の U<sub>iso</sub>) と、正定値でない異方性テンソルで反射の方向の値が負になる場合を、0 とみなすようにしました (温度因子は 1 以下)。以前は高角の強度が膨らみ、有限でなくなる結晶もありました。AMCSD の 349 件と COD の 1,283 件で回折線が変わりました。構造 (格子・原子) は変わっていません。
- **異方性の原子変位パラメータ (修正)**: 六方軸の [210]・[120] 方向の 2 回軸、またはそれに垂直な鏡映面・映進面を持つ空間群で、異方性の温度因子がこれらの操作のあいだで入れ替わっていました。構造因子と回折線の強度が変わります。
- **ビーム相互作用**: 中性原子の電子散乱因子を Kirkland (2010) に替えました (イオンは以前と同じ Peng ら)。電子の飛程は、相対論的な Bethe の阻止能と Joy–Luo の補正で計算します。
- **CIF の読み込み**: 速くなりました (COD のファイルでの試験で約 3 倍)。

### 読み込み・保存・他ソフトとの連携

- **複数のデータベースファイル (修正)**: `データベースを読込` で複数のファイルを選ぶと、2 つ目以降が黙って無視されていました。データベースファイルをウィンドウにドロップしても読み込めます。
- **読み込み**: 手元の COD の照合とダウンロードの待ちで、ウィンドウが固まらなくなりました。読み込みが途中で失敗したときは、そこまでに読んだ結晶を表に残しません。別の CSManager が読んでいる最中のファイルも読み込めます。
- **他ソフトとの連携**: データベースの読み込みと、その後の自動の再検索で、先頭の結晶がクリップボード経由で他のソフトへ送られることがなくなりました。受け渡す結晶の形式が変わり、v.4.954 までの ReciPro と v.4.465 までの PDIndexer は、この版から送られた結晶を無視し、今の結晶をそのまま残します。

### その他

- インストーラー版には **.NET Desktop Runtime 11** が必要です。ポータブル ZIP は、ランタイムを同梱しています。
- **起動 (修正)**: 起動のたびに、利用者のアプリケーションデータの中のフォルダーを消していて、そのフォルダーが使用中 (エクスプローラーで開いているなど) だと起動できませんでした。更新のときに残ったインストーラーは消すようにしました。
- **数値欄 (修正)**: 小数点がカンマの地域で表示が崩れる、指数表記の末尾の 0 が削られる (1.2E-10 → 1.2E-1)、小さい負の値が −0.000 と表示される、の 3 つを直しました。
- **ほかの修正**: Windows の地域がトルコのとき、大文字で書いた元素記号を読み違えていました。原子のパネルの `カスタムシフトを適用` が翻訳されていませんでした。メニューの用語を統一しました。

## v.1.913 (2026-11-06)

AMCSD (21,588 件) と COD (534,898 件) を更新し、データベースの検索と保存、結晶のインポートと編集、対称性の機能、多言語の画面を改良しました。

- **データベース**: 同梱の AMCSD (21,588 件) と、ダウンロードする COD (534,898 件) を更新しました。原子変位パラメータと CIF の空間群の扱いの修正を反映して作り直しています。
- **検索と保存**: 格子定数の検索と、水素・重水素の検索を直しました。文献情報が欠けたデータの扱いを改良し、検索で絞り込んでいるときの保存を直しました。保存は、一時ファイルに書き終えてから既存のファイルを置き換えます。
- **インポートと編集**: CIF の空間群の判定を改良し、大文字の拡張子 `.CIF`・`.AMC` に対応しました。クリップボードでの結晶の受け渡し、原子変位パラメータの換算、編集したときに結晶の情報が失われる不具合を直しました。
- **結晶の機能**: 化学組成の詳細と、空間群の群・部分群の関係を調べる機能を加え、対称性のデータと空間群の検索を直しました。
- **画面**: 多言語の画面の訳・専門用語・ツールチップを見直し、ヘルプから、選んでいる言語のマニュアルを開くようにしました。

## それ以前の版

以下の 1 行の要約は、CSManager の `ヘルプ` ▸ `バージョン履歴` に出るものと同じです。2011 年の ver1.54 以後は英語で書いています (原文のまま載せます)。

### 2026

- **ver1.912** (2026/06/25) Added arm64 and portable ZIP packages to the distribution. Multilingual user interface.
- **ver1.911** (2026/04/27) Renewed COD database (533,220).
- **ver1.910** (2026/04/06) Reduced the size of the installer package.

### 2025

- **ver1.909** (2025/12/11) Fixed minor bugs. Renewed AMCSD database (21,478).
- **ver1.906** (2025/12/05) Renewed AMCSD database (21,477).
- **ver1.905** (2025/11/26) Fixed a minor bug.
- **ver1.904** (2025/11/14) Updated .Net Desktop Runtime to 10.0. Renewed COD database (529,139).
- **ver1.903** (2025/05/29) Renewed AMCSD database (21,286) and COD database (524,740).
- **ver1.901** (2025/05/11) Renewed COD database (524,295).
- **ver1.900** (2025/01/16) Reduced memory usage (thx to Nagai-san!). Renewed COD database (520,845).

### 2024

- **ver1.899** (2024/12/07) Fixed a bug on the clipboard operation.
- **ver1.898** (2024/11/13) Updated .Net Desktop Runtime to 9.0. Renewed AMCSD database (contains 21,044) and COD database (519,205).
- **ver1.897** (2024/06/30) Renewed AMCSD database (contains 21,026) and COD database (514,854).
- **ver1.896** (2024/01/04) Updated .Net Desktop Runtime to 8.0. Fixed a broken link to manual pages.

### 2023

- **ver1.895** (2023/09/29) Renewed AMCSD database (contains 21,004) and COD database (506,047).

### 2022

- **ver1.894** (2022/11/16) Updated .Net Desktop Runtime to 7.0. Renewed COD database (494,508). Changed algorithm when saving and loading.
- **ver1.893** (2022/10/27) Improved search function.
- **ver1.892** (2022/10/26) Fixed minor bugs.
- **ver1.891** (2022/09/09) Renewed AMCSD database (contains 20,997) and COD database (490,180).

### 2021

- **ver1.890** (2021/11/12) Target framework is changed to .Net Desktop Runtime 6.0.
- **ver1.888** (2021/07/16) Renewed AMCSD database (contains 20,819)
- **ver1.887** (2021/07/12) Changed the target framework to .Net 5.0. Improved loading speed of database. Renewed COD database (463,756)
- **ver1.886** (2021/03/23) Renewed AMCSD database (contains 20,797). Fixed minor bugs.

### 2020

- **ver1.885** (2020/12/10) Fixed an initializing bug.
- **ver1.884** (2020/11/18) Renewed COD database (463,756).
- **ver1.883** (2020/07/28) Fixed minor GUI bugs.
- **ver1.882** (2020/07/14) Renewed AMCSD database (20,718).
- **ver1.881** (2020/07/10) Renewed COD database (458,512).
- **ver1.880** (2020/06/06) Renewed COD database (457,000).
- **ver1.879** (2020/05/15) Minor bugs fixed.
- **ver1.878** (2020/05/14) Renewed AMCSD database (contains 20,698) and COD database (456,027).
- **ver1.877** (2020/04/02) Fixed a minor bug.
- **ver1.876** (2020/03/22) Fixed a minor bug.
- **ver1.875** (2020/03/19) Fixed a minor bug.
- **ver1.874** (2020/03/18) Fixed a minor bug.
- **ver1.873** (2020/03/17) Changed: File format of database is changed (cdb2 => cdb3).
- **ver1.871** (2020/03/14) Improved: Loading speed of database becomes faster.
- **ver1.87** (2020/03/14) Renewed COD database (452,532).
- **ver1.861** (2020/03/03) Fixed a minor bug on distribution problem.
- **ver1.86** (2020/03/01) Changed: Download site is changed to GitHub.

### 2019

- **ver1.85** (2019/09/10) Renewed COD database (406,999). Changed .Net framework version to 4.8.
- **ver1.841** (2019/06/26) Renewed AMCSD database (contains 20,698 crystals) and COD database (404,015).
- **ver1.84** (2019/04/10) Changed the installer. ClickOnce version will be not maintained in the future.
- **ver1.833** (2019/02/20) Changed .Net framework version to 4.7.2.

### 2018

- **ver1.832** (2018/12/20) Fixed minor bugs.
- **ver1.831** (2018/12/18) Fixed minor bugs.
- **ver1.83** (2018/11/20) Renewed AMCSD database (contains 20,574 crystals) and COD database (396,244). Modified some inconsistencies.
- **ver1.82** (2018/02/20) Renewed AMCSD database (contains 20,537 crystals) and COD database (386,893).
- **ver1.811** (2018/02/19) Minor bug fix.

### 2016

- **ver1.81** (2016/09/18) Renewed AMCSD database (contains 20,468 crystals) and COD database (361,953).
- **ver1.80** (2016/03/03) Renewed AMCSD database (contains 20,372 crystals) and COD database (353,229).

### 2015

- **ver1.79** (2015/10/11) Renewed AMCSD database (contains 20,151 crystals) and COD database (334,870).
- **ver1.781** (2015/07/13) Fixed a bug on loading database.
- **ver1.78** (2015/07/13) Added a font size option.
- **ver1.77** (2015/07/06) Fixed a bug on Loading COD database.
- **ver1.76** (2015/03/19) Renewed AMCSD database (contains 20,143 crystals) and COD database (306,566). Fixed a bug on Debye-Waller factor calculations (thx Dr. Koga).
- **ver1.752** (2015/01/15) Fixed a minor bug on loading a COD file.

### 2014

- **ver1.751** (2014/11/06) Fixed a minor bug on UI in Japanese.
- **ver1.75** (2014/10/30) Renewed AMCSD database (contains 20,121 crystals) and COD database (296,540), and improved UI.
- **ver1.742** (2014/10/27) Fixed a bug on scattering factor information.
- **ver1.741** (2014/05/16) Fixed: a bug on transport crystal data through clipboard.
- **ver1.74** (2014/02/11) Renewed AMCSD database (contains 19,924 crystals) and COD database (250,274).

### 2013

- **ver1.732** (2013/10/27) Fixed small bugs on appearance
- **ver1.731** (2013/08/17) Renewed AMCSD database(contains 38,581 crystals).
- **ver1.73** (2013/08/15) Renewed COD database(contains 234,989 crystals).
- **ver1.721** (2013/02/26) Changed address of help page.
- **ver1.72** (2013/02/25) Added: Update check function.
- **ver1.71** (2013/02/20) Added: CIF file export function.

### 2012

- **ver1.702** (2012/12/19) Fixed a small bug.
- **ver1.701** (2012/12/05) Fixed a small bug.
- **ver1.70** (2012/08/21) Renewed AMCSD database (contains 37,961 crystals) and COD database (204,657). Fixed a small bug.

### 2011

- **ver1.60** (2011/12/28) Database format was modified and got slim size. Renewed AMCSD database (contains 37,898 crystals) and COD database(150,294).
- **ver1.54** (2011/10/21) Added language option (en/ja).
- **ver1.53** (2011/04/09) AMCSDとCODのデータをコンパイルしたものをHPに配布。データベース読み込みさらに高速化。
- **ver1.52** (2011/04/05) データベース読み込みを高速化。データベース形式を変更(cdb-\>cdb2)しました。前の形式は読み込みのみ可能です。
- **ver1.51** (2011/04/05) 標準データベース更新。データ数: 37658

### 2010

- **ver1.51** (2010/05/09) 開発環境をVS2010に変更 && 標準データベース更新。データ数: 34786

### 2009

- **ver1.50** (2009/10/15) 標準データベース更新。データ数: 34329 && アプリ間の通信がうまくいかないバグを更新しました。
- **ver1.49** (2009/09/03) 64bit OSに対応しました。 メモリさえ積んであれば快適に動くはずです。

### 2008

- **ver1.48** (2008/06/20) メールアドレス等を変更しました。
- **ver1.47** (2008/06/19) 標準データベース更新。 データ数: 33073
- **ver1.46** (2008/04/20) 標準データベース更新。 データ数: 32807
- **ver1.45** (2008/02/24) 標準データベース更新。 データ数: 32661
- **ver1.44** (2008/02/11) 他ソフトとの連携を強化
- **ver1.43** (2008/01/27) 標準データベース更新。このバージョンからデータベースをまとめて一つにしました。
- **ver1.42** (2008/01/26) 起動時にヒントを表示できるようにしました。
- **ver1.41** (2008/01/21) 発行元を変更
- **ver1.40** (2008/01/07) 内部形式変更 + 標準データベースを更新

### 2007

- **ver1.39** (2007/11/12) 標準データベースを更新。
- **ver1.38** (2007/10/27) 共通フォーム&コントロールの部分を分離しDLL化した
- **ver1.37** (2007/10/10) 標準データベースを更新。
- **ver1.36** (2007/09/03) 標準データベースを修正。重複を消したので見かけ上、数が減っています。
- **ver1.35** (2007/08/16) 標準データベースを修正。
- **ver1.34** (2007/07/31) 標準データベースを修正。
- **ver1.34** (2007/07/14) d値で検索できるようにしました。これに伴いデータベースが若干大きくなりました。
- **ver1.33** (2007/07/05) 結晶軸の計算のところでバグを修正
- **ver1.32** (2007/06/27) ドラッグドロップ関連を修正
- **ver1.31** (2007/06/21) ホームページアドレス変更
- **ver1.30** (2007/06/19) CIF, AMCファイルをインポートできるようにしました。PDIndexerの結晶データも読み込み可能に。
- **ver1.29** (2007/06/18) デフォルトの構造データベースをソフトと同梱しました。起動時に自動読み込み機能を追加
- **ver1.28** (2007/06/18) 構造描画機能は別ソフト「ReciPro」に移行しました。
- **ver1.27** (2007/05/14) 画像が保存できなかったバグを修正 + メモリ使用量が増大するバグ修正
- **ver1.26** (2007/04/23) 検索機能を強化 周期表をつけました。 & バグ修正
- **ver1.25** (2007/04/11) 検索機能を完全実装 & バグ修正
- **ver1.24** (2007/02/20) 原子位置の計算のところを若干修正
- **ver1.23** (2007/02/20) データベースファイルの読み込みを若干高速化
- **ver1.22** (2007/02/16) 対称性･結晶構造の計算を若干高速化
- **ver1.21** (2007/02/15) 原子位置が正常に表示されないバグを修正
- **ver1.20** (2007/02/08) StructureViewerのデザインを変更
- **ver1.19** (2007/02/07) マウスホイールで拡大/縮小 && 回転を若干高速化
- **ver1.18** (2007/02/04) 格子面の表示が可能になりました。
- **ver1.17** (2007/02/03) 選択した複数の原子間の長さ・角度などが表示できるようにしました。
- **ver1.16** (2007/02/02) 原子の選択が可能になりました。
- **ver1.15** (2007/01/29) カメラ回転を廃止 && 軸･面での回転機能をつけました。
- **ver1.14** (2007/01/28) 透明なオブジェクトを正しく描画できるようにしました。(完全ではないんですが..まいいか)
- **ver1.13** (2007/01/26) UnitCellの表示を出来るようにしました。
- **ver1.12** (2007/01/24) Polyhedraの表示を正しくおこなえるようにしました。
- **ver1.11** (2007/01/24) Bonds, Polyhedraをとりあえず描画できるようにしました。細かい設定はまだです。
- **ver1.10** (2007/01/21) 結晶構造の描画機能をつけました。まだまだ発展途上です。
- **ver1.00** (2007/01/19) PDIndexerから分離
