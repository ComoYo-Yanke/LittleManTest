# littleManTest

Godot 4.5（C#）练手工程：`Player`（Sprite2D）监听键盘与鼠标输入，目前为占位实现。

## 运行

用 Godot 4.5 **.NET 版**打开 `project.godot`，按 F5 运行。

## 结构

- `Player.cs`：挂载在 `main.tscn` 的 `Player` 节点上，重写 `_Ready` / `_Input`
- `littleManTest.csproj` / `littleManTest.sln`：C# 工程文件（构建产物 `bin/`、`obj/` 与 `.godot/` 不入库）
