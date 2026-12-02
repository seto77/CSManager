# CSManager マニュアル

CSManager は、American Mineralogist Crystal Structure Database (AMCSD) や Crystallography Open Database (COD) が提供する結晶構造を、検索・閲覧・編集・出力するための Windows デスクトップアプリケーションです。約 2 万件を収録した AMCSD データベースを同梱しており、50 万件を超える COD データベースもオンデマンドで取得できます。読み込んだ結晶は CIF / AMC 形式でインポート・エクスポートでき、選択した結晶を PDIndexer や ReciPro などの関連ソフトへ転送して連携できます。

## ライセンスと動作環境

本ソフトウェアは [MIT ライセンス](https://github.com/seto77/CSManager/blob/master/LICENSE.md) のもとで配布する無償ソフトです。コピー・配布・改変・商用利用などを自由に行えますが、再配布時は著作権表示とライセンス全文を同梱してください。本ソフトウェアは無保証であり、利用によって生じたいかなる問題についても作者は責任を負いません。

以下のランタイム要件は、このソースツリーから作成する .NET 11 ビルドに適用されます。公開済みリリースでは、そのリリースに記載された要件に従ってください。ポータブル ZIP にはランタイムが含まれます。

動作には **.NET Desktop Runtime 11** が動作する Windows OS が必要です。

ご意見・ご要望は、メール (seto.y@omu.ac.jp) または GitHub の [Issue](https://github.com/seto77/CSManager/issues) へお寄せください。

## 主なページ

- [メインウィンドウ](0-main-window.md)
- [データベース読込](1-database-loading.md)
- [結晶リスト](2-database-table.md)
- [検索](3-search.md)
- [結晶情報](4-crystal-information/index.md)
- [インポートとエクスポート](5-import-export.md)
- [他ソフトとの連携](6-interoperation.md)
- [オプションと言語](7-options-language.md)
- [トラブルシューティング](troubleshooting.md)
- [更新履歴](release-notes.md)
