using System.Globalization;
using System.IO.Ports;
using UnityEngine;

public class arduinoInputManager : MonoBehaviour
{
    [SerializeField] private string serialPort;
    [SerializeField][Min(0)] private int baudrate;

    private const float OpenAttemptDelay = 5;
    private float _lastOpenAttemptTime = -OpenAttemptDelay;

    [SerializeField]
    bool activateArduinoPrint = true;
    private SafeSerial _serial;
    [SerializeField] private LightController lightController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _serial = new SafeSerial(serialPort, baudrate);
        OpenSerial();
    }

    // Update is called once per frame
    void Update()
    {
        // If the port is not open and could not be opened, we have nothing to do : return early.
        if (!_serial.IsOpen && !OpenSerial()) return;

        // Prevent blocking if no message is available as we are not doing anything else
        // Alternative solutions : set a timeout, read messages in another thread, coroutines, futures...
        if (_serial.BytesToRead <= 0) return;

        string message = _serial.ReadLine();
        if (message.Length == 0) return;

        // Trim leading and trailing whitespaces makes it easier to handle different line endings.
        // Arduino uses \r\n by default with `.println()`.
        message = message.Trim();
        parseResult(message);
    }
    // Try to open the configured serial port, rate limited by OpenAttemptDelay
    // Return if we successfully opened.
    private bool OpenSerial()
    {
        // Don't try to re-connect too often
        if (Time.time < _lastOpenAttemptTime + OpenAttemptDelay) return false;
        _lastOpenAttemptTime = Time.time;

        // Allow updating the port name in the inspector while running the game.
        _serial.PortName = serialPort;
        if (!_serial.Open())
        {
            return false;
        }

        Debug.Log($"Serial opened on {serialPort}");
        return true;
    }

    void printArduino(string message)
    {
        if (!activateArduinoPrint)
        {
            return;
        }
        Debug.Log(message);
    }


    void parseResult(string message)
    {
        var messageParts = message.Split(' ');
        var header = messageParts[0];
        var arguments = messageParts[1..];

        if (header == "JoystickPos")
        {
            if (!hasEnoughArguments(2, header, arguments))
            {
                return;
            }

            float posX, posY;

            if (float.TryParse(arguments[0], NumberStyles.Float, CultureInfo.InvariantCulture, out posX) &&
                float.TryParse(arguments[1], NumberStyles.Float, CultureInfo.InvariantCulture, out posY))
            {

                printArduino("receivedPos :" + posX.ToString() + ", " + posY.ToString());
            }
            else
            {

                printArduino("error when parsing arguments ");
            }
        }
        else if (header == "Sound")
        {
            if (!hasEnoughArguments(1, header, arguments))
            {
                return;
            }
            float volume;
            if (float.TryParse(arguments[0], NumberStyles.Float, CultureInfo.InvariantCulture, out volume))
            {
                printArduino("receivedVolume :" + volume.ToString());

            }
            else
            {

                printArduino("error when parsing arguments ");
            }

        }
    }


    bool hasEnoughArguments(int expectedArguments, string header,string[] arguments)
    {
        if(arguments.Length != expectedArguments)
        {
            printArduino("Not enough arguments for message :" + header + ", expected " + expectedArguments + " but received " + arguments.Length);
            return false;
        }
        return true;
    }


    public void SetLed(bool newState)
    {
        _serial.WriteLine(newState ? "LED ON" : "LED OFF");
    }

    private void OnDestroy()
    {
        _serial.Close();
    }
}
