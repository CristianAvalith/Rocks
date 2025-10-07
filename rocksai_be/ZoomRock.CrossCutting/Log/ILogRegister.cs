namespace ZoomRock.CrossCutting.Log;

public interface ILogRegister
{
    public void LogInformation(string className, string method);
    public void LogInformation(string className);

    public void LogError(Exception exception, string className);
}
