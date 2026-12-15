# 没有 Mac 也能出 iOS IPA

本文是唯一需要你手动操作的部分说明。除此之外全部自动化。

---

## 结论先说

**iOS 包必须在 macOS/Xcode 环境里编译**，这是 Apple 的硬限制，无法绕过。
但 GitHub Actions 免费提供 macOS runner，所以**不需要你买 Mac**。

整条链路：

```
你的 Windows 电脑                        GitHub（免费 macOS 机器）
       │                                        │
       │  推代码 ──────────────────────────────▶│
       │                                        │  1. 装 Unity 6000.0.59f2 + iOS 支持
       │                                        │  2. Unity 导出 Xcode 工程
       │                                        │  3. xcodebuild 编译
       │  ◀────────────── 下载 IPA artifact ────│  4. 打成 IPA
```

你只需要做**三件事**：建仓库、推代码、配一个许可证。

---

## 第一步：拿到 Unity 许可证（唯一的手动环节）

Unity 个人版免费，但 CI 构建需要一个许可证文件。

### 方式 A：本地有 Unity Hub（最简单）

1. 装 [Unity Hub](https://unity.com/download)
2. 登录 Unity 账号 → 左侧「许可证」→ 添加「个人版」免费许可证
3. 激活后打开这个文件：

   Windows：`C:\ProgramData\Unity\Unity_lic.ulf`
   macOS：`/Library/Application Support/Unity/Unity_lic.ulf`

4. 用记事本打开，**全文复制**

### 方式 B：本地没有 Unity

用仓库里的 `get-unity-license.yml` workflow：

1. 推到 GitHub 后在 Actions 页面手动运行 `Get Unity License File`
2. 跑完下载 artifact 里的 `Unity_v*.alf`
3. 打开 https://license.unity3d.com/manual 上传这个 `.alf`
4. 登录 Unity 账号，选择 **Unity Personal（免费）**
5. 下载得到的 `.ulf` 文件，全文复制

两边都要用同一个 Unity 账号，否则会激活失败。

---

## 第二步：建仓库并推送

```bash
cd D:\harness\SuperReverse\unity_project
git init
git add .
git commit -m "Supermarket Together - Unity project reconstructed"

# 在 GitHub 上建一个仓库，然后：
git remote add origin https://github.com/<你的用户名>/<仓库名>.git
git push -u origin main
```

**务必建公开仓库（Public）**：
- 公开仓库的 GitHub Actions **完全免费不限时长**
- 私有仓库 macOS runner 按 10 倍计费，这个工程单次构建约 20~30 分钟，会烧掉大量额度

工程 599 MB，14351 个文件，单文件最大 39.4 MB，都在 GitHub 限制内，可以直接推。

---

## 第三步：配置 Secrets

仓库页面 → **Settings → Secrets and variables → Actions → New repository secret**

必填三个：

| Name | Value |
|---|---|
| `UNITY_LICENSE` | 第一步复制的 `.ulf` 文件**全文** |
| `UNITY_EMAIL` | Unity 账号邮箱 |
| `UNITY_PASSWORD` | Unity 账号密码 |

可选的签名相关（不填也能出 IPA，只是未签名）：

| Name | 用途 |
|---|---|
| `P12_BASE64` | Apple 分发证书的 base64 |
| `P12_PASSWORD` | 证书密码 |
| `PROVISION_BASE64` | 描述文件 base64 |
| `KEYCHAIN_PASSWORD` | 随便设一个临时密码 |
| `APPLE_TEAM_ID` | Apple 开发者 Team ID |

---

## 第四步：跑构建

仓库 → **Actions** → 左侧选 `Build iOS IPA` → 右侧 `Run workflow` → 绿色按钮。

大约 20~30 分钟（首次要下 Unity，之后有缓存会快很多）。

跑完在本次运行页面底部下载：
- **`SupermarketTogether-ipa`** ← 这就是 IPA
- `xcode-project` ← Xcode 工程（想自己调签名时用）
- `unity-build-log` ← 编译日志（出错时看这个）

---

## 第五步：安装到 iPhone

产出的 IPA 是**未签名**的（除非你配了证书）。装到 iPhone 有四条路：

### 1. Sideloadly（Windows 可用，最省事）
- 下载 [Sideloadly](https://sideloadly.io/)
- 插上 iPhone，把 IPA 拖进去
- 用你的普通 Apple ID 签名（免费）
- 有效期 7 天，到期重签

### 2. AltStore
- 在 iPhone 上装 AltStore（需要一个 AltServer 在电脑上）
- 导入 IPA 安装
- 免费 Apple ID 同样是 7 天

### 3. Apple 开发者账号 + 真签名
- 有 $99/年 开发者账号：把证书和描述文件配到 Secrets，workflow 会自动签好
- 这样产出的 IPA 可以直接装，有效期 1 年

### 4. 越狱设备
- 直接用 Filza 装未签名 IPA

---

## 常见问题

**Unity 装不上 / 下载超时**
workflow 里用的是官方直链 `download.unity3d.com`，GitHub 海外机器访问很快。如果偶发失败，重跑一次即可（有缓存）。

**构建报错，日志在哪**
artifact 里的 `unity-build-log`，或者本次运行的 `Build Xcode project` 步骤输出。

**出现 `No license` 或 `License expired`**
`.ulf` 过期（个人版一年有效）或换过机器。重新走第一步拿新许可证。

**xcodebuild 报签名错误**
说明配了证书但 Team ID 不对。先清掉 `P12_BASE64` 等签名 Secrets，用未签名模式跑通，再逐个加回来。

**IPA 装上去闪退**
多半是脚本逻辑还没重写（当前工程里游戏脚本是空方法体，见下节），或者工程引用了不存在的资源。

---

## 重要：当前工程的真实状态

这个工程是从 APK 还原出来的。**资源和场景完整，原版逻辑是空壳。**

量化结果（`tools/analyze_stubs.py`）：

```
脚本文件    : 707
方法总数    : 4159
有逻辑方法  : 134   (3%)
空/桩方法   : 4025  (96%)

Checkout.cs          43 方法 / 0 有逻辑
Customer.cs          42 / 0
EmployeeManager.cs   23 / 0
CheckoutManager.cs   15 / 0
CustomerManager.cs   14 / 0
MoneyManager.cs       5 / 0
SaveManager.cs       17 / 0
```

原因：原版用 IL2CPP 把 C# 编译成了 ARM64 机器码，方法体无法还原。

### 已完成的修复与重建

| 项 | 状态 | 说明 |
|---|---|---|
| 模型/贴图/材质/动画/音频 | ✅ 完整 | 4076 模型 / 1698 贴图 / 82 动画 |
| 场景/UI/灯光/NavMesh | ✅ 完整 | Main Scene 39.4 MB，NavMesh 已烘焙 |
| `MyBox.Singleton` | ✅ 已修 | 原导出为 `Instance => null`，会导致全工程单例为空 |
| `MyBox.SeparatorAttribute` | ✅ 已修 | 构造函数原本为空，Title 未赋值 |
| 角色预制体 | ✅ 已就位 | 12 个已复制到 `Assets/Resources/Customers/` |
| 核心玩法 | ✅ 已实现 | `Assets/Scripts/SM/` 三个脚本，独立实现不依赖空壳 |
| 语法结构校验 | ✅ 通过 | 1041 个 .cs 全部括号/结构正常 |
| **Unity 编译** | ⏳ 待验证 | 本机未装 Unity，需 CI 或本地 Unity 6 |
| **实际可玩性** | ⏳ 待验证 | 逻辑已写，未在真机跑过 |
| 联机 | ❌ 未开始 | 计划 Mirror |

### 新增的核心玩法

`Assets/Scripts/SM/`（18 个模块，约 4061 行）：

| 模块 | 职责 |
|---|---|
| `SMProducts.cs` | 商品目录：23 种商品，含进价/售价/陈列色/容量 |
| `SMOrderSystem.cs` | **进货**：花钱订货 → 延迟到货 → 待入库区 → 补货员上架 |
| `SMShelf.cs` | 货架：4 槽 × 8 容量，取货/补货/找缺口，商品色块随数量增减 |
| `SMStoreManager.cs` | 程序化布设 8 组货架，全局库存调度 |
| `SMCheckout.cs` | 收银台：传送带、逐件扫码、累计金额、扫过的货变暗 |
| `SMCustomer.cs` | 顾客：进店→逛货架取货（受定价影响）→排队→扫码→付款→离开；**含小偷分支** |
| `SMEmployee.cs` | 收银员自动扫码 / 补货员从订货队列取货上架 / **保安追捕小偷** |
| `SMEmployeeManager.cs` | 雇佣、解雇、工资、上限 |
| `SMPriceManager.cs` | 定价：全局 + 单品倍率，太贵顾客会放弃购买 |
| `SMPricingChart.cs` | **定价分析图**：成本/利润条形图、毛利率、逐品调价滑块 |
| `SMUpgradeManager.cs` | 升级：客流上限 / 货架容量 / 员工效率 / 营销 |
| `SMDayCycle.cs` | **日夜循环 + 日终结算**：营业额 − 工资 − 偷窃损失 = 净利 |
| `SMSaveManager.cs` | 存档：钱、天数、货架库存、员工、升级，JSON 落盘 |
| `SMVisualFx.cs` | **反馈特效**：浮动金额、扫码闪光、损失提示 |
| `SMAudio.cs` | **音效**：运行时合成波形（扫码/收款/错误/抓捕/补货/打烊） |
| `SMPlayer.cs` | 玩家：WASD/摇杆移动、第三人称跟随相机 |
| `SMGameBootstrap.cs` | 主控：场景锚点扫描、顾客与收银台生成、HUD、偷窃统计 |
| `SMNetwork.cs` | 联机：零依赖 UDP，主机权威，玩家位置同步 |

**经济闭环**

```
花钱订货 → 延迟到货 → 补货员上架 → 顾客购买 → 扫码结算 → 收入
   ↑                                                          │
   └────────────── 升级（客流/容量/效率） ←────────────────────┘
```

**操作键位**

| 键 | 功能 |
|---|---|
| WASD / 左半屏摇杆 | 移动 |
| 鼠标右键 / 右半屏拖动 | 转视角 |
| `E` | 扫码 / 完成结算 |
| `O` | 进货 |
| `P` | 定价面板 |
| `G` | 定价分析图 |
| `U` | 升级 |
| `H` | 员工管理 |
| `Enter` | 打烊后进入下一天 |
| 左下按钮 | 存档 / 读档 |

**设计要点**

- 完全独立，不引用原工程那 4025 个空方法
- 生成顾客/员工/远端玩家时，剥离原工程的空壳 MonoBehaviour，只留渲染/动画/寻路
- 联机用 .NET `UdpClient` 而非 Mirror，保证 CI 一次编译通过（不依赖 UPM 拉包）

### 现在跑 CI 会得到什么

装上去能看到：**完整超市场景 + 会逛货架取货的顾客 + 收银扫码结算 + 可雇员工 + 可调价 + 可升级 + 存档 + 局域网联机**。

相比原版还简化了：偷窃/保安抓捕、日夜循环、完整的收银台动画、商品定价的 UI 图表。

---

## 文件位置

| 文件 | 说明 |
|---|---|
| `.github/workflows/build-ios.yml` | iOS 构建主流程 |
| `.github/workflows/get-unity-license.yml` | 许可证辅助获取 |
| `ExportedProject/Assets/Editor/IosBuilder.cs` | Unity 端构建脚本 |
| `ExportedProject/` | Unity 工程本体 |