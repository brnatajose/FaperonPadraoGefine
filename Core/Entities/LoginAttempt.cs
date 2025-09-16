// Core/Entities/LoginAttempt.cs
public class LoginAttempt
{
    public int Id { get; set; }
    public string IpAddress { get; set; }
    public DateTime AttemptTime { get; set; } = DateTime.Now;
    public bool Succeeded { get; set; }
}