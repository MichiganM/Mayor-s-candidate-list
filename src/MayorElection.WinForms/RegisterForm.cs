using MayorElection.Services;
using MayorElection.Services.DTOs;
using MayorElection.WinForms.Ui;
using Microsoft.Extensions.Logging;
using U = MayorElection.WinForms.Ui.Ui;

namespace MayorElection.WinForms;

public sealed class RegisterForm : ServiceForm
{
    public RegisterForm(AuthService auth, ILogger<RegisterForm> logger) : base(logger)
    {
        Text = "Регистрация пользователя"; ClientSize = new Size(1120, 730);
        MinimumSize = new Size(1020, 690);
        var login = U.Input(); login.MaxLength = 64;
        var password = U.Input(true); var confirmation = U.Input(true);
        var fields = U.Fields();
        U.Field(fields, "Логин", login); U.Field(fields, "Пароль", password);
        U.Field(fields, "Повтор пароля", confirmation);
        U.Field(fields, "Требования", new Label { Text = "Логин: 3–64 символа (латиница, цифры, _, ., -).\nПароль: 12–128 символов, заглавная и строчная\nбуквы, цифра и специальный символ.", AutoSize = true });
        ValidationField("UserName", login); ValidationField("Password", password);
        ValidationField("ConfirmPassword", confirmation);
        var save = U.Button("Создать пользователя");
        var cancel = U.Button("Отмена"); cancel.DialogResult = DialogResult.Cancel;
        save.Click += async (_, _) => await RunAsync(async () =>
        {
            await auth.RegisterAsync(new RegisterRequest(login.Text, password.Text, confirmation.Text));
            password.Clear(); confirmation.Clear();
            DarkDialog.Show(this, "Пользователь создан. Теперь войдите с новым логином.", "Регистрация");
            DialogResult = DialogResult.OK;
        });
        var content = new Panel { Dock = DockStyle.Fill, BackColor = DarkTheme.Surface };
        content.Controls.Add(fields); content.Controls.Add(U.Actions(save, cancel));
        Body.Controls.Add(U.AuthLayout(content, "Новый пользователь", "Создайте учётную запись для работы с выборами."));
        save.BackColor = DarkTheme.Accent; save.ForeColor = DarkTheme.Background;
        AcceptButton = save; CancelButton = cancel;
    }
}
