using System.Collections;
using System.Collections.Generic;
using HangulLearn;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TileGrabInteractableTests
{
    readonly List<GameObject> created = new List<GameObject>();
    readonly List<TileGrabInteractable> peers = new List<TileGrabInteractable>();
    readonly Vector3 origin = new Vector3(100f, 100f, 100f);
    XRInteractionManager manager;
    XRDirectInteractor hand;
    Transform head;
    Transform models;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        yield return new EnterPlayMode();
        created.Clear();
        peers.Clear();
        manager = NewObject("Tile test manager").AddComponent<XRInteractionManager>();
        head = NewObject("Tile test head").transform;
        head.position = origin + Vector3.forward;
        hand = NewHand();
        models = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/HangulLearn/Art/JamoTiles/jamo_tiles.fbx").transform;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        foreach (var go in created)
            if (go != null)
                Object.Destroy(go);
        created.Clear();
        peers.Clear();
        yield return null;
        yield return new ExitPlayMode();
    }

    GameObject NewObject(string name)
    {
        var go = new GameObject(name);
        created.Add(go);
        return go;
    }

    XRDirectInteractor NewHand()
    {
        var go = NewObject("Tile test hand");
        go.SetActive(false);
        go.transform.position = origin;
        go.AddComponent<SphereCollider>().isTrigger = true;
        var interactor = go.AddComponent<XRDirectInteractor>();
        interactor.interactionManager = manager;
        go.SetActive(true);
        return interactor;
    }

    TileGrabInteractable NewTile(char letter, Vector3 offset, float width = 0.1f)
    {
        GameObject model = models.Find("Tile • " + letter).gameObject;
        var tile = TileGrabInteractable.Create(model, letter, width, origin + offset, head, peers);
        created.Add(tile.gameObject);
        tile.transform.rotation = Quaternion.identity;
        tile.interactionManager = manager;
        tile.attachEaseInTime = 0f;
        tile.GetComponent<Rigidbody>().useGravity = false;
        return tile;
    }

    void Select(TileGrabInteractable tile, XRDirectInteractor interactor = null)
    {
        interactor = interactor != null ? interactor : hand;
        manager.SelectEnter((IXRSelectInteractor)interactor, (IXRSelectInteractable)tile);
        Assert.IsTrue(tile.isSelected);
        tile.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);
    }

    XRDirectInteractor SelectWithOtherHand(TileGrabInteractable tile)
    {
        var otherHand = NewHand();
        otherHand.transform.position = tile.transform.position;
        Select(tile, otherHand);
        return otherHand;
    }

    // 잡는 순간 타일이 머리 쪽으로 돌아 옆면이 조금 벌어지므로, 손을 묶음 쪽으로 5mm 옮겨 옆면을 맞댄다.
    void BringLeft(XRDirectInteractor interactor, TileGrabInteractable tile)
    {
        interactor.transform.position += Vector3.left * 0.005f;
        tile.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);
    }

    [Test]
    public void SpawnScalesVisibleTileAndColliderTogether()
    {
        var tile = NewTile('ㄱ', Vector3.zero, 0.08f);
        Physics.SyncTransforms();
        var renderers = tile.GetComponentsInChildren<Renderer>();
        Bounds visible = renderers[0].bounds;
        foreach (var renderer in renderers)
            visible.Encapsulate(renderer.bounds);

        Assert.That(visible.size.x, Is.EqualTo(0.08f).Within(0.00005f));
        Assert.That(Vector3.Distance(visible.center, tile.TileCollider.bounds.center), Is.LessThan(0.00005f));
        Assert.That(Vector3.Distance(visible.size, tile.TileCollider.bounds.size), Is.LessThan(0.00005f));
        Assert.That(visible.size.z, Is.LessThan(visible.size.y));
    }

    [Test]
    public void GrabFacesViewerOnceInsteadOfLockingToCamera()
    {
        var tile = NewTile('ㄱ', Vector3.zero);
        tile.transform.rotation = Quaternion.Euler(25f, 55f, 10f);
        Select(tile);

        Assert.That(Vector3.Dot(tile.transform.forward, Vector3.forward), Is.GreaterThan(0.999f));
        Assert.That(Vector3.Dot(tile.transform.up, Vector3.up), Is.GreaterThan(0.999f));
        Quaternion initial = tile.transform.rotation;
        head.position = origin + Vector3.left;
        tile.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);
        Assert.That(Quaternion.Angle(initial, tile.transform.rotation), Is.LessThan(0.01f));
    }

    [Test]
    public void HeldTileFollowsHandRotationAndTranslation()
    {
        var tile = NewTile('ㄱ', Vector3.zero);
        Select(tile);
        Quaternion rotation = Quaternion.Euler(20f, 60f, -10f);
        Vector3 position = origin + new Vector3(0.2f, 0.3f, -0.1f);
        hand.transform.SetPositionAndRotation(position, rotation);
        tile.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);

        Assert.That(Quaternion.Angle(rotation, tile.transform.rotation), Is.LessThan(0.01f));
        Assert.That(Vector3.Distance(position, tile.transform.position), Is.LessThan(0.0001f));
    }

    [Test]
    public void TwoHandsJoinIntoFirstHeldTileWithoutCollectingIdleNeighbour()
    {
        var held = NewTile('ㄱ', Vector3.zero);
        var target = NewTile('ㅏ', new Vector3(0.11f, 0f, 0f));
        var neighbour = NewTile('ㅂ', new Vector3(0.21f, 0f, 0f));
        Vector3 untouched = neighbour.transform.position;
        float joinedWidth = held.TileCollider.size.x + target.TileCollider.size.x;
        Select(held);
        var otherHand = SelectWithOtherHand(target);

        Assert.IsFalse(target.TryAttachNearest(), "나중에 잡은 타일이 기준 손을 바꾸면 안 된다.");
        Assert.IsTrue(held.TryAttachNearest());
        // 머리는 +Z 쪽에 있으므로 보는 사람에게는 +X에 놓인 ㅏ가 왼쪽이다.
        Assert.AreEqual("ㅏㄱ", held.Letters);
        Assert.IsTrue(held.isSelected);
        Assert.AreSame(hand, held.interactorsSelecting[0]);
        Assert.IsFalse(otherHand.hasSelection);
        Assert.IsFalse(target.gameObject.activeSelf);
        Assert.That(held.TileCollider.size.x, Is.EqualTo(joinedWidth).Within(0.0001f));
        Assert.IsFalse(held.TryAttachNearest());
        Assert.That(Vector3.Distance(untouched, neighbour.transform.position), Is.LessThan(0.00001f));
        Assert.AreEqual(2, peers.Count);

        hand.transform.position = origin + Vector3.left * 0.1f;
        held.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);
        Assert.IsFalse(held.TryAttachNearest());
        hand.transform.position = origin;
        held.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);
        Assert.IsFalse(held.TryAttachNearest(), "놓인 이웃 타일은 움직여 다시 접근해도 붙지 않아야 한다.");
        otherHand.transform.position = neighbour.transform.position;
        Select(neighbour, otherHand);
        BringLeft(otherHand, neighbour);
        Assert.IsTrue(held.TryAttachNearest(), "반대 손으로 집어 옆면에 가져온 타일만 추가 결합한다.");
        Assert.AreEqual("ㅂㅏㄱ", held.Letters);
    }

    [Test]
    public void UnheldTargetsAndHeldTargetsAwayFromSideFacesDoNotJoin()
    {
        var tile = NewTile('ㄱ', Vector3.zero);
        var target = NewTile('ㅏ', Vector3.right * 0.11f);
        Assert.IsFalse(tile.TryAttachNearest());
        Select(tile);
        Assert.IsFalse(tile.TryAttachNearest(), "기준 타일 옆의 책상 타일은 끌려오면 안 된다.");
        var otherHand = SelectWithOtherHand(target);
        target.transform.position = origin + Vector3.forward * 0.04f;
        Assert.IsFalse(tile.TryAttachNearest());
        target.transform.position = origin + Vector3.right * 0.3f;
        Assert.IsFalse(tile.TryAttachNearest());
        target.transform.position = origin + Vector3.right * 0.11f;
        manager.SelectExit((IXRSelectInteractor)otherHand, (IXRSelectInteractable)target);
        Assert.IsFalse(tile.TryAttachNearest());
        Assert.AreEqual(2, peers.Count);
    }

    [Test]
    public void JoinIsRejectedIfRealignmentWouldOverlapAnotherTile()
    {
        var held = NewTile('ㄱ', Vector3.zero);
        var target = NewTile('ㅏ', Vector3.right * 0.11f);
        target.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        var neighbour = NewTile('ㅂ', new Vector3(0.1f, 0.075f, 0f));
        Vector3 originalTarget = target.transform.position;
        Vector3 originalNeighbour = neighbour.transform.position;
        Select(held);
        SelectWithOtherHand(target);
        target.transform.SetPositionAndRotation(originalTarget, Quaternion.Euler(-90f, 0f, 0f));

        Assert.IsFalse(held.TryAttachNearest());
        Assert.That(Vector3.Distance(originalTarget, target.transform.position), Is.LessThan(0.00001f));
        Assert.That(Vector3.Distance(originalNeighbour, neighbour.transform.position), Is.LessThan(0.00001f));
        Assert.AreEqual(3, peers.Count);
    }

    [Test]
    public void PullingEndTileBeyondSixCentimetresSplitsItToSecondHand()
    {
        var held = NewTile('ㄱ', Vector3.zero);
        var target = NewTile('ㅏ', Vector3.right * 0.11f);
        Select(held);
        SelectWithOtherHand(target);
        Assert.IsTrue(held.TryAttachNearest());
        Physics.SyncTransforms();

        Vector3 rightEnd = held.transform.TransformPoint(held.TileCollider.center + Vector3.right * held.TileCollider.size.x * 0.5f);
        var puller = NewHand();
        puller.transform.position = rightEnd;
        manager.SelectEnter((IXRSelectInteractor)puller, (IXRSelectInteractable)held);
        Assert.IsTrue(held.isSelected);
        Assert.IsFalse(held.TrySplitByPull(), "잡은 순간에는 분리하지 않는다.");

        // 실제로는 당기는 손이 끝 타일 밖으로 빠져나가도 단어는 제자리에 있다.
        puller.transform.position = rightEnd + Vector3.right * 0.03f;
        Assert.IsFalse(held.TrySplitByPull(), "6cm 미만으로 당기면 분리하지 않는다.");

        puller.transform.position = rightEnd + Vector3.right * 0.08f;
        Assert.IsTrue(held.TrySplitByPull(), "잡을 때 끝 타일이었으면 손이 타일 밖으로 나가도 분리해야 한다.");
        Assert.AreEqual("ㄱ", held.Letters);
        Assert.IsTrue(puller.hasSelection);
        var lost = (TileGrabInteractable)puller.firstInteractableSelected;
        Assert.AreEqual("ㅏ", lost.Letters);
        Assert.IsTrue(lost.isSelected);
        Assert.IsTrue(lost.transform.GetChild(0).name.StartsWith("Tile • ㅏ"), "떨어진 조각은 자기 글자 모양이어야 한다.");
    }

    [UnityTest]
    public IEnumerator SqueezeMergesOnlyWhenBothEndHandlesAreHeld()
    {
        // 타일은 특정 단어에 묶이지 않는다. 단어표의 어떤 단어든 자모 순서가 맞으면 합쳐진다.
        // 머리(+Z)에서 보면 +X가 왼쪽이므로, 보는 사람에게 ㄱ ㅗ ㅇ 순서가 되도록 놓는다.
        var held = NewTile('ㅇ', Vector3.zero);
        var target = NewTile('ㅗ', Vector3.right * 0.11f);
        var last = NewTile('ㄱ', Vector3.right * 0.21f);
        Select(held);
        SelectWithOtherHand(target);
        Assert.IsTrue(held.TryAttachNearest());
        BringLeft(SelectWithOtherHand(last), last);
        Assert.IsTrue(held.TryAttachNearest());
        Assert.AreEqual("ㄱㅗㅇ", held.Letters);
        manager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        held.GetComponent<Rigidbody>().isKinematic = true;
        yield return null;

        Vector3 center = held.transform.TransformPoint(held.TileCollider.center);
        Vector3 axis = held.transform.right;
        var other = NewHand();
        hand.transform.position = center - axis * 0.05f;
        other.transform.position = center + axis * 0.05f;
        manager.SelectEnter((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        manager.SelectEnter((IXRSelectInteractor)other, (IXRSelectInteractable)held);
        yield return null;
        hand.transform.position = center - axis * 0.01f;
        other.transform.position = center + axis * 0.01f;
        yield return null;
        Assert.IsTrue(held != null, "핸들이 아닌 가운데를 잡고 누르면 합쳐지지 않아야 한다.");
        Assert.IsNull(GameObject.Find("Object_공"));
        manager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        manager.SelectExit((IXRSelectInteractor)other, (IXRSelectInteractable)held);
        yield return null;

        var handles = held.GetComponent<GrabHandles>();
        hand.transform.position = handles.HandleAt(-1).transform.position;
        other.transform.position = handles.HandleAt(1).transform.position;
        manager.SelectEnter((IXRSelectInteractor)hand, (IXRSelectInteractable)handles.HandleAt(-1));
        manager.SelectEnter((IXRSelectInteractor)other, (IXRSelectInteractable)handles.HandleAt(1));
        yield return null;
        yield return null;
        Assert.IsTrue(handles.HeldAtBothEnds);
        center = (hand.transform.position + other.transform.position) * 0.5f;
        hand.transform.position = Vector3.Lerp(hand.transform.position, center, 0.1f);
        other.transform.position = Vector3.Lerp(other.transform.position, center, 0.1f);
        yield return null;
        Assert.IsTrue(held != null, "조금 누른 것만으로는 합쳐지지 않아야 한다.");
        Vector3 across = other.transform.position - hand.transform.position;
        Assert.That(Vector3.Distance(held.transform.TransformPoint(held.TileCollider.center), center), Is.LessThan(0.001f),
            "누르는 동안 단어는 두 손 가운데에 있어야 한다.");
        Assert.That(Vector3.Angle(held.transform.right, across), Is.LessThan(1f),
            "단어는 왼쪽 핸들 손에서 오른쪽 핸들 손 방향으로 놓여야 한다.");
        Assert.That(held.transform.localScale.x, Is.EqualTo(0.9f).Within(0.01f), "누른 만큼 단어가 가로로 줄어야 한다.");
        hand.transform.position = Vector3.Lerp(hand.transform.position, center, 0.8f);
        other.transform.position = Vector3.Lerp(other.transform.position, center, 0.8f);
        yield return null;

        var block = GameObject.Find("Object_공");
        Assert.IsNotNull(block, "양쪽 핸들을 잡고 안쪽으로 누르면 물체로 바뀌어야 한다.");
        created.Add(block);
        Assert.IsFalse(held.gameObject.activeSelf, "합쳐진 묶음은 화면에서 사라져야 한다.");
        var blockGrab = block.GetComponent<XRGrabInteractable>();
        Assert.IsTrue(blockGrab.interactorsSelecting.Contains(hand) && blockGrab.interactorsSelecting.Contains(other),
            "누르던 두 손이 그대로 물체를 쥐고 있어야 한다.");
    }

    [UnityTest]
    public IEnumerator HandleColorShowsWhichEndsAreHeld()
    {
        var held = NewTile('ㄱ', Vector3.zero);
        var target = NewTile('ㅏ', Vector3.right * 0.11f);
        Select(held);
        SelectWithOtherHand(target);
        Assert.IsTrue(held.TryAttachNearest());
        manager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        held.GetComponent<Rigidbody>().isKinematic = true;
        yield return null;

        var handles = held.GetComponent<GrabHandles>();
        Color LeftColor() => handles.HandleAt(-1).GetComponent<Renderer>().sharedMaterial.color;
        Color RightColor() => handles.HandleAt(1).GetComponent<Renderer>().sharedMaterial.color;
        Assert.AreEqual(GrabHandles.IdleColor, LeftColor());
        Assert.AreEqual(GrabHandles.IdleColor, RightColor());

        var other = NewHand();
        hand.transform.position = handles.HandleAt(-1).transform.position;
        other.transform.position = handles.HandleAt(1).transform.position;
        manager.SelectEnter((IXRSelectInteractor)hand, (IXRSelectInteractable)handles.HandleAt(-1));
        yield return null;
        Assert.AreEqual(GrabHandles.HeldColor, LeftColor(), "잡은 왼쪽 핸들은 노란색이어야 한다.");
        Assert.AreEqual(GrabHandles.IdleColor, RightColor(), "잡지 않은 오른쪽 핸들은 흰색이어야 한다.");

        manager.SelectEnter((IXRSelectInteractor)other, (IXRSelectInteractable)handles.HandleAt(1));
        yield return null;
        Assert.AreEqual(GrabHandles.ReadyColor, LeftColor(), "양쪽을 모두 잡으면 초록색이어야 한다.");
        Assert.AreEqual(GrabHandles.ReadyColor, RightColor());

        manager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        manager.SelectExit((IXRSelectInteractor)other, (IXRSelectInteractable)held);
        yield return null;
        Assert.AreEqual(GrabHandles.IdleColor, LeftColor(), "놓으면 흰색으로 돌아와야 한다.");
        Assert.AreEqual(GrabHandles.IdleColor, RightColor());
    }

    [UnityTest]
    public IEnumerator PullingMergedObjectApartRestoresTheWordInBothHands()
    {
        var held = NewTile('ㅇ', Vector3.zero);
        var target = NewTile('ㅗ', Vector3.right * 0.11f);
        var last = NewTile('ㄱ', Vector3.right * 0.21f);
        Select(held);
        SelectWithOtherHand(target);
        Assert.IsTrue(held.TryAttachNearest());
        BringLeft(SelectWithOtherHand(last), last);
        Assert.IsTrue(held.TryAttachNearest());
        manager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        held.GetComponent<Rigidbody>().isKinematic = true;
        yield return null;

        var handles = held.GetComponent<GrabHandles>();
        var other = NewHand();
        hand.transform.position = handles.HandleAt(-1).transform.position;
        other.transform.position = handles.HandleAt(1).transform.position;
        manager.SelectEnter((IXRSelectInteractor)hand, (IXRSelectInteractable)handles.HandleAt(-1));
        manager.SelectEnter((IXRSelectInteractor)other, (IXRSelectInteractable)handles.HandleAt(1));
        yield return null;
        yield return null;
        Vector3 center = (hand.transform.position + other.transform.position) * 0.5f;
        hand.transform.position = Vector3.Lerp(hand.transform.position, center, 0.9f);
        other.transform.position = Vector3.Lerp(other.transform.position, center, 0.9f);
        yield return null;
        var block = GameObject.Find("Object_공");
        Assert.IsNotNull(block);
        created.Add(block);
        yield return null;

        Vector3 apart = (other.transform.position - hand.transform.position).normalized;
        other.transform.position += apart * 0.03f;
        yield return null;
        Assert.IsTrue(block != null, "6cm 미만으로 벌리면 물체 그대로여야 한다.");

        other.transform.position += apart * 0.05f;
        yield return null;
        Assert.IsTrue(block == null, "양손으로 6cm 이상 벌리면 물체가 사라져야 한다.");
        Assert.IsTrue(held != null && held.gameObject.activeSelf, "합체 전의 묶음이 돌아와야 한다.");
        Assert.AreEqual("ㄱㅗㅇ", held.Letters);
        Assert.IsTrue(held.interactorsSelecting.Contains(hand) && held.interactorsSelecting.Contains(other),
            "벌리던 두 손이 그대로 묶음을 쥐고 있어야 한다.");

        other.transform.position += apart * 0.1f;
        yield return null;
        yield return null;
        Assert.AreEqual("ㄱㅗㅇ", held.Letters, "되돌린 직후 계속 벌려도 끝 타일이 떨어지면 안 된다.");
        Assert.IsNull(GameObject.Find("Object_공"), "되돌린 직후 다시 합쳐지면 안 된다.");
    }

    [Test]
    public void LeftJoinCanBeReleasedAndRegrabbedFromTheAddedTile()
    {
        var held = NewTile('ㄱ', Vector3.zero);
        var target = NewTile('ㅏ', Vector3.left * 0.11f);
        Select(held);
        SelectWithOtherHand(target);
        Assert.IsTrue(held.TryAttachNearest());
        Assert.AreEqual("ㄱㅏ", held.Letters);

        manager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)held);
        Assert.IsFalse(held.isSelected);
        Assert.IsFalse(held.GetComponent<Rigidbody>().isKinematic);
        Physics.SyncTransforms();
        Vector3 addedTilePosition = origin + Vector3.left * 0.1f;
        Assert.That(Vector3.Distance(held.TileCollider.ClosestPoint(addedTilePosition), addedTilePosition),
            Is.LessThan(0.0001f));
        Assert.IsTrue(manager.TryGetInteractableForCollider(held.TileCollider, out var registered));
        Assert.AreSame(held, registered);

        hand.transform.position = addedTilePosition;
        Select(held);
        Quaternion before = held.transform.rotation;
        hand.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
        held.ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase.Dynamic);
        Assert.That(Quaternion.Angle(before, held.transform.rotation), Is.EqualTo(45f).Within(0.01f));
        Assert.AreEqual("ㄱㅏ", held.Letters);
    }
}
