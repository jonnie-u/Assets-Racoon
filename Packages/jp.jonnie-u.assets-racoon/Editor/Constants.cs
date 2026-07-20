namespace AssetsRacoon.Editor
{
    public static class Constants
    {
        public static readonly string ApplicationName = "Assets Racoon";

        // タイトル
        public static readonly string Title = "Initialize assets";

        // フォルダのパス
        public static readonly string FBXFolder = "Assets/FBX";
        public static readonly string MaterialsFolder = "Assets/Materials";

        public static readonly string TexturesFolder = "Assets/Textures";

        // エラーメッセージ
        public static readonly string ErrorTitle = "Error";

        // ボタンテキスト
        public static readonly string OK = "OK";
        public static readonly string ButtonCancel = "Cancel";
        public static readonly string ButtonNext = "Next";

        // ダイアログメッセージ
        public static readonly string ErrorInvalidFBXPath =
            "FBXファイルとテクスチャフォルダの両方を選択してください。";
        public static readonly string ErrorPathNotFound =
            "選択されたFBXファイルまたはテクスチャフォルダが見つかりません。もう一度選択してください。";

        // FBX上書き確認ダイアログ
        public static readonly string ConfirmTitle = "確認";
        public static readonly string ConfirmOverwriteFBX =
            "同じ名前のFBXが既に存在します。上書きしますか？\n{0}";
        public static readonly string ButtonOverwrite = "上書き";
        public static readonly string DialogCancel = "キャンセル";

        // シェーダー関連
        public static readonly string DefaultShaderName = "Standard";
        public static readonly string MainTexProperty = "_MainTex";

        // VRChat関連の命名規則
        public static readonly string VisemeBlendShapePrefix = "vrc.v_";
        public static readonly string PhysBoneRootPrefix = "pb_root_";
        public static readonly string PhysBonesContainerName = "PhysBones";

        // 警告・情報メッセージ
        public static readonly string WarnShaderNotFound =
            "選択されたシェーダーが見つかりませんでした。シェーダーの変更をスキップします。";
        public static readonly string WarnNoVRCSDK =
            "VRChat SDK (com.vrchat.avatars) が導入されていないため、アバターとPhysBoneの設定をスキップしました。";
        public static readonly string WarnNoVisemeBlendShapes =
            "vrc.v_ から始まるBlendShapeが見つからなかったため、LipSyncはDefaultのままにします。";
        public static readonly string InfoNoPhysBoneRoots =
            "pb_root_ から始まるボーンが見つからなかったため、PhysBoneの設定をスキップしました。";
    }
}
