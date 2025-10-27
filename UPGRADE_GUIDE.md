# Unity 5.5.4f1 から Unity 2022/2023/Unity 6 へのアップグレードガイド

## ⚠️ アップグレード前の準備

### 1. バックアップ
```bash
# プロジェクト全体をバックアップ
cp -r escape escape_backup_$(date +%Y%m%d)
```

### 2. Git でコミット
現在の状態をコミットしておくことを強く推奨します。

## 🎯 推奨バージョン

- **Unity 2022.3 LTS** (Long Term Support) - 最も安定
- **Unity 6.0 LTS** - 最新で長期サポート付き

## 📝 アップグレード手順

### Phase 1: Unity プロジェクトの基本アップグレード

1. **Unity Hub のインストール**
   - https://unity.com/download から最新の Unity Hub をインストール

2. **Unity エディタのインストール**
   - Unity Hub から Unity 2022.3 LTS をインストール
   - Android Build Support モジュールを含める

3. **プロジェクトを開く**
   - Unity Hub で「Add」→ プロジェクトフォルダを選択
   - Unity 2022.3 LTS で開く
   - 自動アップグレードのダイアログが表示されるので「Continue」

### Phase 2: Standard Assets の対応

**問題**: Unity Standard Assets は非推奨になっています。

**このプロジェクトで使用している Standard Assets**:
- `Assets/Standard Assets/CrossPlatformInput/` - モバイル入力用
- `Assets/Standard Assets/Effects/ImageEffects/` - 画面エフェクト

**対応方法**:

#### Option A: Standard Assets を残したまま使用（簡単）
現状のコードは Standard Assets に依存していますが、Unity 2022 でもまだ動作する可能性があります。
エラーが出たら次の Option B を試してください。

#### Option B: 入力システムを新しい Input System に移行（推奨）

**✅ コード移行は完了しています！**

以下のファイルが準備されています：

1. **playercontroller_new.cs** - 新しい Input System 版（推奨）
2. **playercontroller_legacy.cs** - 改善された旧 Input Manager 版（フォールバック用）
3. **PlayerInputActions.inputactions** - Input Actions 定義ファイル
4. **playercontroller.cs.backup** - オリジナルのバックアップ

**移行手順**:

```bash
# 1. 古いファイルを削除（既にバックアップ済み）
rm Assets/scripts/playercontroller.cs

# 2. 新しいファイルをリネーム
mv Assets/scripts/playercontroller_new.cs Assets/scripts/playercontroller.cs
```

または、手動で Unity Editor から：
1. `playercontroller.cs` を削除
2. `playercontroller_new.cs` を `playercontroller.cs` にリネーム

**詳細な手順は `INPUT_SYSTEM_MIGRATION.md` を参照してください**

#### Option C: CrossPlatformInput だけ残す
画像エフェクトは削除し、CrossPlatformInput のみ保持する方法もあります。

### Phase 3: NCMB SDK の更新

**問題**: 古い NCMB SDK が Unity 2022+ で動作しない可能性があります。

**対応方法**:

1. **最新の NCMB SDK をダウンロード**
   ```bash
   # 現在の NCMB SDK を削除
   rm -rf Assets/Assets/NCMB/

   # 最新版を GitHub からダウンロード
   # https://github.com/NIFCLOUD-mbaas/ncmb_unity/releases
   ```

2. **NCMBSettings の再設定**
   - Unity エディタで `NCMBSettings` オブジェクトを見つける
   - Application Key と Client Key を再入力

3. **プッシュ通知プラグインの分離**
   - NCMB v5.0.0 以降、プッシュ通知は別プラグインになっています
   - このプロジェクトでプッシュ通知を使っている場合は追加インストールが必要
   - https://github.com/NIFCLOUD-mbaas/ncmb_unity_push_plugin

### Phase 4: スクリプトの修正

#### 4.1 SceneManager の名前空間
Unity 5.3 以降、SceneManager は `UnityEngine.SceneManagement` に移動しました。
```csharp
// すでに正しく使用されています
using UnityEngine.SceneManagement;
SceneManager.LoadScene("Main");
```

#### 4.2 GUIText / GUITexture の廃止
もし使用している場合は UI.Text に置き換え（このプロジェクトでは問題なし）

#### 4.3 WWW クラスの非推奨
もし NCMB SDK 内部で使用している場合、UnityWebRequest に置き換える必要があります。

### Phase 5: レンダリングパイプライン

Unity 2022+ ではレンダリングパイプラインが変更されています。

**現状**: Built-in Render Pipeline を使用（Unity 5 のデフォルト）

**選択肢**:
1. **Built-in Render Pipeline を継続** - 簡単だが古い
2. **URP (Universal Render Pipeline) に移行** - 推奨だが作業が必要

Built-in Pipeline で続ける場合は特に変更不要です。

### Phase 6: Android ビルド設定

#### 6.1 キーストアの確認
```
user.keystore が含まれています。
このファイルは安全に保管し、公開リポジトリにプッシュしないでください。
```

#### 6.2 Android SDK/NDK の更新
- Unity 2022+ は新しい Android SDK/NDK バージョンを要求します
- Unity Hub から自動的にインストールされます

#### 6.3 Gradle の更新
- Unity 2022+ は Gradle 7.x 以降を使用
- 自動的に処理されますが、カスタム Gradle 設定がある場合は確認が必要

### Phase 7: テストとデバッグ

1. **エディタでの動作確認**
   - StartScene を開いて Play ボタンを押す
   - すべてのシーン遷移をテスト

2. **エラーの確認**
   - Console ウィンドウでエラーや警告を確認
   - 特に NCMB SDK 関連のエラーに注意

3. **Android ビルド**
   - File → Build Settings → Android → Switch Platform
   - Player Settings で API Level を確認（最低 Android 5.1 / API Level 22 以上）
   - Build して実機でテスト

## 🔧 よくある問題と解決方法

### エラー: "Cannot resolve symbol 'CrossPlatformInputManager'"
→ Standard Assets の CrossPlatformInput が見つからない
→ 解決: Unity 2019.x で Standard Assets を再インポートするか、Input System に移行

### エラー: "NCMBSettings not found"
→ NCMB SDK の初期化に失敗
→ 解決: NCMBSettings オブジェクトを確認し、SDK を再インポート

### エラー: "Obsolete API used"
→ 古い API を使用している
→ 解決: 警告メッセージに従って新しい API に置き換え

### ビルドエラー: "Android SDK/NDK not found"
→ Android ツールチェーンが見つからない
→ 解決: Unity Hub → Installs → Unity バージョンの歯車 → Add Modules → Android Build Support

## 📚 参考リンク

- Unity 公式アップグレードガイド: https://docs.unity3d.com/Manual/UpgradeGuides.html
- NCMB Unity SDK: https://github.com/NIFCLOUD-mbaas/ncmb_unity
- Unity Starter Assets: https://assetstore.unity.com/packages/essentials/starter-assets-thirdperson-updates-in-new-charactercontroller-pa-196526

## ⏱️ 推定作業時間

- **最小限の対応**（Standard Assets そのまま、NCMB SDK 更新のみ）: 2-4時間
- **完全な移行**（Input System 移行、URP 移行）: 1-2日
- **テストとデバッグ**: 追加で 0.5-1日

## 💡 推奨アプローチ

1. まず Unity 2022.3 LTS で開いてみる
2. エラーが少なければそのまま修正
3. エラーが多ければ段階的に：
   - Unity 2018.4 LTS → Unity 2019.4 LTS → Unity 2021.3 LTS → Unity 2022.3 LTS
   - 各ステップでビルドして動作確認
