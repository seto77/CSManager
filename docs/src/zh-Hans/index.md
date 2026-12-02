# CSManager 手册

CSManager 是一款用于检索、浏览、编辑和导出晶体结构的 Windows 桌面应用程序，所用数据来自 American Mineralogist Crystal Structure Database (AMCSD) 与 Crystallography Open Database (COD)。程序内置了收录约 2 万个晶体结构的 AMCSD 数据库，同时还可按需在线获取收录超过 50 万个结构的 COD 数据库。读入的晶体可以 CIF / AMC 格式导入和导出，并可将选中的晶体转送至 PDIndexer、ReciPro 等相关软件实现协同。

## 许可证与运行环境

本软件是依据 [MIT 许可证](https://github.com/seto77/CSManager/blob/master/LICENSE.md) 发布的免费软件。您可以自由复制、分发、修改以及用于商业用途，但在再分发时请同时附上版权声明和许可证全文。本软件不提供任何担保，作者对因使用本软件而产生的任何问题概不负责。

以下运行时要求适用于从此源代码树构建的 .NET 11 版本。对于已发布版本，请遵循该版本注明的要求。便携式 ZIP 包包含运行时。

运行需要可运行 **.NET Desktop Runtime 11**的 Windows 操作系统。

意见与需求请通过邮件 (seto.y@omu.ac.jp) 或 GitHub 的 [Issue](https://github.com/seto77/CSManager/issues) 反馈。

## 主要页面

- [主窗口](0-main-window.md)
- [数据库读取](1-database-loading.md)
- [晶体列表](2-database-table.md)
- [检索](3-search.md)
- [晶体信息](4-crystal-information/index.md)
- [导入与导出](5-import-export.md)
- [与其他软件的协同](6-interoperation.md)
- [选项与语言](7-options-language.md)
- [故障排查](troubleshooting.md)
- [版本说明](release-notes.md)
