using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace HangulLearn
{
    // 자모 타일의 잡기와 옆면 결합을 확인하는 실습 장면.
    public class TileWordLesson : MonoBehaviour
    {
        const float TableTop = 0.8f; // HangulLearnSceneBuilder가 만드는 책상 윗면 높이

        [SerializeField] string word = "꽃";
        [SerializeField] bool pickRandomWord = true; // true면 WordTable에서 한 단어를 고른다
        [SerializeField] TMP_FontAsset font;
        [SerializeField] GameObject tileModels; // Blender에서 내보낸 jamo_tiles.fbx (타일 이름: "Tile • 자모")
        [SerializeField] float tileSize = 0.1f;
        [SerializeField] float spacing = 0.2f;
        [SerializeField] float shelfRowZ = 0.7f;

        readonly List<TileGrabInteractable> tiles = new List<TileGrabInteractable>();
        TextMeshPro feedback;

        void OnEnable()
        {
            TileGrabInteractable.Merged += ShowMerged;
        }

        void OnDisable()
        {
            TileGrabInteractable.Merged -= ShowMerged;
        }

        void ShowMerged(string merged)
        {
            feedback.text = $"'{merged}' 완성! 물체로 합쳐졌습니다.";
        }

        void Start()
        {
            if (pickRandomWord)
                word = WordTable.All[Random.Range(0, WordTable.All.Count)].Word;

            List<char> pieces = TileSupply.PiecesFor(word);
            int n = pieces.Count;

            var order = new List<char>(pieces);
            for (int i = order.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
            for (int i = 0; i < n; i++)
                CreateTile(order[i], RowPosition(i, n, shelfRowZ));

            feedback = MakeText("Feedback", null,
                "양손에 타일을 하나씩 집고 옆면을 가까이 대어 붙여 보세요.", 6f, 0.02f);
            feedback.transform.position = new Vector3(0f, 1.4f, 1.1f);
        }

        Vector3 RowPosition(int index, int count, float z)
        {
            return new Vector3((index - (count - 1) / 2f) * spacing, 0f, z);
        }

        void CreateTile(char jamo, Vector3 p)
        {
            GameObject source = tileModels.transform.Find("Tile • " + jamo).gameObject;
            Transform head = Camera.main != null ? Camera.main.transform : null;
            var tile = TileGrabInteractable.Create(source, jamo, tileSize, Vector3.zero, head, tiles);
            tile.transform.position = new Vector3(p.x, TableTop + tile.TileCollider.size.z * 0.5f, p.z);
        }

        // 부모가 있으면 부모 크기에 맞춰 세계 크기가 worldScale이 되도록 조정한다.
        TextMeshPro MakeText(string name, Transform parent, string text, float fontSize, float worldScale,
            Vector3 localPosition = default, Quaternion localRotation = default)
        {
            var go = new GameObject(name);
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
                go.transform.localPosition = localPosition;
                go.transform.localRotation = localRotation;
            }
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.color = parent != null ? Color.black : Color.white;
            float parentScale = parent != null ? parent.lossyScale.x : 1f;
            go.transform.localScale = Vector3.one * (worldScale / parentScale);
            return tmp;
        }
    }
}
