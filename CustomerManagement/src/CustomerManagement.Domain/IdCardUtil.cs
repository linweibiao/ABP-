namespace CustomerManagement.Domain;

// 身份证校验（mod 11-2，GB 11643-1999），写成静态工具类，哪里要用直接调
public static class IdCardUtil
{
    private static readonly int[] Weights = { 7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2 };
    private static readonly char[] CheckCodes = { '1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2' };

    public static bool IsValid(string idNumber)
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
