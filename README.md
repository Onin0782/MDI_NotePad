<div align="center">

# 🖥️ MDI 메모장 프로그램

**C#과 Windows Forms을 활용한 프로그래밍 과제입니다.**  

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

---
  
## 📌 프로젝트 소개
  
| 항목 | 내용 |
| :---: | --- |
| **📖 과목** | 프로그래밍실습 |
| **📝 과제명** | MDI 메모장 프로그램 |
| **💻 Language** | C# |
| **🧩 Framework** | .NET / Windows Forms |
| **🛠 IDE** | Visual Studio |
| **📅 제작 기간** | 2026.06 ~ 2026.06 |

<br>

  
## ✨ 주요 기능

### 01. ⏱️ 실시간 처리
 `Thread`를 이용한 별도의 작업 처리<br>
 일정 시간마다 데이터 갱신<br>
 프로그램 실행 중 지속적인 UI 업데이트<br>

### 02. 🖥️ UI 구성
 WinForms Control을 활용한 화면 구성<br>
 사용자에게 필요한 정보를 직관적으로 표시<br>
 프로그램 상태에 따른 화면 변경<br>

### 03. ⚙️ 이벤트 처리
 버튼 및 컨트롤 이벤트 구현<br>

---

## 🛠 개발 환경

<div align="center">

| Category | Environment |
| :---: | :---: |
| **Language** | `C#` |
| **Framework** | `.NET / WinForms` |
| **IDE** | `Visual Studio` |
| **Version Control** | `Git / GitHub` |
| **OS** | `Windows` |

</div>

---

## 🎯 중점적으로 생각한 것

이번 과제를 구현하면서 다음 부분을 중점적으로 생각했습니다.

### `01` 수업에서 배운 방식 활용

단순히 기능을 구현하는 것보다  
**수업에서 배운 개념과 코드 구조를 최대한 활용하는 것**을 우선했습니다.

### `02` 코드의 가독성

변수와 메서드의 역할을 구분하고  
나중에 코드를 다시 확인했을 때도 쉽게 이해할 수 있도록 작성했습니다.

### `03` 안정적인 UI 처리

백그라운드 작업에서 WinForms UI를 직접 변경하지 않고  
필요한 경우 `BeginInvoke()` 등을 이용하여 UI Thread에서 처리하도록 구현했습니다.

---

## 🤖 AI 활용

이번 과제를 진행하면서 AI를 **보조 도구**로 활용했습니다.

| 활용 분야 | 활용 내용 |
| :---: | --- |
| 🔍 **오류 분석** | 발생한 오류의 원인 파악 |
| 💡 **개념 이해** | 이해가 부족한 C# / WinForms 개념 질문 |
| 🧹 **코드 검토** | 작성한 코드의 문제점 및 개선 방향 확인 |
| 📚 **README 작성** | 프로젝트 설명 및 문서 구조 정리 |

> **AI가 생성한 내용을 그대로 사용하는 것보다, 수업에서 배운 내용을 기준으로 코드를 이해하고 직접 수정하여 적용하는 것을 중요하게 생각했습니다.**
</div>
---

## 💻 핵심 구현

### Thread 생성 및 실행

```csharp
Thread th = null;
bool th_go = false;

private void Form1_Load(object sender, EventArgs e)
{
    th = new Thread(new ThreadStart(Th_Work));
    th.IsBackground = true;
    th.Start();
}
```

프로그램이 실행될 때 새로운 `Thread`를 생성하고  
백그라운드에서 작업할 수 있도록 설정했습니다.

<br>

### UI Thread 접근

```csharp
this.BeginInvoke(new Action(() =>
{
    label1.Text = DateTime.Now.ToLongTimeString();
}));
```

WinForms의 UI Control은 생성된 UI Thread에서 접근해야 하기 때문에  
`BeginInvoke()`를 이용하여 안전하게 `Label`의 내용을 변경하도록 구현했습니다.

---

## 🧩 문제점 & 해결 과정

### ❌ Problem

Thread 내부에서 다음과 같이 UI Control을 직접 변경하려고 했습니다.

```csharp
label1.Text = DateTime.Now.ToLongTimeString();
```

Thread와 UI가 서로 다른 Thread에서 실행되기 때문에  
UI 접근 과정에서 문제가 발생할 수 있었습니다.

### ✅ Solution

```csharp
this.BeginInvoke(new Action(() =>
{
    label1.Text = DateTime.Now.ToLongTimeString();
}));
```

`BeginInvoke()`를 사용하여 UI 변경 작업을 UI Thread에서 실행하도록 수정했습니다.

### 💡 Result

이를 통해 **Thread를 사용하면서도 UI를 정상적으로 업데이트할 수 있도록 구현했습니다.**

---
