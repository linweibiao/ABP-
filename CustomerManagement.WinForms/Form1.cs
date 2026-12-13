using System.Net.Http.Json;

namespace CustomerManagement.WinForms;

public partial class Form1 : Form
{
    // ABP 接口根地址（先启动 API 项目再打开本程序）
    private const string ApiBase = "http://localhost:5011";

    private static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri(ApiBase),
        Timeout = TimeSpan.FromSeconds(30)
    };

    public Form1()
    {
        InitializeComponent();
    }

    // 窗体加载时自动查一次
    private async void Form1_Load(object sender, EventArgs e)
    {
        await LoadListAsync();
    }

    // 查询按钮
    private async void btnQuery_Click(object sender, EventArgs e)
    {
        await LoadListAsync();
    }

    // 刷新按钮
    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        txtFilter.Clear();
        await LoadListAsync();
    }

    // 从后端拉列表并填到表格
    private async Task LoadListAsync()
    {
        try
        {
            var filter = txtFilter.Text.Trim();
            var url = "/api/app/customer?MaxResultCount=100";
            if (filter.Length > 0)
            {
                url += "&Filter=" + Uri.EscapeDataString(filter);
            }

            var page = await Client.GetFromJsonAsync<PagedResult<CustomerDto>>(url);

            dgv.Rows.Clear();
            if (page?.Items != null)
            {
                foreach (var c in page.Items)
                {
                    var rowIndex = dgv.Rows.Add(c.Name, c.IdNumber, c.Phone, c.Remark, c.CreationTime.ToString("yyyy-MM-dd HH:mm"));
                    dgv.Rows[rowIndex].Tag = c.Id;   // 把主键藏在行里，修改/删除时用
                }
            }

            lblStatus.Text = $"共 {page?.TotalCount ?? 0} 条客户";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "加载失败";
            MessageBox.Show(
                "连不上服务：" + ex.Message + "\r\n\r\n请先启动 API 项目（在 CustomerManagement 目录执行 dotnet run）",
                "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // 双击表格行 → 回填到录入区
    private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        txtName.Text = dgv.Rows[e.RowIndex].Cells[colName.Index].Value?.ToString() ?? "";
        txtIdNumber.Text = dgv.Rows[e.RowIndex].Cells[colIdNumber.Index].Value?.ToString() ?? "";
        txtPhone.Text = dgv.Rows[e.RowIndex].Cells[colPhone.Index].Value?.ToString() ?? "";
        txtRemark.Text = dgv.Rows[e.RowIndex].Cells[colRemark.Index].Value?.ToString() ?? "";
        lblStatus.Text = "已回填，修改后点「修改」即可保存";
    }

    // 取当前选中行的主键
    private Guid? SelectedId()
    {
        return dgv.CurrentRow?.Tag as Guid?;
    }

    // 新增按钮
    private async void btnAdd_Click(object sender, EventArgs e)
    {
        if (!TryBuildInput(out var dto))
        {
            return;
        }

        try
        {
            var resp = await Client.PostAsJsonAsync("/api/app/customer", dto);
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(await ReadErrorAsync(resp));
            }

            lblStatus.Text = "新增成功";
            ClearForm();
            await LoadListAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // 修改按钮
    private async void btnUpdate_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("请先在列表里选中要修改的客户（或双击回填）", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!TryBuildInput(out var dto))
        {
            return;
        }

        try
        {
            var resp = await Client.PutAsJsonAsync($"/api/app/customer/{id}", dto);
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(await ReadErrorAsync(resp));
            }

            lblStatus.Text = "修改成功";
            await LoadListAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // 删除按钮
    private async void btnDelete_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null)
        {
            MessageBox.Show("请先在列表里选中要删除的客户", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("确定删除选中的客户吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var resp = await Client.DeleteAsync($"/api/app/customer/{id}");
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(await ReadErrorAsync(resp));
            }

            lblStatus.Text = "删除成功";
            ClearForm();
            await LoadListAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // 清空按钮
    private void btnClearForm_Click(object sender, EventArgs e)
    {
        ClearForm();
        lblStatus.Text = "已清空录入区";
    }

    // 导入按钮：弹出格式下拉菜单
    private void btnImport_Click(object sender, EventArgs e)
    {
        cmsImport.Show(btnImport, new Point(0, btnImport.Height));
    }

    // 菜单：导入 Excel
    private async void miImportExcel_Click(object sender, EventArgs e)
    {
        await PickAndImportAsync("Excel 文件 (*.xlsx)|*.xlsx");
    }

    // 菜单：导入 Word
    private async void miImportWord_Click(object sender, EventArgs e)
    {
        await PickAndImportAsync("Word 文件 (*.docx)|*.docx");
    }

    // 菜单：导入 TXT / CSV
    private async void miImportTxt_Click(object sender, EventArgs e)
    {
        await PickAndImportAsync("文本文件 (*.txt;*.csv)|*.txt;*.csv");
    }

    // 选文件 → 上传后端 → 弹导入结果
    private async Task PickAndImportAsync(string filter)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "选择要导入的文件",
            Filter = filter + "|所有文件 (*.*)|*.*"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        lblStatus.Text = "正在导入…";

        try
        {
            var result = await UploadFileAsync(dialog.FileName);

            if (result.Failures.Count == 0)
            {
                MessageBox.Show($"导入完成：成功 {result.SuccessCount} 条。",
                    "导入成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var lines = new List<string>();
                foreach (var f in result.Failures.Take(10))
                {
                    lines.Add($"第 {f.Row} 行：{f.Name} {f.IdNumber} —— {f.Reason}");
                }

                if (result.Failures.Count > 10)
                {
                    lines.Add($"…还有 {result.Failures.Count - 10} 条失败，请检查文件后重试");
                }

                MessageBox.Show(
                    $"导入完成：成功 {result.SuccessCount} 条，失败 {result.Failures.Count} 条。\r\n\r\n" +
                    string.Join("\r\n", lines),
                    "导入结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            await LoadListAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    // multipart 上传文件到后端导入接口
    private static async Task<ImportResultDto> UploadFileAsync(string path)
    {
        using var form = new MultipartFormDataContent();
        await using var fileStream = File.OpenRead(path);
        var fileContent = new StreamContent(fileStream);
        form.Add(fileContent, "file", Path.GetFileName(path));

        var resp = await Client.PostAsync("/api/app/customer-file/import", form);
        if (!resp.IsSuccessStatusCode)
        {
            throw new Exception(await ReadErrorAsync(resp));
        }

        return await resp.Content.ReadFromJsonAsync<ImportResultDto>() ?? new ImportResultDto();
    }

    // 校验录入并组装请求数据
    private bool TryBuildInput(out CreateUpdateCustomerDto dto)
    {
        dto = new CreateUpdateCustomerDto
        {
            Name = txtName.Text.Trim(),
            IdNumber = txtIdNumber.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            Remark = txtRemark.Text.Trim()
        };

        if (dto.Name.Length == 0)
        {
            MessageBox.Show("姓名不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (dto.IdNumber.Length == 0)
        {
            MessageBox.Show("身份证号不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        txtName.Clear();
        txtIdNumber.Clear();
        txtPhone.Clear();
        txtRemark.Clear();
    }

    // 把后端返回的 ABP 错误信息读出来（比如“身份证号格式不正确”）
    private static async Task<string> ReadErrorAsync(HttpResponseMessage resp)
    {
        try
        {
            var err = await resp.Content.ReadFromJsonAsync<AbpErrorResponse>();
            return err?.Error?.Message ?? $"服务器返回 {(int)resp.StatusCode}";
        }
        catch
        {
            return $"服务器返回 {(int)resp.StatusCode}";
        }
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show(ex.Message, "操作失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

// ============ 与后端接口对应的数据类 ============

public class PagedResult<T>
{
    public int TotalCount { get; set; }
    public List<T>? Items { get; set; }
}

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string IdNumber { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Remark { get; set; } = "";
    public DateTime CreationTime { get; set; }
}

public class CreateUpdateCustomerDto
{
    public string Name { get; set; } = "";
    public string IdNumber { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Remark { get; set; } = "";
}

public class AbpErrorResponse
{
    public AbpErrorBody? Error { get; set; }

    public class AbpErrorBody
    {
        public string? Message { get; set; }
    }
}

// 导入接口返回的结果
public class ImportResultDto
{
    public int SuccessCount { get; set; }
    public List<ImportFailureDto> Failures { get; set; } = new();
}

public class ImportFailureDto
{
    public int Row { get; set; }
    public string Name { get; set; } = "";
    public string IdNumber { get; set; } = "";
    public string Reason { get; set; } = "";
}
