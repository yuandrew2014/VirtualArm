import cv2
import pandas as pd
import mediapipe as mp
from mediapipe.tasks import python
from mediapipe.tasks.python import vision

base_options = python.BaseOptions(model_asset_path=r'C:\Users\yuand\VirtualArm\utilities\camera\hand_landmarker.task')
options = vision.HandLandmarkerOptions(base_options=base_options, num_hands=1)
detector = vision.HandLandmarker.create_from_options(options)

cap = cv2.VideoCapture(0)
gestures = []


while True:
    ret, frame = cap.read()
    if not ret:
        break

    rgb = cv2.cvtColor(frame, cv2.COLOR_BGR2RGB)
    mp_image = mp.Image(image_format=mp.ImageFormat.SRGB, data=rgb)
    result = detector.detect(mp_image)

    # draw landmarks manually
    if result.hand_landmarks:
        for hand_landmarks in result.hand_landmarks:
            for landmark in hand_landmarks:
                x = int(landmark.x * frame.shape[1])
                y = int(landmark.y * frame.shape[0])
                cv2.circle(frame, (x, y), 5, (0, 255, 0), -1)

    cv2.imshow("Hand Tracking", frame)
    key = cv2.waitKey(1) & 0xFF
    if  key == ord('q'):
        df = pd.DataFrame(gestures)
        df.to_csv(r"C:\Users\yuand\VirtualArm\data\video_data.csv")
        break
    if key == ord('f') and result.hand_landmarks:
        for hand_landmarks in result.hand_landmarks:
            row = [l.x for l in hand_landmarks] + [l.y for l in hand_landmarks] + ["fist"]
            gestures.append(row)
            print("fist")
    if key == ord('r') and result.hand_landmarks:
        for hand_landmarks in result.hand_landmarks:
            row = [l.x for l in hand_landmarks] + [l.y for l in hand_landmarks] + ["rest"]
            gestures.append(row)
            print("rest")
    if key == ord('i') and result.hand_landmarks:
        for hand_landmarks in result.hand_landmarks:
            row = [l.x for l in hand_landmarks] + [l.y for l in hand_landmarks] + ["pinky"]
            gestures.append(row)
            print("pinky")
    if key == ord('o') and result.hand_landmarks:
        for hand_landmarks in result.hand_landmarks:
            row = [l.x for l in hand_landmarks] + [l.y for l in hand_landmarks] + ["point"]
            gestures.append(row)
            print("point")
    if key == ord('s') and result.hand_landmarks:
        for hand_landmarks in result.hand_landmarks:
            row = [l.x for l in hand_landmarks] + [l.y for l in hand_landmarks] + ["spread"]
            gestures.append(row)
            print("spread")


cap.release()
cv2.destroyAllWindows()