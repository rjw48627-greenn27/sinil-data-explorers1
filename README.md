# Windows 학교 업무 도구

이 대화에서 제작한 두 가지 Windows 데스크톱 앱의 C# 소스입니다.

- **TodayMemo**: 할 일 추가, 완료 체크, 시간 알림, 항상 위, 자동 저장.
- **DraftApp**: 규칙 기반 학교 공문서 초안 생성, 형식 점검, 복사, 저장 및 틀 관리, 관련 공문 추출.

## 빌드 (Windows PowerShell)

저장소 루트에서 아래 명령을 실행하세요. .NET Framework 4.x가 필요합니다.

```powershell
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /codepage:65001 /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:TodayMemo\TodayMemo.exe TodayMemo\TodayMemo.cs
& $csc /nologo /codepage:65001 /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:DraftApp\ShinilDraft.exe DraftApp\ShinilDraft.cs
```

생성된 EXE를 실행하면 됩니다. 공문서 앱의 GPT·Gemini·Claude 연동은 아직 구현되지 않았습니다. 실제 공문 및 개인 업무 데이터, API 키는 이 저장소에 포함하지 않습니다.
