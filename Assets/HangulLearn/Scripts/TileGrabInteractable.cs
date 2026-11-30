using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace HangulLearn
{
    public class TileGrabInteractable : XRGrabInteractable
    {
        const float SideSnapDistance = 0.015f;
        const float PullSplitDistance = 0.06f;
        const float PieceMass = 0.1f;
        const float SqueezeRatio = 0.6f;
        static long nextHoldOrder;

        readonly List<Piece> pieces = new List<Piece>();
        readonly HashSet<TileGrabInteractable> previousContacts = new HashSet<TileGrabInteractable>();
        List<TileGrabInteractable> peers;
        BoxCollider tileBox;
        Rigidbody body;
        Transform viewer;
        long holdOrder;
        float tileWidth;
        Vector3 pieceSize;

        public string Letters { get; private set; }
        public BoxCollider TileCollider => tileBox;
        public bool IsAssembly => pieces.Count >= 2;
        public static event System.Action<string> Merged;
        float squeezeStartDistance = -1f;
        float pullStartSpan = -1f;
        Transform pullPiece;
        // 물체에서 되돌아온 직후, 벌리던 두 손이 아직 쥐고 있는 동안은 끝 타일을 떼지 않는다.
        bool restoredHold;
        GrabHandles handles;

        struct Piece
        {
            public Transform T;
            public char Letter;
            public GameObject Model;
            public float Width;
            public float Center;
        }

        struct Contact
        {
            public TileGrabInteractable Target;
            public int Side;
            public float Distance;
        }

        public static TileGrabInteractable Create(GameObject model, char letter, float width,
            Vector3 center, Transform viewer, List<TileGrabInteractable> peers)
        {
            var root = new GameObject($"Tile_{letter}");
            var visual = Instantiate(model, root.transform, false);
            visual.transform.localPosition = Vector3.zero;
            // FBX의 글자 면은 로컬 +Z, 글자 위쪽은 +Y이다. 물리 루트도 이 축을 사용한다.
            visual.transform.localRotation = Quaternion.identity;
            Bounds bounds = RendererBounds(visual);
            visual.transform.localScale *= width / Mathf.Max(bounds.size.x, bounds.size.y);
            bounds = RendererBounds(visual);
            visual.transform.localPosition -= bounds.center;

            var box = root.AddComponent<BoxCollider>();
            box.size = bounds.size;
            var body = root.AddComponent<Rigidbody>();
            body.mass = PieceMass;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

            var grab = root.AddComponent<TileGrabInteractable>();
            grab.tileBox = box;
            grab.body = body;
            grab.viewer = viewer;
            grab.peers = peers;
            grab.Letters = letter.ToString();
            grab.tileWidth = width;
            grab.pieceSize = bounds.size;
            grab.pieces.Add(new Piece { T = visual.transform, Letter = letter, Model = model, Width = bounds.size.x, Center = 0f });
            grab.useDynamicAttach = true;
            grab.trackPosition = true;
            grab.trackRotation = true;
            grab.movementType = MovementType.Instantaneous;
            grab.selectMode = InteractableSelectMode.Multiple;
            grab.throwOnDetach = false;
            grab.selectEntered.AddListener(_ =>
            {
                grab.holdOrder = ++nextHoldOrder;
                grab.previousContacts.Clear();
            });
            peers.Add(grab);
            grab.handles = root.AddComponent<GrabHandles>();

            root.transform.SetPositionAndRotation(center, Quaternion.Euler(-90f, 0f, 0f));
            return grab;
        }

        static Bounds RendererBounds(GameObject visual)
        {
            var renderers = visual.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
                bounds.Encapsulate(renderer.bounds);
            return bounds;
        }

        protected override void InitializeDynamicAttachPose(IXRSelectInteractor interactor,
            Transform dynamicAttachTransform)
        {
            base.InitializeDynamicAttachPose(interactor, dynamicAttachTransform);
            Transform head = viewer != null ? viewer : Camera.main != null ? Camera.main.transform : null;
            if (head == null)
                return;

            Vector3 towardHead = head.position - dynamicAttachTransform.position;
            if (towardHead.sqrMagnitude < 0.000001f)
                return;

            Quaternion facing = Quaternion.LookRotation(towardHead, head.up);
            // 잡기 시작 때만 오프셋을 정한다. 이후에는 카메라가 아닌 손의 회전을 따른다.
            dynamicAttachTransform.localRotation =
                Quaternion.Inverse(facing) * interactor.GetAttachTransform(this).rotation;
        }

        public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.ProcessInteractable(updatePhase);
            HoldSqueezePose();
        }

        // 기본 양손 잡기는 단어를 돌리고 한 손 쪽으로 끌고 간다. 양쪽 핸들을 잡은 동안에는
        // 단어를 두 손 사이에 두고 두 손 방향으로 정렬한 뒤, 누른 만큼 가로로 줄여 보여 준다.
        void HoldSqueezePose()
        {
            IXRSelectInteractor leftHand = handles != null && handles.HeldAtBothEnds ? handles.HandOn(-1) : null;
            IXRSelectInteractor rightHand = handles != null && handles.HeldAtBothEnds ? handles.HandOn(1) : null;
            if (!isSelected || leftHand == null || rightHand == null)
            {
                if (transform.localScale != Vector3.one)
                    transform.localScale = Vector3.one;
                return;
            }

            Vector3 left = leftHand.GetAttachTransform(this).position;
            Vector3 right = rightHand.GetAttachTransform(this).position;
            Vector3 across = right - left;
            if (across.sqrMagnitude < 0.000001f)
                return;
            across.Normalize();

            Vector3 mid = (left + right) * 0.5f;
            Transform head = viewer != null ? viewer : Camera.main != null ? Camera.main.transform : null;
            Vector3 face = head != null ? head.position - mid : transform.forward;
            face = Vector3.ProjectOnPlane(face, across);
            if (face.sqrMagnitude < 0.000001f)
                face = Vector3.ProjectOnPlane(transform.forward, across);
            // 로컬 +X가 왼쪽 핸들에서 오른쪽 핸들로, 글자 면(+Z)이 머리 쪽을 향한다.
            Quaternion rotation = Quaternion.LookRotation(face, Vector3.Cross(face, across));

            float ratio = 1f;
            if (squeezeStartDistance > 0f)
                ratio = Mathf.Clamp(Vector3.Distance(left, right) / squeezeStartDistance, SqueezeRatio, 1f);
            transform.localScale = new Vector3(ratio, 1f, 1f);
            transform.SetPositionAndRotation(mid - rotation * Vector3.Scale(transform.localScale, tileBox.center), rotation);
        }

        void LateUpdate()
        {
            TrySplitByPull();
            if (TryMerge())
                return;
            TryAttachNearest();
        }

        // 묶음을 한 손으로 잡고 반대 손으로 끝 조각을 잡아 충분히 당기면 그 조각만 떼어 반대 손에 넘긴다.
        public bool TrySplitByPull()
        {
            if (interactorsSelecting.Count < 2)
                restoredHold = false;
            // 양쪽 핸들을 잡은 동안은 누르기(합체) 동작이므로 분리하지 않는다.
            if (!isSelected || interactorsSelecting.Count < 2 || pieces.Count < 2 || handles.HeldAtBothEnds || restoredHold)
            {
                pullStartSpan = -1f;
                pullPiece = null;
                return false;
            }

            IXRSelectInteractor holder = interactorsSelecting[0];
            IXRSelectInteractor puller = interactorsSelecting[1];
            Vector3 pullPoint = puller.GetAttachTransform(this).position;
            float span = Vector3.Distance(holder.GetAttachTransform(this).position, pullPoint);
            // 두 번째 손을 잡은 시점의 거리를 기준으로, 그보다 6cm 더 벌어질 때만 분리한다.
            // 어느 끝 타일을 뗄지도 그때 정한다. 당기는 동안 손은 타일 밖으로 나가지만 단어는 제자리에 있다.
            if (pullStartSpan < 0f)
            {
                pullStartSpan = span;
                pullPiece = EndPieceAt(pullPoint);
                return false;
            }
            if (pullPiece == null || span - pullStartSpan < PullSplitDistance)
                return false;

            int end = pieces.FindIndex(piece => piece.T == pullPiece);
            Piece lost = pieces[end];
            pullPiece = null;
            pieces.RemoveAt(end);
            Destroy(lost.T.gameObject);
            TileGrabInteractable tile = Create(lost.Model, lost.Letter, tileWidth, pullPoint, viewer, peers);
            tile.interactionManager = interactionManager;
            Refit();
            Letters = BuildLetters();
            gameObject.name = "Tile_" + Letters;
            interactionManager.SelectExit(puller, this);
            interactionManager.SelectEnter(puller, tile);
            return true;
        }

        // 손이 잡은 곳이 양 끝 타일 중 하나 위이면 그 타일, 아니면 null
        Transform EndPieceAt(Vector3 point)
        {
            float localX = transform.InverseTransformPoint(point).x;
            int left = 0;
            int right = 0;
            for (int i = 1; i < pieces.Count; i++)
            {
                if (pieces[i].Center < pieces[left].Center) left = i;
                if (pieces[i].Center > pieces[right].Center) right = i;
            }
            int end = Mathf.Abs(localX - pieces[left].Center) <= Mathf.Abs(localX - pieces[right].Center) ? left : right;
            Piece piece = pieces[end];
            return Mathf.Abs(localX - piece.Center) <= piece.Width * 0.5f + SideSnapDistance ? piece.T : null;
        }

        // 단어표에 있는 어떤 단어든 그 자모 순서와 같은 묶음을 찾는다. 타일은 처음 생성된 단어에 묶이지 않는다.
        static string WordFor(string jamo)
        {
            foreach (WordEntry entry in WordTable.All)
                if (entry.Jamo == jamo)
                    return entry.Word;
            return null;
        }

        // 단어표의 단어가 된 묶음을 양쪽 핸들로 잡고 안쪽으로 누르면(두 손 거리가 처음의 60% 이하) 임시 물체로 바꾼다.
        public bool TryMerge()
        {
            string word = WordFor(Letters);
            if (!isSelected || interactorsSelecting.Count < 2 || word == null || !handles.HeldAtBothEnds)
            {
                squeezeStartDistance = -1f;
                return false;
            }

            float distance = Vector3.Distance(interactorsSelecting[0].GetAttachTransform(this).position,
                interactorsSelecting[1].GetAttachTransform(this).position);
            if (squeezeStartDistance < 0f)
            {
                // 양쪽 핸들이 모두 잡힌 순간의 거리를 기준으로 한다.
                squeezeStartDistance = distance;
                return false;
            }
            if (distance > squeezeStartDistance * SqueezeRatio)
                return false;

            var hands = new List<IXRSelectInteractor>(interactorsSelecting);
            foreach (IXRSelectInteractor hand in hands)
                interactionManager.SelectExit(hand, this);

            // 임시 에셋: 완성 단어 묶음 자리에 큐브를 놓는다. 정식 모델은 나중에 교체한다.
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Object_" + word;
            block.transform.SetPositionAndRotation(transform.TransformPoint(tileBox.center), transform.rotation);
            block.transform.localScale = new Vector3(tileBox.size.x, tileBox.size.y, tileBox.size.y);
            // 합쳐진 물체도 잡을 수 있어야 한다. 두 손이 잡은 상태에서 한쪽을 놓아도 다른 손이 계속 잡는다.
            var blockBody = block.AddComponent<Rigidbody>();
            blockBody.mass = PieceMass * pieces.Count;
            blockBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            var blockGrab = block.AddComponent<XRGrabInteractable>();
            blockGrab.interactionManager = interactionManager;
            blockGrab.selectMode = InteractableSelectMode.Multiple;
            blockGrab.useDynamicAttach = true;
            blockGrab.trackPosition = true;
            blockGrab.trackRotation = true;
            blockGrab.movementType = MovementType.Instantaneous;
            blockGrab.throwOnDetach = false;
            block.AddComponent<GrabHandles>();
            block.AddComponent<MergedObject>().Source = this;
            // 누르던 두 손이 그대로 물체를 쥔다. 놓으면 그때 떨어진다.
            foreach (IXRSelectInteractor hand in hands)
                interactionManager.SelectEnter(hand, blockGrab);

            // 물체를 벌려 되돌릴 수 있도록 묶음은 없애지 않고 꺼 둔다.
            peers.Remove(this);
            gameObject.SetActive(false);
            Merged?.Invoke(word);
            return true;
        }

        // 합체로 만든 물체 자리에 이 묶음을 되살리고, 물체를 쥐던 손이 그대로 묶음을 쥐게 한다.
        public void RestoreFrom(XRGrabInteractable block)
        {
            var hands = new List<IXRSelectInteractor>(block.interactorsSelecting);
            foreach (IXRSelectInteractor hand in hands)
                interactionManager.SelectExit(hand, block);

            Quaternion rotation = block.transform.rotation;
            transform.localScale = Vector3.one;
            transform.SetPositionAndRotation(block.transform.position - rotation * tileBox.center, rotation);
            Destroy(block.gameObject);
            gameObject.SetActive(true);
            peers.Add(this);
            restoredHold = true;
            foreach (IXRSelectInteractor hand in hands)
                interactionManager.SelectEnter(hand, this);
        }

        // 조각 위치에 맞춰 하나의 Collider와 질량을 다시 계산한다.
        void Refit()
        {
            float min = float.PositiveInfinity;
            float max = float.NegativeInfinity;
            foreach (Piece piece in pieces)
            {
                min = Mathf.Min(min, piece.Center - piece.Width * 0.5f);
                max = Mathf.Max(max, piece.Center + piece.Width * 0.5f);
            }
            tileBox.center = Vector3.right * ((min + max) * 0.5f);
            tileBox.size = new Vector3(max - min, pieceSize.y, pieceSize.z);
            body.mass = PieceMass * pieces.Count;
        }

        string BuildLetters()
        {
            var sorted = new List<Piece>(pieces);
            // 글자 면(+Z)을 마주 보는 사람에게는 로컬 +X가 왼쪽이다. 보이는 대로 왼쪽부터 읽는다.
            sorted.Sort((a, b) => b.Center.CompareTo(a.Center));
            var letters = new System.Text.StringBuilder();
            foreach (Piece piece in sorted)
                letters.Append(piece.Letter);
            return letters.ToString();
        }

        public bool TryAttachNearest()
        {
            if (!isSelected || peers == null)
            {
                previousContacts.Clear();
                return false;
            }

            List<Contact> contacts = FindSideContacts();
            Contact nearest = default;
            float best = float.PositiveInfinity;
            foreach (Contact contact in contacts)
            {
                if (!previousContacts.Contains(contact.Target) && contact.Distance < best)
                {
                    best = contact.Distance;
                    nearest = contact;
                }
            }

            bool attached = nearest.Target != null && HasRoom(nearest.Target, nearest.Side);
            if (attached)
            {
                Attach(nearest.Target, nearest.Side);
                // 한 번에 한 쌍만 결합한다. 이미 접촉 중인 다른 손의 묶음은
                // 옆면을 떨어뜨렸다 다시 가져와야 다음 결합이 가능하다.
                contacts = FindSideContacts();
            }

            previousContacts.Clear();
            foreach (Contact contact in contacts)
                previousContacts.Add(contact.Target);
            return attached;
        }

        List<Contact> FindSideContacts()
        {
            var contacts = new List<Contact>();
            foreach (var target in peers)
            {
                if (target == null || target == this || !target.isActiveAndEnabled || !target.isSelected)
                    continue;
                // 먼저 잡은 손을 기준으로 유지하고 반대 손이 가져온 타일만 붙인다.
                // 두 묶음이 같은 프레임에 서로를 흡수하거나 기준 손이 바뀌는 것을 막는다.
                if (holdOrder >= target.holdOrder ||
                    ReferenceEquals(interactorsSelecting[0], target.interactorsSelecting[0]))
                    continue;

                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 ownSide = SidePosition(side);
                    Vector3 targetSide = target.SidePosition(-side);
                    float distance = Vector3.Distance(ownSide, targetSide);
                    if (distance > SideSnapDistance)
                        continue;

                    // 옆면 바깥에서 접근해야 한다. 앞뒤 겹침을 옆면 결합으로 취급하지 않는다.
                    float ownX = transform.InverseTransformPoint(targetSide).x - tileBox.center.x;
                    float targetX = target.transform.InverseTransformPoint(ownSide).x - target.tileBox.center.x;
                    if (side * ownX < tileBox.size.x * 0.5f - SideSnapDistance ||
                        -side * targetX < target.tileBox.size.x * 0.5f - SideSnapDistance)
                        continue;

                    contacts.Add(new Contact { Target = target, Side = side, Distance = distance });
                }
            }
            return contacts;
        }

        Vector3 SidePosition(int side)
        {
            return transform.TransformPoint(tileBox.center + Vector3.right * (side * tileBox.size.x * 0.5f));
        }

        Vector3 TargetOffset(TileGrabInteractable target, int side)
        {
            Vector3 center = tileBox.center +
                Vector3.right * (side * (tileBox.size.x + target.tileBox.size.x) * 0.5f);
            return center - target.tileBox.center;
        }

        bool HasRoom(TileGrabInteractable target, int side)
        {
            Vector3 position = transform.TransformPoint(TargetOffset(target, side));
            foreach (var other in peers)
            {
                if (other == null || other == this || other == target || !other.isActiveAndEnabled)
                    continue;
                if (Physics.ComputePenetration(target.tileBox, position, transform.rotation,
                    other.tileBox, other.transform.position, other.transform.rotation,
                    out _, out float depth) && depth > 0.0001f)
                    return false;
            }
            return true;
        }

        void Attach(TileGrabInteractable target, int side)
        {
            Vector3 offset = TargetOffset(target, side);
            target.enabled = false;
            target.tileBox.enabled = false;
            foreach (Piece piece in target.pieces)
            {
                Vector3 position = offset + piece.T.localPosition;
                Quaternion rotation = piece.T.localRotation;
                piece.T.SetParent(transform, false);
                piece.T.SetLocalPositionAndRotation(position, rotation);
                pieces.Add(new Piece { T = piece.T, Letter = piece.Letter, Model = piece.Model, Width = piece.Width, Center = piece.Center + offset.x });
            }

            // 직선 묶음 전체에 Collider 하나를 유지하므로 어느 글자를 잡아도 같은 묶음이다.
            // 잡힌 오브젝트의 등록을 해제하지 않아 손에서 갑자기 떨어지는 것도 막는다.
            Refit();
            Letters = BuildLetters();
            gameObject.name = "Tile_" + Letters;
            peers.Remove(target);
            target.gameObject.SetActive(false);
            Destroy(target.gameObject);
        }
    }
}
