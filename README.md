# tekla-json-builder Tekla JSON 驱动建模

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/zzb666888/tekla-json-builder?style=social)](https://github.com/zzb666888/tekla-json-builder/stargazers)
[![GitHub issues](https://img.shields.io/github/issues/zzb666888/tekla-json-builder)](https://github.com/zzb666888/tekla-json-builder/issues)

单文件 C# 脚手架：读取 JSON 构件定义，调用 Tekla Structures Open API 在当前打开的模型中批量插入钢柱 / 钢梁。兼容 Tekla Structures 19.1 / 2024。

## 功能
- JSON 描述每根构件：类型（COLUMN / BEAM）、名称、截面、材质、编号前缀、起终点坐标（mm）
- 自动定位 Tekla 程序集：先看环境变量 `TEKLA_BIN_DIR`，再看标准安装目录；非标准安装位置请设置 `TEKLA_BIN_DIR` 指向 Tekla 的 bin 目录
- 插入完成后提交模型变更，并输出成功 / 失败根数

## 用法
1. 用 Visual Studio 或 `csc` 编译 `TeklaJsonModelBuilder.cs`，引用 Tekla 安装目录下的 `Tekla.Structures.dll`、`Tekla.Structures.Geometry3d.dll`、`Tekla.Structures.Model.dll`，目标框架 .NET Framework。
2. 先打开 Tekla Structures 并打开目标模型（程序需连接到运行中的 Tekla）。
3. 准备 `model_data.json`（格式见源码注释示例），运行：
```bash
TeklaJsonModelBuilder.exe model_data.json
```
不带参数时默认读取程序同目录下的 `model_data.json`。

## 说明
- 本工具不包含 Tekla 软件本身，使用者需有合法的 Tekla Structures 授权。
- 坐标、截面、材质请按项目实际填写，插入前建议先在测试模型验证。

## 许可证
MIT，见 LICENSE。


## 反馈与贡献
- 试用中遇到问题：欢迎提 Issue，请附输入示例、期望结果和实际结果（注意打码客户/项目信息）。
- 想要新功能：提 Issue 说明使用场景；有代码改进欢迎 PR。
- 如果这个工具帮到了你，欢迎 Star 让更多同行看到。
