namespace CustomerManagement.Domain.Shared;

// 各层共享的常量：Domain 和 Contracts 都能引用
public static class CustomerConsts
{
    public const int MaxNameLength = 50;
    public const int MaxIdNumberLength = 18;
    public const int MaxPhoneLength = 20;
}
