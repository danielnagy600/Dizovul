using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContinueButton : MyButton
{
    protected async override void OnClickAsync()
    {
        await ButtonAnimation();
        Manager.ContinurPlay();
    }
}
