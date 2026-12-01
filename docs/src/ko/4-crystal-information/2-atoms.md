# 원자

`원자 정보` 탭에서는 결정에 포함되는 원자의 정보를 표시하고 설정합니다. 상단의 목록에 원자들이 표시되며, 각 원자를 클릭하면 자세한 정보가 하단에 표시됩니다.

!!! warning
    원자를 편집했으면 `Add` 또는 `Replace` 버튼을 눌러 주십시오. 누르지 않으면 원자 정보가 목록에 저장되지 않습니다.

## 원자 목록의 조작

- `Add` — 설정한 원자를 목록에 새로 추가합니다.
- `Replace` — 설정한 원자를 현재 선택 중인 원자와 교체합니다.
- `Up` / `Down` — 선택한 원자의 순서를 위아래로 이동합니다.
- `Delete` — 선택한 원자를 목록에서 삭제합니다.

## 원소와 위치

- `Label` — 원자의 라벨을 입력합니다.
- `Element` — 원소를 설정합니다.
- `X`, `Y`, `Z` — 원자의 분율 좌표를 설정합니다. 0부터 1까지의 실수를 입력합니다. 1/2이나 2/3과 같은 분수도 입력할 수 있습니다.
- `Occ` — 점유율을 0부터 1까지의 실수로 지정합니다.

**Origin shift**에서는 프리셋 버튼이나 임의의 값으로 원점 위치를 시프트할 수 있습니다.

## 온도 인자(Debye-Waller factor)

- **Notation** — `U` 또는 `B`를 선택합니다.
- **Model** — 등방성 (Isotropy) 또는 이방성 (Anisotropy)을 선택합니다.
- 온도 인자의 각 성분(`B##` 또는 `U##`)을 입력합니다.

## 산란 인자(Scattering factor)

원자 산란 인자를 계산할 때의 가수나 동위원소 조성을 설정합니다.

- **X-ray** — X선에 대한 탄성 원자 산란 인자의 계산에 사용하는 가수를 선택합니다. 파라미터는 *International Tables for Crystallography volume C*에 기반합니다.
- **Electron** — 전자선에 대한 탄성 원자 산란 인자의 가수를 선택합니다. 중성 원자에는 Kirkland (2010, *Advanced Computing in Electron Microscopy*)를, 이온에는 Peng (1998, *Acta Cryst.* A54, 481-485)를 사용합니다.
- **Neutron** — 중성자의 탄성 산란 길이를 계산하는 동위원소 조성을 선택합니다. `Natural isotope abundance`(천연 존재비) 또는 `Custom isotope abundance`(임의 설정)를 선택할 수 있습니다.
