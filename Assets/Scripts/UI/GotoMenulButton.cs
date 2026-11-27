using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GotoMenulButton : MyButton
{
    protected async override void OnClickAsync()
    {
        await ButtonAnimation();
        Manager.GotoMenu();
    }
}
