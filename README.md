# Assets Racoon

## Japanese

### これはなに？

FBXのモデルをVRChat向けにセットアップします

以下の機能を実装しています

- FBXとテクスチャを `Assets/<アバター名>/FBX`・`Assets/<アバター名>/Textures` に展開する(アバター名はFBXファイル名から自動決定)
- マテリアルをFBXから読み取り `Assets/<アバター名>/Materials` に展開する
- FBXの設定をHumanoidに設定する
- FBXからライトとカメラをインポートしないようにする
- FBXの読み取りをできるようにする
- 任意のシェーダーをマテリアルに割り当てる
- 指定したボーンにPhysBoneを設定する
