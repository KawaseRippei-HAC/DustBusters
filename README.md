# ダストバスターズ

<img width="1376" height="768" alt="DustBusters_TitleLogo" src="https://github.com/user-attachments/assets/ff07f280-db79-44eb-91e7-d917e07223c2" />

## 制作時期とゲーム概要
2026/11/07,08 に開催されたカプコン様のインターン「CAPCOM Hackathon 2026」で制作した「2Dほこり掃いアクション」です。
ほうきを操作し、台の上のほこりをすべて掃い落としていくのを制限時間内の間繰り返していく、1人用アクションゲームです。

ただほうきで掃っているだけでは効率よくほこりを落とせません。何回も掃う必要がある重いほこりや周囲のほこりを一斉に飛ばす爆弾が出てくるので、どのほこりを優先的に落とすべきか、ほうきでほこりと爆弾を移動させてまとめて落とすなど「シンプルな操作でどう効率よく落とせるかという戦略性と一気に落とせたときの爽快感」を短いプレイの中に組み込みました。

## 📝テーマとゲームコンセプトと個人目標
- **テーマ**
  「スッキリ感」
- **ゲームコンセプト**
  「ほうきで盤面を一掃せよ！」
- **個人目標**
  「」

## 🎮ゲーム概要

| 項目 | 内容 |
| :--- | :--- |
| **ジャンル** | スマートフォン向けバランスアクション |
| **プレイ人数** | 1人 |
| **対応端末** | iPhone / iPad（iOS 15.0以降） |
| **画面** | 縦持ち |
| **開発環境** | Unity 6.3 LTS（6000.3.22f1） / C# |
| **主な技術** | URP、Input System、DOTween、iOSジャイロ・加速度センサー |
| **開発体制** | 3人チーム（プログラマー3人） |
| **自身の役割** | PG（タマゴの挙動・ジャイロ操作・難易度調整・ver管理）|

## 📷プレイ画面
**動画リンク:** [プレイ動画(Google Drive)](https://x.gd/BWg2x)

- プレイ画面の上のゲージを満たすと孵化(クリア)
- スイートスポットに乗っていると孵化ゲージが進む

<table>
  <tr>
    <td align="center">
      <b>タイトル画面</b><br>
      <img width="216" height="466" alt="Title" src="https://github.com/user-attachments/assets/a2b455e9-b361-4593-a07d-e412f39a5e75" />
    </td>
    <td align="center">
      <b>通常時</b><br>
      <img width="216" height="466" alt="PlayScreen" src="https://github.com/user-attachments/assets/440fac93-4c1f-4aa1-8e23-0bb98e2cf451" />
    </td>
  </tr>
  <tr>
    <td align="center">
      <b>スイートスポット時</b><br>
      <img width="216" height="466" alt="SweetSpot" src="https://github.com/user-attachments/assets/53cf73ab-45fb-4c9b-833d-6877b1944aeb" />
    </td>
    <td align="center">
      <b>クリア時リザルト</b><br>
      <img width="216" height="466" alt="Result_Clear" src="https://github.com/user-attachments/assets/fa67d52a-3304-4bbe-9ac5-e5e5f77a1806" />
    </td>
  </tr>
</table>

## 💻担当箇所 (ソースコード)
主にタマゴの物理挙動とジャイロセンサーを利用した入力制御、およびゲームの難易度管理を実装しました。

[Assets/Scripts/Input](https://github.com/KawaseRippei-HAC/Egg_Incubator/tree/main/Assets/Scripts/Input)
- **`Scripts/Input/EggController`**<br>
  タマゴの基本物理挙動および、時間経過や難易度に応じて内部から暴れる処理を制御するスクリプトです。速度や角速度に上限を設け、想定外の吹き飛びを防ぐ安全制御も実装しています。
- **`Scripts/Input/EggFallDetector`**<br>
  タマゴがフライパンの判定外に出た（落下した）ことを検知するスクリプトです。落下時にカメラを追従させる演出のトリガーとしても機能します。
- **`Scripts/Input/PanController`**<br>
  スマートフォンのジャイロセンサー入力を取得し、フライパン（台）の回転・傾きへと直感的に変換するスクリプトです。<br>
- **`Scripts/GamePlay/EggFallDetector`**<br>
  ゲームループ進行上における落下の判定を行い、ゲームオーバー（失敗）ステートへの移行を管理するスクリプトです。<br>
  https://github.com/KawaseRippei-HAC/Egg_Incubator/blob/main/Assets/Scripts/Gameplay/EggFallDetector.cs
- **`Scripts/GamePlay/DifficultyManager`**<br>
  時間経過に伴う力の強さや間隔など、タマゴや台のパラメータを管理・調整するスクリプトです。<br>
  https://github.com/KawaseRippei-HAC/Egg_Incubator/blob/main/Assets/Scripts/Gameplay/DifficultyManager.cs

## ✨アピールポイント・苦労した点

### アピールポイント
タマゴの挙動において、物理演算（Rigidbody）に完全に依存するのではなく、スクリプト制御（AddForce / AddTorque）を組み合わせることで、「予測不能すぎない範囲で暴れる」という制御された不規則さを実現しました。また、ジャイロ入力値に感度や最大傾斜角、補間を設けることで細かい手ブレを防ぎ、プレイヤーの操作が直感的にタマゴの反応に繋がる手触りの良い操作性を構築できた点が技術的なアピールポイントです。

さらに、タマゴの挙動や台のパラメータを細かく設定できるよう設計し、`DifficultyManager`を通じて時間経過による力の強さや間隔の変化を一元管理したことで、直感的かつ容易な難易度調整を実現しました。

### 苦労した点
- **ジャイロ機能の理解と実装**<br>
  スマートフォン向けゲームの開発が初めてであり、ジャイロ機能の実装に関する具体的なイメージを持てませんでした。そのため、事前の準備期間にUnityリファレンスなどの技術記事を調査し、技術検証を行ったことで、2日間の開発期間のうち初日で実装を完了できました。
- **タマゴの挙動調整と理不尽さの解消**<br>
  実装後のテストにおいて、タマゴの挙動が想定以上に激しくなり、プレイヤーの操作に関わらずタマゴが落下してしまう問題が発生しました。これに対し、タマゴが中心へ向かうよう微小な補正（`EggController`）を加えることで、一度の動きで盤外に落ちることを防ぎ、プレイヤーのジャイロ操作で十分に対応できるよう改善しました。
