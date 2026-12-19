# NanaZip 智能解压

一个轻量的 Windows 包装器，用外部程序调用 NanaZip 的 **提取到当前位置（智能）** 功能。

它适合注册为 `%1` 文件处理器，也适合任何能把文件路径作为第一个参数传入的启动器。

同时提供安装界面，把 `ico/` 中的压缩格式图标和双击打开行为真实关联到对应扩展名，双击压缩包即可直接解压。

## 实现原理

NanaZip 的智能解压由 Shell 扩展提供。点击资源管理器菜单中的 **提取到当前位置（智能）** 时，NanaZip 实际会以 GUI 程序启动，参数等价于：

```text
NanaZipG.exe x -sps -o"压缩包所在目录" "压缩包路径"
```

`SmartExtract.exe`（C# 版）做了同样的三件事：

1. 读取第一个命令行参数中的压缩包路径。
2. 使用压缩包所在目录作为输出目录。
3. 启动 `NanaZipG.exe`，参数为 `x -sps -o...`，从而显示 NanaZip 正常的图形化解压进度窗口。

其中 `-sps` 是智能解压开关。必须使用 GUI 版 `NanaZipG.exe`，使用控制台版不会出现同样的图形进度窗口。

## 运行要求

- Windows
- .NET 10 桌面运行时（本机有 .NET 10 SDK 即可）
- 已安装 NanaZip
- 系统中可以找到 `NanaZipG.exe` 命令别名或可执行文件

包装器会依次检查以下位置：

```text
%LOCALAPPDATA%\Microsoft\WindowsApps\NanaZipG.exe
%APPDATA%\Microsoft\WindowsApps\NanaZipG.exe
%ProgramFiles%\NanaZip\NanaZipG.exe
%ProgramFiles%\NanaZip\NanaZip.Universal.Windows.exe
%ProgramFiles(x86)%\NanaZip\NanaZipG.exe
%ProgramFiles(x86)%\NanaZip\NanaZip.Universal.Windows.exe
```

## 下载

请从最新 GitHub Release 下载 `SmartExtract.exe`：

```text
https://github.com/Kano-u/nanazip-smart-extract/releases/latest
```

编译产物作为 Release 附件发布，不提交到源码仓库。

## 用法

### 安装图标与双击关联

不带参数运行（或双击 `SmartExtract.exe`）会打开安装窗口：

```cmd
SmartExtract.exe
```

窗口会显示 NanaZip 查找结果、当前程序路径、各扩展名的关联与图标状态，并提供：

- **安装/修复关联**：把 `ico/` 中的图标释放到 `%LOCALAPPDATA%\NanaZipSmartExtract\ico\`，
  在 `HKCU\Software\Classes` 下为每种格式注册独立 ProgID（`DefaultIcon` 指向对应 `.ico`，
  `shell\open\command` 指向 `"SmartExtract.exe" "%1"`），并设为该扩展名的默认处理程序。
  安装前的原有关联会备份到 `%LOCALAPPDATA%\NanaZipSmartExtract\backup.json`。
- **卸载关联**：删除上述 ProgID 并还原安装前的 `.ext` 默认关联。

支持的扩展名：

```text
.001 .7z .alz .bz2 .cab .egg .gz .iso .lha .lzh .rar .tar .tbz .tbz2 .tgz .xz .zip .zipx
```

`ico/` 中的图标会编译进程序资源，安装时自动释放，不依赖 exe 所在目录。

也可以无界面调用：

```cmd
SmartExtract.exe --install
SmartExtract.exe --uninstall
```

> 注意：若某个扩展名已被系统 `UserChoice` 锁定（Windows 不允许程序直接修改），
> 安装窗口会给出提示，此时请在资源管理器的 **打开方式** 中手动选择一次 `SmartExtract.exe`。

### 解压压缩包

把压缩包路径作为第一个参数运行：

```cmd
SmartExtract.exe "D:\Downloads\example.7z"
```

路径包含空格时同样使用引号：

```cmd
SmartExtract.exe "D:\My Downloads\CapsWriter-Offline.7z"
```

程序会把压缩包解压到它所在目录。输出遵循 NanaZip 的智能解压规则：

- 压缩包只有一个顶层项目时，直接解压该项目。
- 压缩包有多个顶层项目时，自动创建以压缩包名称命名的文件夹。

解压期间会打开 NanaZip 图形化进度窗口。

退出码与原 AutoHotkey 版本一致：`0` 成功，`2` 参数为空，`3` 找不到 NanaZip GUI。

## 构建

C# 版源码为 `SmartExtract.csproj`、`Program.cs`、`NanaZip.cs`、`Association.cs`、`InstallForm.cs`，基于 .NET 10 WinForms。

```cmd
dotnet publish -c Release
```

编译产物默认位于 `bin\Release\net10.0-windows\publish\`。框架依赖发布，需要目标机器安装 .NET 10 桌面运行时。
把生成的 `SmartExtract.exe` 作为 GitHub Release 附件上传。

旧的 AutoHotkey 实现 `SmartExtract.ahk` 仍保留在仓库中作为参考，可用 `Ahk2Exe` 编译：

```cmd
Ahk2Exe.exe /in "SmartExtract.ahk" /out "SmartExtract.exe" /base "AutoHotkey64.exe"
```

## 说明

本项目不包含 NanaZip 源码，只依赖本机安装的 NanaZip GUI 程序，并使用其公开的命令行参数。
