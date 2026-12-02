# 다른 소프트웨어와의 연동

CSManager는 PDIndexer나 ReciPro 같은 관련 소프트웨어와 결정 데이터를 주고받을 수 있습니다.

## 선택 시 자동 전송

[결정 리스트](2-database-table.md)에서 결정을 선택했을 때, PDIndexer나 ReciPro가 실행되어 있으면 그 결정의 정보가 클립보드를 통해 자동으로 전송됩니다. CSManager에서 결정을 선택하기만 하면 대상 소프트웨어에 같은 결정을 읽어 들일 수 있습니다.

이 소프트웨어들은 모두 최신 버전을 사용하십시오. 2026년 12월 이후에 배포된 버전(cdb4 데이터베이스 사용)과 그 이전 버전 사이에서는 결정을 주고받을 수 없습니다.

[결정 정보](4-crystal-information/index.md)를 우클릭하여 `Send this crystal to other software`를 선택해도 현재 결정을 보낼 수 있습니다.

## 결정 리스트 가져오기

`파일` 메뉴의 `PDI 결정 데이터 가져오기 (*.xml)`에서 PDIndexer나 ReciPro의 결정 리스트 (`*.xml`)를 읽어 들일 수 있습니다([가져오기와 내보내기](5-import-export.md) 참조).
