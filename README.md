<h1 align="center">📈 PipePressureTest</h1>

<p align="center"><strong>반도체 장비 가스 배관 압력 검사 시뮬레이터</strong></p>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=flat&amp;logo=dotnet&amp;logoColor=white"> <img alt="WinForms" src="https://img.shields.io/badge/WinForms-186499?style=flat&amp;logo=dotnet&amp;logoColor=white"></p>

<p align="center">2026.07.30 – 07.31 · 개인 프로젝트 · .NET 6</p>

<p align="center"><a href="https://github.com/woozz-517">프로젝트 목록</a> · <a href="#demo">시연</a> · <a href="#role">담당 업무</a> · <a href="#design">설계</a> · <a href="#checks">검증</a> · <a href="#run">실행</a></p>

반도체 배관 설비 현장에서 도통·가압을 점검했던 경험을 바탕으로, 검사 조건을 정하고 결과를 기록하는 과정을 WinForms로 구현했습니다. 장비와 배관을 선택하면 압력 변화와 최종 판정을 한 화면에서 확인할 수 있습니다.

<a name="demo"></a>

## 🎬 시연

![압력 주입부터 유지, 최종 판정까지의 모의 검사](docs/images/demo.gif)

<table>
<tr>
<td width="50%" align="center"><a href="docs/images/admin_mode.png"><img src="docs/images/admin_mode.png" alt="관리자 모드에서 합격·불합격 시나리오 선택" width="100%"></a></td>
<td width="50%" align="center"><a href="docs/images/inspection_result.png"><img src="docs/images/inspection_result.png" alt="검사 조건과 최종 판정 이력 조회" width="100%"></a></td>
</tr>
<tr><td align="center">관리자 모드에서 합격·불합격 시나리오 선택</td><td align="center">검사 조건과 최종 판정 이력 조회</td></tr>
</table>

<a name="role"></a>

## 👨‍💻 담당 업무

| 단계 | 구현 내용 | 코드 |
| --- | --- | --- |
| 조건 입력 | 장비·유체·라인별 기준 압력 표시와 입력 범위 확인 | [검사 화면](src/Forms/Inspection/MainForm.cs) |
| 모의 운전 | 타이머로 압력 상승과 배관 흐름을 표시하고 유지 후 결과 판정 | [판정 로직](src/Forms/Inspection/MainForm.cs#L631-L681) |
| 이력 관리 | 조작자와 관리자의 결과를 파일로 나눠 저장하고 각각 조회 | [결과 화면](src/Forms/Results/) |

<a name="design"></a>

## ⚙️ 설계와 문제 해결

### 화면에서 판정까지

```mermaid
flowchart LR
    A["장비·라인 선택"] --> B{"입력 범위 확인"}
    B -->|범위 밖| A
    B -->|통과| C["주입 표시"]
    C --> D["5초 유지"]
    D --> E["모의 저하율 판정"]
    E --> F["모드별 이력 저장"]
```

일반 모드는 모의 압력 저하율을 생성해 최종 압력을 계산합니다. 프로그램 안에서는 저하율이 **5% 이하이면 합격**, 5%를 초과하면 불합격으로 표시합니다. 화면에 반올림한 압력값 대신 계산에 사용한 저하율로 판정합니다.

### 불합격 화면을 반복해서 확인하려면

일반 모드는 임의의 값을 사용하므로 원하는 결과가 나올 때까지 기다려야 합니다. 관리자 모드에서는 합격과 불합격을 직접 선택해 두 경로를 반복 확인할 수 있습니다. 이때 만든 시험 기록은 조작자 이력과 분리했습니다.

<a name="checks"></a>

## 🧪 검증과 한계

### 모드별 저장 결과

2026년 8월 9일부터 11월 18일까지 저장된 시뮬레이터 실행 기록과 백업을 대조했습니다. 검사 시각이 서로 다른 **9건**에서 [결과 파일의 7개 항목](#result-format)을 모두 확인했습니다.

| 모드 | 저장 파일 | 확인한 기록 | 주입 압력 → 최종 압력 예시 |
| --- | --- | ---: | --- |
| 조작자 | `Result.txt` | 합격 7건 | 6.0 → 5.9 kgf/cm² |
| 관리자 | `TestResult.txt` | 불합격 2건 | 8.0 → 7.3 kgf/cm² |

조작자 모드는 압력 저하율을 임의로 생성하고, 관리자 모드는 사용자가 결과를 선택합니다. 저장 기록으로 두 모드의 파일이 분리된 것을 확인했습니다. 압력은 소수 첫째 자리로 반올림해 저장하므로 경계값의 판정을 파일만으로 재현하기는 어렵습니다.

> 5초 유지와 저하율 5%는 시뮬레이터의 설정값입니다. 실제 배관에 적용할 검사 기준이나 현장 합격률은 이 기록으로 판단할 수 없습니다.

<a name="run"></a>

## 🚀 실행 방법

1. Visual Studio 2022에서 `PipePressureTest.sln`을 엽니다. .NET 6 SDK와 Windows Forms 개발 도구가 필요합니다.
2. 빌드한 뒤 실행합니다. 명령줄에서는 `dotnet run`으로 실행할 수 있습니다.
3. 로그인 화면에서 모드를 선택하면 해당 모드의 비밀번호가 화면에 표시됩니다.

| 모드 | 비밀번호 |
| --- | --- |
| Operator | `1234` |
| Administrator | `admin` |

> 로그인은 화면 모드를 나누는 용도이며 보안 인증 기능은 아닙니다.

<a name="result-format"></a>

### 🗂️ 결과 파일 형식

결과 파일은 프로그램을 실행한 작업 폴더에 만들어집니다. 한 줄에 검사 1건을 7개 항목으로 기록합니다.

```text
검사 일시|장비|유체|라인|주입 압력|최종 압력|판정
2026-11-18 11:53:01|4EKGF915|CDA|B4|6.0 kgf/cm²|5.9 kgf/cm²|합격
```

| 파일 | 내용 |
| --- | --- |
| `Result.txt` | 조작자 모드의 일반 검사 결과 |
| `TestResult.txt` | 관리자 모드의 테스트 결과 |
