# Unity 2022 LTS 対応版

このブランチは、Unity 5.5.4f1 で作成されたプロジェクトを Unity 2022 LTS で動作するようにアップグレードしたものです。

## 🎯 主な変更点

### 1. パッケージの更新
- **UI パッケージを追加** (`com.unity.ugui`) - Text, Image などの UI コンポーネントに必要
- **非推奨パッケージを削除** - `com.unity.modules.accessibility`, `com.unity.modules.umbra` など

### 2. Standard Assets の削除
- Unity 2019以降で非推奨となった Standard Assets を削除
- プロジェクトでは実際に使用していなかったため、影響なし

### 3. 入力システムの改善
- `playercontroller.cs` を改善版に更新
- `GetAxisRaw()` を使用してより正確な入力処理
- エラーハンドリングとコメントを追加

## 🚀 セットアップ手順

### 必要なもの
- **Unity 2022.3 LTS** または **Unity 2023.2 以降**
- Git

### 1. リポジトリのクローン/プル

```bash
git clone https://github.com/YSumita/escape.git
cd escape
git checkout shrry2/migrate-unity
```

既存のリポジトリがある場合：
```bash
git fetch origin
git checkout shrry2/migrate-unity
git pull
```

### 2. Unity で開く

1. **Unity Hub** を起動
2. **「Add」** ボタンをクリック
3. クローンしたプロジェクトフォルダを選択
4. **Unity 2022.3 LTS** でプロジェクトを開く

### 3. 初回起動時の処理

Unity がプロジェクトを開く際、以下の処理が自動的に行われます：

1. **パッケージの解決**（1-3分程度）
2. **スクリプトのコンパイル**
3. **アセットのインポート**

**重要**: 初回起動時はパッケージのダウンロードに時間がかかる場合があります。

### 4. 動作確認

#### ステップ1: Console を確認
```
Window → General → Console
→ エラーが 0 件であることを確認
```

#### ステップ2: ゲームを起動
```
1. Assets/scenes/StartScene.unity を開く
2. Play ボタン (▶️) を押す
3. 名前を入力して "START" をクリック
4. ゲームが開始されます
```

#### ステップ3: 動作確認
```
- 矢印キー（↑↓←→）または WASD でプレイヤーが動く
- 敵（球体）が円形軌道を回っている
- 玉が発射される
- スコアが表示され、増加する
```

## 🎮 ゲームの遊び方

詳細は [HOW_TO_PLAY.md](HOW_TO_PLAY.md) を参照してください。

### 簡単な説明
- **目的**: 円形軌道を回る敵から発射される玉を避け、できるだけ長く生き延びる
- **操作**: 矢印キーまたは WASD でプレイヤー（回転する立方体）を移動
- **ルール**: 玉が床に当たると床が赤くなり、赤い床は落下する
- **スコア**: 赤い床が多いほどスコアが早く上がる（リスク vs リターン）

## ⚠️ トラブルシューティング

### Q: コンパイルエラーが出る
**A**: 以下を確認してください：
- Unity 2022.3 LTS 以上を使用しているか
- パッケージの解決が完了しているか（Console に "Packages resolved" のようなメッセージ）
- Unity を再起動してみる

### Q: Play ボタンを押しても何も表示されない
**A**: **StartScene.unity** から開始してください。Main.unity を直接開くと正しく動作しない場合があります。

詳細は [UNITY_EDITOR_CHECK.md](UNITY_EDITOR_CHECK.md) を参照してください。

### Q: Android SDK エラーが出る
**A**: 警告メッセージは無視して問題ありません。PC での実行には影響しません。Android ビルドが必要な場合は、Unity Hub から Android Build Support をインストールしてください。

### Q: NCMB SDK の警告が出る
**A**: ランキング機能に関する警告です。ゲームプレイには影響しません。後で最新の NCMB SDK に更新することで解決できます。

## 📚 詳細ドキュメント

- **[UPGRADE_GUIDE.md](UPGRADE_GUIDE.md)** - Unity アップグレードの詳細手順
- **[HOW_TO_PLAY.md](HOW_TO_PLAY.md)** - ゲームの詳細な遊び方
- **[UNITY_EDITOR_CHECK.md](UNITY_EDITOR_CHECK.md)** - Unity Editor でのトラブルシューティング
- **[CLAUDE.md](CLAUDE.md)** - プロジェクト構造とアーキテクチャ

## 🔄 元のバージョンに戻したい場合

```bash
git checkout master
```

## 📝 変更内容の詳細

### 変更されたファイル
- `Packages/manifest.json` - UIパッケージ追加、非推奨パッケージ削除
- `Assets/scripts/playercontroller.cs` - 改善版に更新
- `Assets/Standard Assets/` - 削除（非推奨のため）

### 追加されたファイル
- `README_UNITY_2022.md` - このファイル
- `UPGRADE_GUIDE.md` - アップグレード手順
- `HOW_TO_PLAY.md` - ゲームの遊び方
- `UNITY_EDITOR_CHECK.md` - トラブルシューティング

### バックアップファイル
- `Assets/scripts/playercontroller.cs.backup` - オリジナルのコード

## 🎯 動作環境

### 推奨環境
- **Unity**: 2022.3 LTS
- **OS**: Windows, macOS, Linux
- **メモリ**: 4GB 以上
- **ストレージ**: 500MB 以上の空き容量

### 動作確認済み
- ✅ Unity 2022.3 LTS (macOS)
- ⚠️ その他のバージョンは未確認（報告歓迎）

## 🤝 コントリビューション

問題を見つけた場合や改善提案がある場合は、Issue を作成してください。

## 📄 ライセンス

元のプロジェクトのライセンスに従います。

## 🙏 謝辞

元のゲームを作成された YSumita さんに感謝します。
