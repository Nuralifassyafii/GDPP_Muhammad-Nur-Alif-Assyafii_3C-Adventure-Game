using UnityEngine;

public class Jump : InputAbstract
{
    private void Update()
    {
        checkKey(KeyCode.Space);
    }

    public override void checkKey(KeyCode keyCodeName)
    {
        if (Input.GetKeyDown(keyCodeName)) {
            Debug.Log("Jump");
        }
    }
}
