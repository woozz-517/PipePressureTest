<h1 align="center">📈 PipePressureTest — C#·WinForms 기반 반도체 장비 배관 압력 검사 시뮬레이터</h1>

<p align="center"><strong>반도체 장비 가스 배관 압력 검사 시뮬레이터</strong></p>

<p align="center"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=flat&amp;logo=dotnet&amp;logoColor=white"> <img alt="WinForms" src="https://img.shields.io/badge/WinForms-186499?style=flat&amp;logo=dotnet&amp;logoColor=white"></p>

<p align="center">2026.07.30 – 07.31 · 개인 프로젝트 · .NET 6</p>

<p align="center"><a href="https://github.com/woozz-517">프로젝트 목록</a> · <a href="#demo">시연</a> · <a href="#role">구현 기능</a> · <a href="#design">판정 방식</a> · <a href="#checks">검사 이력</a> · <a href="#run">실행</a></p>

반도체 배관 설비 업무를 하면서 배관의 도통과 가압 상태를 점검했습니다. 당시 작업 순서에 맞춰 WinForms 시뮬레이터를 만들었습니다. 검사 이력에는 장비 번호, 유체 종류, 배관 라인과 함께 **주입 압력, 최종 압력, 판정 결과**를 기록했습니다.

<a name="demo"></a>

## 🎬 시연

<p align="center">
  <a href="https://www.youtube.com/watch?v=Dp6Opb-wLLM"><strong>▶ YouTube에서 전체 시연 보기 · 03:30</strong></a>
</p>

![압력 주입부터 유지, 최종 판정까지의 모의 검사](docs/images/demo.gif)

<table>
<tr>
<td width="50%" align="center"><a href="docs/images/admin_mode.png"><img src="docs/images/admin_mode.png" alt="관리자 모드에서 합격·불합격 시나리오 선택" width="100%"></a></td>
<td width="50%" align="center"><a href="docs/images/inspection_result.png"><img src="docs/images/inspection_result.png" alt="검사 조건과 최종 판정 이력 조회" width="100%"></a></td>
</tr>
<tr><td align="center">관리자 모드에서 합격·불합격 시나리오 선택</td><td align="center">검사 조건과 최종 판정 이력 조회</td></tr>
</table>

<a name="role"></a>

## 👨‍💻 구현 기능

[장비와 유체를 선택하면](src/Forms/Inspection/MainForm.cs) 기준 압력과 선택 가능한 배관 라인이 표시됩니다. 검사 조건이 빠졌거나 주입 압력이 허용 상한을 초과하면 [검사를 시작할 수 없습니다](src/Forms/Inspection/MainForm.cs#L485-L507). 주입 후 기준 압력에 도달하지 못하면 압력을 다시 설정하도록 했습니다.

검사가 시작되면 배관을 따라 흐름이 표시되고 현재 압력이 올라갑니다. 유지 단계가 끝나면 주입 압력과 최종 압력, 저하율을 판정과 함께 보여줍니다.

<a name="design"></a>

## ⚙️ 판정 방식과 관리자 모드

![모의 주입과 5초 유지 후 조작자의 압력 저하율 판정과 관리자의 지정 결과를 나누어 저장하는 과정](docs/images/inspection-flow.png)

조작자 모드에서는 [압력 저하율을 임의로 생성](src/Forms/Inspection/MainForm.cs#L631-L681)해 최종 압력을 계산합니다. 표시할 압력은 소수 첫째 자리까지 반올림하고, 합격 여부는 반올림 전 저하율로 결정합니다.

조작자 모드에서는 압력 저하율이 무작위로 결정돼 원하는 판정 결과를 바로 확인하기 어렵습니다. [관리자 모드](src/Forms/Inspection/MainForm.cs#L687-L734)에서는 검사 전에 합격과 불합격을 선택해 같은 조건에서 두 결과를 확인할 수 있도록 했습니다.

> 실제 배관에 연결하지 않고 화면에서 압력 변화를 모의합니다. 5초 유지와 저하율 5% 이하 합격은 이 시뮬레이터에만 적용한 조건입니다.

<a name="checks"></a>

## 🗂️ 검사 이력

관리자가 선택한 결과가 조작자 이력에 섞이지 않도록 [저장 파일과 조회 화면](src/Forms/Results/)을 나눴습니다. 아래는 두 모드에서 각각 확인한 [저장 기록](#result-format)의 예입니다.

| 모드 | 주입 압력 → 유지 후 압력 | 판정 | 저장 파일 |
| --- | --- | --- | --- |
| 조작자 | 6.0 → 5.9 kgf/cm² | 합격 | `Result.txt` |
| 관리자 | 8.0 → 7.3 kgf/cm² | 불합격 | `TestResult.txt` |

<a name="run"></a>

## 🚀 실행 방법

**빌드 환경** · Windows, .NET 6 SDK, Windows Forms

Visual Studio 2022에서 `PipePressureTest.sln`을 열어 빌드하고 실행합니다. 명령줄에서는 저장소 루트에서 `dotnet run`을 실행합니다.

빌드 결과를 다른 PC로 옮길 때는 출력 폴더 전체를 복사하고, 해당 PC에 Windows용 **.NET 6 Desktop Runtime**을 설치합니다.

검사 결과는 현재 작업 폴더의 `Result.txt`(조작자)와 `TestResult.txt`(관리자)에 저장됩니다. 이전 이력을 계속 조회하려면 쓰기 권한이 있는 같은 폴더에서 실행합니다.

로그인 화면에서 모드를 선택하면 해당 모드의 비밀번호가 화면에 표시됩니다.

| 모드 | 비밀번호 |
| --- | --- |
| Operator | `1234` |
| Administrator | `admin` |

> 로그인은 화면 모드를 나누는 용도이며 보안 인증 기능은 아닙니다.

<a name="result-format"></a>

### 🗂️ 결과 파일 형식

프로그램을 실행한 폴더에 검사 한 건을 한 줄로 저장합니다.

```text
검사 일시|장비|유체|라인|주입 압력|최종 압력|판정
2026-11-18 11:53:01|4EKGF915|CDA|B4|6.0 kgf/cm²|5.9 kgf/cm²|합격
```
