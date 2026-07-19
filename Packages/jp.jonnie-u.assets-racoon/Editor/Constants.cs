public static class Constants
{
    public static readonly string ApplicationName = "Assets Racoon";

    // タイトル
    public static readonly string Title = "Initialize assets";

    // フォルダのパス
    public static readonly string FBXFolder = "Assets/FBX/";
    public static readonly string MaterialsFolder = "Assets/Materials/";

    public static readonly string TexturesFolder = "Assets/Textures/";

    // エラーメッセージ
    public static readonly string ErrorTitle = "Error";
    public static readonly string ErrorNoFBXPath = "FBXファイルを選択してください。";

    // ボタンテキスト
    public static readonly string OK = "OK";
    public static readonly string ButtonSelectFBX = "FBXを選択";
    public static readonly string ButtonCancel = "Cancel";
    public static readonly string ButtonNext = "Next";

    // ダイアログメッセージ
    public static readonly string ErrorInvalidFBXPath =
        "Please select both FBX file and Texture folder.";
    public static readonly string ErrorMaterialExtraction = "マテリアルの抽出に失敗しました。";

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
