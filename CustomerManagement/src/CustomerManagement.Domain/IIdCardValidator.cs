using Volo.Abp.DependencyInjection;

namespace CustomerManagement.Domain;

// 校验接口：业务规则独立成一个服务，方便替换和测试
public interface IIdCardValidator
{
    bool IsValid(string idNumber);
}

// mod 11-2 校验算法（GB 11643-1999）：18 位身份证的加权求和取模
public class IdCardValidator : IIdCardValidator, ITransientDependency
{
    private static readonly int[] Weights = { 7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2 };
    private static readonly char[] CheckCodes = { '1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2' };

    public bool IsValid(string idNumber)
    {
        if (string.IsNullOrWhiteSpace(idNumber) || idNumber.Length != 18)
        {
            return false;
        }

        idNumber = idNumber.ToUpperInvariant();
        for (var i = 0; i < 17; i++)
        {
            if (idNumber[i] < '0' || idNumber[i] > '9')
            {
                return false;
            }
        }

        var sum = 0;
        for (var i = 0; i < 17; i++)
        {
            sum += (idNumber[i] - '0') * Weights[i];
        }

        return CheckCodes[sum % 11] == idNumber[17];
    }
}
