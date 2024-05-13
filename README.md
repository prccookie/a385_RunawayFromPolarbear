## 使い方

1. 画面右上の「・・・」から「Fork this repository」を選択してください
2. Workspaceが「GarhiSDGs」、プロジェクトが「SDGs」になっていることを確認したら、名前の欄にリポジトリ名を入れてください
   - リポジトリ名は a'プロジェクト番号3桁'_'ゲーム名を半角英数字(ハイフンで繋げる)'
   - 例：a102のゲーム名「めざせ！はるかなるおおぞら！」であるとする場合
     「a102_MezaseHarukanaruOzora」のようにしてください！
3. リポジトリをフォークボタンを押してください
4. フォークが完了したらクローンしてください
5. Unity v2021.3.6f1でクローンしたフォルダを開いて作業を開始してください

※項4までの流れが分からない方は以下の動画を見てください。

[https://www.youtube.com/watch?v=QutBGosO7oQ]()

---

## フォルダ構成 (要確認)

**基本的にフォルダ構成は以下の通りにしてください。**

❌️：削除NG<br>
⭕️：削除OK<br>
📁：必ずフォルダ作成

```
/template/Assets/
│　
├─ CommonClass - ⭕️使い回しが出来るプライバシーポリシーのボタンのプレハブがあります
│　　
├─ Editor - ❌️ビルド設定やその他設定に関するフォルダ
│　　　
├─ Plugins - ❌️
│　│　
│　├─ Android - ❌️AD_IDを削除する為のマニフェストファイルが入ってます
│　│　
│　└─ iOS - ❌️iOSで使用する広告関係プラグイン
│　　　　　　　　　
├─ Resources - ❌️
│　│　
│　├─ Todo - ❌️TodoListのフォルダ。消さないでください。
│　│
│　├─ AppIcons - 📁ゲームのアイコン画像保存場所
│　│　　　
│　└─ Images - 📁ゲームで使用する画像保存場所(Googleドライブから使う物だけ入れてください)
│　　　　　　　　　
├─ Scenes - 📁シーンファイルを入れるフォルダ。作業時にフォルダ作成してください。
│　　　　　
├─ Scripts - 📁スクリプトファイルを入れるフォルダ。作業時にフォルダ作成してください。
│　　　　　
├─ Sample_ReflekDot - ⭕️サンプルゲーム。動作確認が済んだら適宜削除してOKです。
│　　　　　
├─ TextMesh Pro - ⭕️TextMesh Proのフォルダ
│　　　　　
├─ UnityAds - ❌️UnityAdsのフォルダ。広告を導入するのに使用したりします。
│　　　　　
└─ YamlDotNet - ❌️
```

---

## その他リンク集等

* [【ルール厳守・必読】コーディングマニュアル&amp;チェックリスト](https://garhisdgs.sytes.net/boards/2/topics/14)
* [Sourcetreeの使用方法](https://drive.google.com/file/d/10C3awYksh9BkPtdYKzNXEZIKqqQKqD-A/view)

---

更新日時：令和6年5月13日(月)
