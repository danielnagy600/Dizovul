public class ExitButton : MyButton
{
    protected async override void OnClickAsync(){
        await ButtonAnimation();
        Manager.Exit();
    }
}
