using UnityEngine;

// 一つのステージ自身を管理するクラス
public class Stage : MonoBehaviour
{
    // ステージの中心位置
    private Vector3 stageCenter = Vector3.zero;

    // ステージの半径
    private float stageRadius = 10.0f;

    // ステージの半径を取得できるようにする読み取り専用
    public float StageRadius => stageRadius;

    // ステージの中心位置を取得できる読み取り専用
    public Vector3 StageCenter => stageCenter;

}
