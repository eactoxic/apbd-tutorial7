namespace ComputerApi.DTOs;

public class PcComponentsDto
{
    public string ComponentCode { get; set; } = null!;
    public string ComponentName { get; set; } = null!;
    public int Amount { get; set; }
}
