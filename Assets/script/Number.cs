using UnityEngine;

public class Number : MonoBehaviour
{
    int Number1 = 10;
    int Number2 = 7;
   
    void Start()
    {
        Debug.Log("hello..");
        Debug.Log(Number1);
        Debug.Log(Number2);
        int Result = Number1 + Number2;
        Debug.Log(Result);

        int Result1 = Number1 - Number2;
        Debug.Log(Result1);
        int Result2 = Number1 * Number2;
        Debug.Log(Result2);
        int Result3 = Number1 / Number2;
        Debug.Log(Result3);
        int Result4 = Number1 % Number2;
        Debug.Log(Result4);

        bool hasil1 = ((1287 * 14+529)>(63*55*5)) && !(21<10);
        Debug.Log(hasil1);

        int temp = Number1;
        Number1 = Number2;
        Number2 = temp;

        Debug.Log(Number1);
        Debug.Log(Number2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
