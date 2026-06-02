using UnityEngine;

public class HandController : MonoBehaviour
{
    Vector3[] targetRotations = new Vector3[14];
    Transform[] bones;

    Transform Thumb;
    Transform Thumb2;
    Transform IndexFinger;
    Transform Index2;
    Transform Index3;
    Transform MiddleFinger;
    Transform Middle2;
    Transform Middle3;
    Transform RingFinger;
    Transform Ring2;
    Transform Ring3;
    Transform LittleFinger;
    Transform Little2;
    Transform Little3;

    public void SetGesture(string gesture)
    {
        switch (gesture)
        {
            case "rest":
                targetRotations[0] = new Vector3(0, 0, 54.605f);
                targetRotations[1] = new Vector3(0, 0, -11.859f);
                targetRotations[2] = new Vector3(0, 0, 5.354f);
                targetRotations[3] = new Vector3(-180, 180, -180.275f);
                targetRotations[4] = new Vector3(-180, 180, -181.433f);
                targetRotations[5] = new Vector3(0, 0, 0.109f);
                targetRotations[6] = new Vector3(0, 0, -0.309f);
                targetRotations[7] = new Vector3(0, 0, 0.347f);
                targetRotations[8] = new Vector3(0, 0, -2.744f);
                targetRotations[9] = new Vector3(0, 0, -1.065f);
                targetRotations[10] = new Vector3(0, 0, 1.945f);
                targetRotations[11] = new Vector3(0, 0, -6.572f);
                targetRotations[12] = new Vector3(-180, -180, 178.076f);
                targetRotations[13] = new Vector3(-180, -180, 180.955f);
                break;

            case "fist":
                targetRotations[0] = new Vector3(0, -60, 54.605f);
                targetRotations[1] = new Vector3(-100, 0, -11.859f);
                targetRotations[2] = new Vector3(-90, 0, 5.354f);
                targetRotations[3] = new Vector3(-100, 180, -180.275f);
                targetRotations[4] = new Vector3(-40, 180, -181.433f);
                targetRotations[5] = new Vector3(-95, 0, 0.109f);
                targetRotations[6] = new Vector3(-90, 0, -0.309f);
                targetRotations[7] = new Vector3(-90, 0, 0.347f);
                targetRotations[8] = new Vector3(-90, 0, -2.744f);
                targetRotations[9] = new Vector3(-90, 0, -1.065f);
                targetRotations[10] = new Vector3(-100, 0, 1.945f);
                targetRotations[11] = new Vector3(-90, 0, -6.6572f);
                targetRotations[12] = new Vector3(-90, -180, 178.076f);
                targetRotations[13] = new Vector3(-45, -180, 180.955f);
                break;

            case "pinky":
                targetRotations[0] = new Vector3(0, -60, 54.605f);
                targetRotations[1] = new Vector3(-100, 0, -11.859f);
                targetRotations[2] = new Vector3(-90, 0, 5.354f);
                targetRotations[3] = new Vector3(-100, 180, -180.275f);
                targetRotations[4] = new Vector3(-40, 180, -181.433f);
                targetRotations[5] = new Vector3(-95, 0, 0.109f);
                targetRotations[6] = new Vector3(-90, 0, -0.309f);
                targetRotations[7] = new Vector3(-90, 0, 0.347f);
                targetRotations[8] = new Vector3(-90, 0, -2.744f);
                targetRotations[9] = new Vector3(-90, 0, -1.065f);
                targetRotations[10] = new Vector3(-100, 0, 1.945f);
                targetRotations[11] = new Vector3(0, 0, -6.572f);
                targetRotations[12] = new Vector3(-180, -180, 178.076f);
                targetRotations[13] = new Vector3(-180, -180, 180.955f);
                break;

            case "point":
                targetRotations[0] = new Vector3(0, -60, 54.605f);
                targetRotations[1] = new Vector3(-100, 0, -11.859f);
                targetRotations[2] = new Vector3(0, 0, 5.354f);
                targetRotations[3] = new Vector3(-180, 180, -180.275f);
                targetRotations[4] = new Vector3(-180, 180, -181.433f);
                targetRotations[5] = new Vector3(-95, 0, 0.109f);
                targetRotations[6] = new Vector3(-90, 0, -0.309f);
                targetRotations[7] = new Vector3(-90, 0, 0.347f);
                targetRotations[8] = new Vector3(-90, 0, -2.744f);
                targetRotations[9] = new Vector3(-90, 0, -1.065f);
                targetRotations[10] = new Vector3(-100, 0, 1.945f);
                targetRotations[11] = new Vector3(-90, 0, -6.6572f);
                targetRotations[12] = new Vector3(-90, -180, 178.076f);
                targetRotations[13] = new Vector3(-45, -180, 180.955f);
                break;

            case "spread":
                targetRotations[0] = new Vector3(0, 0, 70f);
                targetRotations[1] = new Vector3(0, 0, -11.859f);
                targetRotations[2] = new Vector3(0, 0, 30f);
                targetRotations[3] = new Vector3(-180, 180, -180.275f);
                targetRotations[4] = new Vector3(-180, 180, -181.433f);
                targetRotations[5] = new Vector3(0, 0, 0.109f);
                targetRotations[6] = new Vector3(0, 0, -0.309f);
                targetRotations[7] = new Vector3(0, 0, 0.347f);
                targetRotations[8] = new Vector3(0, 0, -18f);
                targetRotations[9] = new Vector3(0, 0, -1.065f);
                targetRotations[10] = new Vector3(0, 0, 1.945f);
                targetRotations[11] = new Vector3(0, 0, -50f);
                targetRotations[12] = new Vector3(-180, -180, 178.076f);
                targetRotations[13] = new Vector3(-180, -180, 180.955f);
                break;
        }
    }

    void Start()
    {
        Thumb = transform.Find("HandRig/Wrist/Hand/Thumb");
        Thumb2 = transform.Find("HandRig/Wrist/Hand/Thumb/Thumb2");
        IndexFinger = transform.Find("HandRig/Wrist/Hand/IndexFinger");
        Index2 = transform.Find("HandRig/Wrist/Hand/IndexFinger/Index2");
        Index3 = transform.Find("HandRig/Wrist/Hand/IndexFinger/Index2/Index3");
        MiddleFinger = transform.Find("HandRig/Wrist/Hand/MiddleFinger");
        Middle2 = transform.Find("HandRig/Wrist/Hand/MiddleFinger/Middle2");
        Middle3 = transform.Find("HandRig/Wrist/Hand/MiddleFinger/Middle2/Middle3");
        RingFinger = transform.Find("HandRig/Wrist/Hand/RingFinger");
        Ring2 = transform.Find("HandRig/Wrist/Hand/RingFinger/Ring2");
        Ring3 = transform.Find("HandRig/Wrist/Hand/RingFinger/Ring2/Ring3");
        LittleFinger = transform.Find("HandRig/Wrist/Hand/LittleFinger");
        Little2 = transform.Find("HandRig/Wrist/Hand/LittleFinger/Little2");
        Little3 = transform.Find("HandRig/Wrist/Hand/LittleFinger/Little2/Little3");

        bones = new Transform[] { Thumb, Thumb2, IndexFinger, Index2, Index3, MiddleFinger, Middle2, Middle3, RingFinger, Ring2, Ring3, LittleFinger, Little2, Little3 };

        // initialize target rotations to current bone rotations
        for (int i = 0; i < bones.Length; i++)
        {
            targetRotations[i] = bones[i].localEulerAngles;
        }
    }

    void Update()
    {
        transform.position = Camera.main.transform.position + Camera.main.transform.forward * 5f - Camera.main.transform.up;
        transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        transform.Rotate(270f, 180f, 0);
        for (int i = 0; i < bones.Length; i++)
        {
            bones[i].localRotation = Quaternion.Lerp(
                bones[i].localRotation,
                Quaternion.Euler(targetRotations[i]),
                Time.deltaTime * 5f
            );
        }
    }
}