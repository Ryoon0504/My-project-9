using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace HangulLearn
{
    // 잡힌 단어의 양쪽 끝에 핸들 점을 보여 준다. 핸들은 물리와 잡기에 참여하지 않는 표시용이다.
    public class GrabHandles : MonoBehaviour
    {
        const float Radius = 0.008f;
        const float HoverScale = 1.3f;
        public const float Margin = 0.04f;
        public static readonly Color IdleColor = Color.white;
        public static readonly Color HeldColor = Color.yellow;
        public static readonly Color ReadyColor = Color.green;

        // side: -1은 왼쪽 끝, 1은 오른쪽 끝의 핸들 위치(월드 좌표)
        public static Vector3 EndPoint(Transform root, BoxCollider box, int side)
        {
            return root.TransformPoint(box.center + Vector3.right * (side * (box.size.x * 0.5f + Margin)));
        }

        BoxCollider box;
        XRBaseInteractable target;
        readonly Transform[] dots = new Transform[2];
        readonly List<Forward> pending = new List<Forward>();
        // 핸들을 거쳐 단어를 잡은 손과 그 핸들 방향(-1 왼쪽, 1 오른쪽)
        readonly Dictionary<IXRSelectInteractor, int> heldSides = new Dictionary<IXRSelectInteractor, int>();

        struct Forward
        {
            public IXRSelectInteractor Interactor;
            public XRSimpleInteractable Handle;
            public int Side;
        }

        public XRSimpleInteractable HandleAt(int side) => dots[side < 0 ? 0 : 1].GetComponent<XRSimpleInteractable>();

        // 해당 쪽(-1 왼쪽, 1 오른쪽) 핸들로 단어를 잡고 있는 손. 없으면 null.
        public IXRSelectInteractor HandOn(int side)
        {
            foreach (var pair in heldSides)
                if (pair.Value == side && target.interactorsSelecting.Contains(pair.Key))
                    return pair.Key;
            return null;
        }

        // 단어를 잡은 두 손이 각각 왼쪽 핸들과 오른쪽 핸들에서 잡기 시작했는지
        public bool HeldAtBothEnds
        {
            get
            {
                if (target.interactorsSelecting.Count < 2)
                    return false;
                return heldSides.TryGetValue(target.interactorsSelecting[0], out int first) &&
                       heldSides.TryGetValue(target.interactorsSelecting[1], out int second) &&
                       first != second;
            }
        }

        void Awake()
        {
            box = GetComponent<BoxCollider>();
            target = GetComponent<XRBaseInteractable>();
            target.selectExited.AddListener(args => heldSides.Remove(args.interactorObject));
            for (int i = 0; i < dots.Length; i++)
            {
                int side = i == 0 ? -1 : 1;
                GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                dot.name = "Handle";
                dot.GetComponent<SphereCollider>().radius = 1.5f;
                dot.transform.localScale = Vector3.one * Radius * 2f;
                dot.GetComponent<Renderer>().material.color = IdleColor;
                XRSimpleInteractable handle = dot.AddComponent<XRSimpleInteractable>();
                handle.selectEntered.AddListener(args => pending.Add(new Forward { Interactor = args.interactorObject, Handle = handle, Side = side }));
                dot.SetActive(false);
                dots[i] = dot.transform;
            }
        }

        void LateUpdate()
        {
            // 먼저 잡기를 단어에 넘겨야 같은 프레임에 잡힌 상태 색이 보인다.
            ProcessForwards();
            // 두 글자 이상 묶인 단어만 핸들을 보여 준다. 처음부터 끝 핸들을 잡을 수 있어야 누르기가 된다.
            bool show = target is TileGrabInteractable tile && tile.IsAssembly;
            bool ready = HeldAtBothEnds;
            for (int i = 0; i < dots.Length; i++)
            {
                if (dots[i].gameObject.activeSelf != show)
                    dots[i].gameObject.SetActive(show);
                if (!show)
                    continue;
                int side = i == 0 ? -1 : 1;
                dots[i].position = EndPoint(transform, box, side);

                // 흰색: 대기, 노란색: 이 핸들을 잡음, 초록색: 양쪽을 모두 잡아 누를 준비가 됨.
                // 손이 다가와 잡을 수 있을 때는 조금 커진다.
                bool held = HandOn(side) != null;
                Color color = ready ? ReadyColor : held ? HeldColor : IdleColor;
                Material material = dots[i].GetComponent<Renderer>().sharedMaterial;
                if (material.color != color)
                    material.color = color;
                bool hovered = !held && dots[i].GetComponent<XRSimpleInteractable>().isHovered;
                dots[i].localScale = Vector3.one * Radius * 2f * (hovered ? HoverScale : 1f);
            }
        }

        // 핸들을 잡은 손을 핸들 대신 단어 묶음에 연결한다. 그래야 두 손으로 양쪽 핸들을 잡고 누를 수 있다.
        void ProcessForwards()
        {
            foreach (Forward forward in pending)
            {
                if (!forward.Handle.isSelected)
                    continue;
                target.interactionManager.SelectExit(forward.Interactor, forward.Handle);
                target.interactionManager.SelectEnter(forward.Interactor, target);
                if (target.interactorsSelecting.Contains(forward.Interactor))
                    heldSides[forward.Interactor] = forward.Side;
            }
            pending.Clear();
        }

        void OnDisable()
        {
            // 핸들은 자식이 아니라서, 단어가 꺼질 때(합체 등) 직접 숨겨야 한다.
            foreach (Transform dot in dots)
                if (dot != null)
                    dot.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            foreach (Transform dot in dots)
                if (dot != null)
                    Destroy(dot.gameObject);
        }
    }
}
