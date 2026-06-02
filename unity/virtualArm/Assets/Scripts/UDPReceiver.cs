using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

[System.Serializable]
class GestureMessage
{
    public string gesture;
    public float confidence;
}
public class UDPReceiver : MonoBehaviour
{
    public CanvasController canvasController;
    public HandController handController;
    UdpClient udpClient;
    IPEndPoint endPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        udpClient = new UdpClient(5005);
        endPoint = new IPEndPoint(IPAddress.Any, 5005);
        Debug.Log("UDP Receiver started on port 5005");
    }

    // Update is called once per frame
    void Update()
    {
        if (udpClient.Available > 0)
        {
            byte[] data = udpClient.Receive(ref endPoint);
            string message = Encoding.UTF8.GetString(data);
            GestureMessage msg = JsonUtility.FromJson<GestureMessage>(message);
            handController.SetGesture(msg.gesture);
            canvasController.buttonClicker(msg.gesture);
        }
        
    }
}
