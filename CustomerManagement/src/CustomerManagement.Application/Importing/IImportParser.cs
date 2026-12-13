using Volo.Abp.DependencyInjection;

namespace CustomerManagement.Application.Importing;

// 导入解析器的统一接口：接口继承 ITransientDependency，
// 所有实现类会被 ABP 按约定自动注册，一行注册代码都不用写
public interface IImportParser : ITransientDependency
{
    // 解析器显示名（Excel / Word / TXT）
    string Name { get; }

    // 支持的扩展名（小写、带点）
    string[] Extensions { get; }

    // 解析文件流，返回行数据 + 解析问题
    ImportParseResult Parse(Stream stream, string fileName);
}
