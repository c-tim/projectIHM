using UnityEngine;

public class Instructions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*Connecter le joystick et le big sound
         * COnnecter 5V et GND a + et - du breadboard
         Joystick:  GND	   – dans breadboard
                    +5V	   + dans breadboard
                    VRx	   Pin A0
                    VRy	   Pin A1
                    SW     Pin 2

        Big Sound : G  	   – dans breadboard
                    +	   + dans breadboard
                    A0     Pin A2
                    D0     Rien
         
         */

    }

    // Update is called once per frame
    void Update()
    {

        /*
         // TEST ONLY: checks the joystick and the sound sensor in the Serial Monitor.
//
// Wiring:
//   Joystick  GND -> GND      +5V -> 5V      VRx -> A0      VRy -> A1      SW -> D2
//   Sound     G   -> GND      +   -> 5V      AO  -> A2

const int PIN_JOY_X = A0;
const int PIN_JOY_Y = A1;
const int PIN_JOY_BUTTON = 2;
const int PIN_SOUND = A2;

void setup()
{
  Serial.begin(115200);
  pinMode(PIN_JOY_BUTTON, INPUT_PULLUP);
  Serial.println("Arduino test started");
}

void loop()
{
  // Sound loudness = highest minus lowest reading over 50 ms
  int soundMin = 1023;
  int soundMax = 0;
  unsigned long start = millis();
  while (millis() - start < 50)
  {
    int s = analogRead(PIN_SOUND);
    if (s < soundMin) soundMin = s;
    if (s > soundMax) soundMax = s;
  }
  int sound = soundMax - soundMin;

  int x = analogRead(PIN_JOY_X);
  int y = analogRead(PIN_JOY_Y);
  bool pressed = digitalRead(PIN_JOY_BUTTON) == LOW;

  // Where the joystick is pointing
  String direction = "center";
  if (x < 300) direction = "LEFT";
  else if (x > 700) direction = "RIGHT";
  if (y < 300) direction += " + UP";
  else if (y > 700) direction += " + DOWN";

  Serial.print("X: ");
  Serial.print(x);
  Serial.print("  Y: ");
  Serial.print(y);
  Serial.print("  (");
  Serial.print(direction);
  Serial.print(")  Button: ");
  Serial.print(pressed ? "PRESSED" : "-");
  Serial.print("  Sound: ");
  Serial.print(sound);
  Serial.print("  ");

  // A small bar so loud sounds are easy to see
  for (int i = 0; i < sound / 5 && i < 40; i++)
    Serial.print('#');

  Serial.println();
  delay(100);
}
         
         
         
         */


    }
}
