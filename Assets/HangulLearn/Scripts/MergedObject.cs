using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace HangulLearn
{
    // 합체로 만든 물체. 양손으로 잡고 벌리면 합체 전의 타일 묶음으로 되돌린다.
    public class MergedObject : MonoBehaviour
    {
        const float PullApartDistance = 0.06f;

        // 합체 전의 묶음. 물체가 있는 동안 꺼진 채로 보관된다.
        public TileGrabInteractable Source;

        XRGrabInteractable grab;
        float startDistance = -1f;

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
        }

        void LateUpdate()
        {
            if (grab.interactorsSelecting.Count < 2)
            {
                startDistance = -1f;
                return;
            }

            float distance = Vector3.Distance(grab.interactorsSelecting[0].GetAttachTransform(grab).position,
                grab.interactorsSelecting[1].GetAttachTransform(grab).position);
            // 두 손이 모두 잡은 순간의 거리를 기준으로, 그보다 6cm 더 벌어질 때만 되돌린다.
            if (startDistance < 0f)
                startDistance = distance;
            else if (distance - startDistance >= PullApartDistance)
                Source.RestoreFrom(grab);
        }

        void OnDestroy()
        {
            // 되돌리지 않고 물체가 없어지면 보관하던 묶음도 함께 없앤다.
            if (Source != null && !Source.gameObject.activeSelf)
                Destroy(Source.gameObject);
        }
    }
}
