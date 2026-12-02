# CSManager 매뉴얼

CSManager는 American Mineralogist Crystal Structure Database (AMCSD)나 Crystallography Open Database (COD)가 제공하는 결정 구조를 검색, 열람, 편집, 출력하기 위한 Windows 데스크톱 애플리케이션입니다. 약 2만 건을 수록한 AMCSD 데이터베이스를 동봉하고 있으며, 50만 건이 넘는 COD 데이터베이스도 온디맨드로 가져올 수 있습니다. 읽어 들인 결정은 CIF / AMC 형식으로 가져오기/내보내기할 수 있으며, 선택한 결정을 PDIndexer나 ReciPro 등의 관련 소프트웨어로 전송하여 연동할 수 있습니다.

## 라이선스와 동작 환경

본 소프트웨어는 [MIT 라이선스](https://github.com/seto77/CSManager/blob/master/LICENSE.md) 하에 배포되는 무료 소프트웨어입니다. 복사, 배포, 수정, 상업적 이용 등을 자유롭게 할 수 있지만, 재배포 시에는 저작권 표시와 라이선스 전문을 동봉해 주십시오. 본 소프트웨어는 무보증이며, 이용으로 인해 발생한 어떠한 문제에 대해서도 제작자는 책임을 지지 않습니다.

아래 런타임 요구 사항은 이 소스 트리에서 만든 .NET 11 빌드에 적용됩니다. 공개된 릴리스는 해당 릴리스에 명시된 요구 사항을 따르십시오. 포터블 ZIP에는 런타임이 포함됩니다.

동작에는 **.NET Desktop Runtime 11**이 동작하는 Windows OS가 필요합니다.

의견과 요청은 이메일 (seto.y@omu.ac.jp) 또는 GitHub의 [Issue](https://github.com/seto77/CSManager/issues)로 보내 주십시오.

## 주요 페이지

- [메인 윈도우](0-main-window.md)
- [데이터베이스 읽기](1-database-loading.md)
- [결정 리스트](2-database-table.md)
- [검색](3-search.md)
- [결정 정보](4-crystal-information/index.md)
- [가져오기와 내보내기](5-import-export.md)
- [다른 소프트웨어와의 연동](6-interoperation.md)
- [옵션과 언어](7-options-language.md)
- [문제 해결](troubleshooting.md)
- [릴리스 노트](release-notes.md)
