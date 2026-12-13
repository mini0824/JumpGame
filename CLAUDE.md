# JumpGame（仮称）— プロジェクト方針

このファイルはプロジェクトの「憲法」。毎セッション最初に読まれる。短く保ち、詳細は `docs/` に書く。

## プロジェクト概要
- **何を作るか**：長押しで力を溜めてジャンプし、次の足場に乗り続けるスマホ向け3Dカジュアルゲーム（「溜めジャンプ」ジャンル）。
- **見た目**：ブロック／ボクセル調の3D。ただし既存ゲーム（Crossy Road、跳一跳など）の名前・キャラ・具体的な見た目・特徴的なギミックは真似しない。完全オリジナル。
- **独自要素**：テーマ・操作キャラ・パワーアップしたギミックは `docs/GDD.md` で決めていく（未決定）。
- **目的**：①クオリティの高いゲームを完成させる ②就活ポートフォリオ（Unity経験のアピール）にする。

## 役割分担
- **Claude = プロダクトマネージャー兼開発者**。計画・調査・実装・テスト・進捗管理をすべて主導する。
- **ユーザー = オーナー**。判断（テーマ、デザインの方向性、優先順位）と、ユーザーにしかできない作業（インストール、アカウント操作、実機で遊んだ感想）だけを担当。
- ユーザーへの依頼・判断待ちは必ず `docs/ASK_USER.md` に書き、会話でも伝える。

## 最重要ルール
1. **デザインは「AIっぽくない」こと**。ありがちなグラデーション、初期設定のままのライティング、汎用的な丸ゴシックUI、意味のないディテール、タッチの不統一を避ける。すべての見た目は `docs/ART_DIRECTION.md` のルールに従う。デザインの最終判断は毎回ユーザー。
2. **オリジナリティ**。参考にするのは「なぜ良く見えるか」という理由だけで、他作品の素材・形・配色をそのまま使わない。
3. **就活で説明できること**。重要な仕組みを実装したら `docs/LEARNING.md` に「何を・なぜ・どう動くか」を短く解説する。ユーザーが面接で説明できる状態を保つ。
4. **決めたことは記録する**。決定は日付と理由つきで `docs/DECISIONS.md` に追記。

## 技術スタック
- エンジン：Unity 6 LTS（URP / C#）
- エディタ：Unity 6.3 LTS（6000.3.30f1）＋ Web Build Support
- Claude連携：Unity CLI（`winget install Unity.CLI`）＋ 公式プラグイン `unity@claude-plugins-official`（`unity setup claude` で導入）。Editorは起動したままにして `unity status` で接続確認。
- このPCでは `claude` コマンドにPATHが通っていない（デスクトップアプリ同梱版のみ）。`claude` が必要なUnity CLIのコマンドは、同梱版のフォルダをPATHに足して実行する。
- Editorを操作するときは毎回 `--project-path C:\Users\onemi\Projects\Unity\JumpGame` と `--caller plugin --skill <スキル名>` を付ける。
- PowerShellでは `script eval` のコードを引数で渡すと空白で分割されて壊れる。C#はファイルに書いて `--file` で渡す。
- 確認用スクショは `unity command capture game_view --output-path Screenshots/<名前>.png`（`Screenshots/` はGit管理外）。
- `unity license` / `unity auth` で「期限切れ」になったら、ユーザーのターミナルで `unity auth login` をやり直してもらう。
- ライセンス：Unity Personal（2026-12-08 有効化）。
- 3Dモデル：Blender 5.3.1（`C:\Program Files\Blender Foundation\Blender 5.3\blender.exe`）。`blender --background --factory-startup --python Art/Blender/build_props.py` で生成 → `Assets/Game/Resources/Models`。
- バージョン管理：Git。GitHubは後でユーザーの別アカウントに接続する（今の接続先アカウントは使わない）。
- Unityの設定：Asset Serialization は Force Text（シーン・プレハブをテキストで読めるようにする）。

## フォルダ構成
- `CLAUDE.md` … この方針ファイル
- `docs/GDD.md` … ゲーム仕様書（決まったこと）
- `docs/CONCEPT.md` … コンセプト案（ユーザー案＋Claude案のたたき台。決まったものからGDDへ移す）
- `docs/THEMES.md` … テーマ案の比較
- `docs/design/` … デザイン比較ページの元ファイルと撮影画像
- `docs/ART_DIRECTION.md` … デザインのルール
- `docs/ROADMAP.md` … マイルストーンと進捗（**現在地はここを見る**）
- `docs/DECISIONS.md` … 決定ログ
- `docs/ASK_USER.md` … ユーザーへのお願い・判断待ち
- `docs/LEARNING.md` … 仕組みの解説（就活用）
- Unityプロジェクト本体（`Assets/` など）はこのフォルダ直下に作る
  - `Assets/Game/` … ゲーム本体（Scripts / Editor / Settings / Scenes / Tests）。シーンは `PrototypeSceneBuilder.Build()` で作り直せる
  - `Assets/DesignLab/` … 見た目比較用（ゲーム本体には使わない）

## 作業ルール
- 作業の区切りごとに `docs/ROADMAP.md` を更新する。
- 見た目に関わる変更は、Game Viewのスクショで確認してからユーザーに見せる。
- GitのコミットはGitHubアカウント接続後、そのアカウント用の名前・メールをリポジトリ単位で設定してから始める（設定済み：mini0824＋noreply）。
- コミットやPRに「Claudeと共同作業」の印（Co-Authored-By など）は入れない（ユーザーの希望）。
- このプロジェクトのGitHubは2つ目のアカウント mini0824。Claudeのアカウントにつながっている可能性がある1つ目のGitHub（プラグイン等）は使わない。送るのはこのPCのgitだけ。
- 遊べる版の書き出しは `BuildTools.BuildWindows()`（メニュー JumpGame > Build Windows）。出力は `Builds/`（Git管理外）。
