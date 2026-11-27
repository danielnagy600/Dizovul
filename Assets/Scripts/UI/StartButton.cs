using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class StartButton : MyButton
{
    protected async override void OnClickAsync()
    {
        await ButtonAnimation();
        Manager.StartGame();

    }
}
