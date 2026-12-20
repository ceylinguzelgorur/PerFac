; PerFac kurulum betiği (Inno Setup 6.3 ve üstü).
; Önce kurulum\yayinla.ps1 çalışmalı; ikisini birden yapmak için: .\kurulum\yayinla.ps1 -Setup
; Bu dosyada parola ya da anahtar yazmaz; değerleri kurulumu yapan kişi girer.

#define AppVersion "1.0"

[Setup]
AppId={{7C5B0B0E-6B0A-4C55-9E0B-2C1F5B7E4A10}
AppName=PerFac
AppVersion={#AppVersion}
AppVerName=PerFac {#AppVersion}
AppPublisher=PerFac
VersionInfoVersion={#AppVersion}
; Kullanıcının kendi klasörüne kurulur: yönetici izni gerekmez ve parolanın yazıldığı
; appsettings.json dosyasını bilgisayardaki diğer standart kullanıcılar okuyamaz.
PrivilegesRequired=lowest
DefaultDirName={autopf}\PerFac
DefaultGroupName=PerFac
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
OutputDir=cikti
OutputBaseFilename=PerFac-Setup-{#AppVersion}
UninstallDisplayName=PerFac
UninstallDisplayIcon={app}\PerFac.exe

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "cikti\uygulama\*"; DestDir: "{app}"; Excludes: "appsettings*.json"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{group}\PerFac"; Filename: "{app}\PerFac.exe"
Name: "{group}\PerFac'i kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\PerFac"; Filename: "{app}\PerFac.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\PerFac.exe"; Description: "{cm:LaunchProgram,PerFac}"; Flags: nowait postinstall skipifsilent unchecked

[UninstallDelete]
; Kurulum sırasında üretildiği için dosya listesinde yoktur; parola bilgisayarda kalmasın.
Type: files; Name: "{app}\appsettings.json"

[Code]
var
  KeepPage: TInputOptionWizardPage;
  DatabasePage, OptionsPage: TInputQueryWizardPage;

function SettingsPath: String;
begin
  Result := AddBackslash(WizardDirValue) + 'appsettings.json';
end;

{ Sessiz kurulum: PerFac-Setup-1.0.exe /VERYSILENT /SUPPRESSMSGBOXES /AYARLAR="C:\yol\ayarlar.ini"
  Parola komut satırında ve kurulum günlüğünde görünmesin diye dosyadan okunur. Dosyada PerFac
  bölümünün altında şu satırlar olur: Sunucu= Port= Veritabani= Kullanici= Parola= GeciciSifre= GeminiAnahtari= }
procedure LoadAnswers;
var
  FileName: String;
begin
  FileName := ExpandConstant('{param:AYARLAR|}');
  if FileName = '' then
    Exit;
  DatabasePage.Values[0] := GetIniString('PerFac', 'Sunucu', DatabasePage.Values[0], FileName);
  DatabasePage.Values[1] := GetIniString('PerFac', 'Port', DatabasePage.Values[1], FileName);
  DatabasePage.Values[2] := GetIniString('PerFac', 'Veritabani', DatabasePage.Values[2], FileName);
  DatabasePage.Values[3] := GetIniString('PerFac', 'Kullanici', DatabasePage.Values[3], FileName);
  DatabasePage.Values[4] := GetIniString('PerFac', 'Parola', '', FileName);
  OptionsPage.Values[0] := GetIniString('PerFac', 'GeciciSifre', '', FileName);
  OptionsPage.Values[1] := GetIniString('PerFac', 'GeminiAnahtari', '', FileName);
end;

procedure InitializeWizard;
begin
  KeepPage := CreateInputOptionPage(wpSelectDir, 'Mevcut ayarlar',
    'Bu klasörde önceki kurulumun ayarları var.',
    'Veritabanı bağlantısı ve diğer ayarlar ne yapılsın?', True, False);
  KeepPage.Add('Mevcut ayarları koru');
  KeepPage.Add('Ayarları yeniden gir');
  KeepPage.SelectedValueIndex := 0;

  DatabasePage := CreateInputQueryPage(KeepPage.ID, 'Veritabanı bağlantısı',
    'PerFac verilerini MySQL 8 veritabanında saklar.',
    'MySQL bu pakete dahil değildir. Parola yalnızca bu bilgisayardaki ayar dosyasına yazılır.');
  DatabasePage.Add('Sunucu:', False);
  DatabasePage.Add('Port:', False);
  DatabasePage.Add('Veritabanı adı:', False);
  DatabasePage.Add('Kullanıcı adı:', False);
  DatabasePage.Add('Parola:', True);
  DatabasePage.Values[0] := 'localhost';
  DatabasePage.Values[1] := '3306';
  DatabasePage.Values[2] := 'perfac';
  DatabasePage.Values[3] := 'perfac_app';

  OptionsPage := CreateInputQueryPage(DatabasePage.ID, 'Program ayarları',
    'İlk giriş şifresi ve yapay zekâ anahtarı',
    'Geçici şifre, veritabanı boşsa oluşturulan "admin" hesabının ve sonradan eklenen personelin ilk şifresidir; '
    + 'ilk girişte değiştirilir. Gemini anahtarı boş bırakılırsa kural tabanlı asistan çalışır.');
  OptionsPage.Add('Geçici şifre (en az 8 karakter):', True);
  OptionsPage.Add('Gemini API anahtarı (isteğe bağlı):', True);
  LoadAnswers;
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := False;
  if PageID = KeepPage.ID then
    Result := not FileExists(SettingsPath)
  else if (PageID = DatabasePage.ID) or (PageID = OptionsPage.ID) then
    Result := FileExists(SettingsPath) and (KeepPage.SelectedValueIndex = 0);
end;

function ShowWarning(const Text: String): Boolean;
begin
  SuppressibleMsgBox(Text, mbError, MB_OK, IDOK);
  Result := False;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  Port: Integer;
begin
  Result := True;
  if CurPageID = DatabasePage.ID then
  begin
    Port := StrToIntDef(Trim(DatabasePage.Values[1]), 0);
    if (Trim(DatabasePage.Values[0]) = '') or (Trim(DatabasePage.Values[2]) = '')
      or (Trim(DatabasePage.Values[3]) = '') then
      Result := ShowWarning('Sunucu, veritabanı adı ve kullanıcı adı boş bırakılamaz.')
    else if (Port < 1) or (Port > 65535) then
      Result := ShowWarning('Port 1 ile 65535 arasında bir sayı olmalı (MySQL için genellikle 3306).')
    else if DatabasePage.Values[4] = '' then
      Result := SuppressibleMsgBox('Parola boş. Veritabanı kullanıcısının parolası yoksa devam edebilirsiniz. Devam edilsin mi?',
        mbConfirmation, MB_YESNO, IDYES) = IDYES;
  end
  else if (CurPageID = OptionsPage.ID) and (Length(OptionsPage.Values[0]) < 8) then
    Result := ShowWarning('Geçici şifre en az 8 karakter olmalı.');
end;

{ Bağlantı cümlesinde ; ya da tırnak içeren değer bozulmasın diye çift tırnağa alınır. }
function QuoteConnectionValue(Value: String): String;
begin
  StringChangeEx(Value, '"', '""', True);
  Result := '"' + Value + '"';
end;

{ Türkçe harfler de \uXXXX yazılır; böylece dosya düz ASCII olur ve kodlama sorunu çıkmaz. }
function ToJson(const Value: String): String;
var
  I, Code: Integer;
begin
  Result := '"';
  for I := 1 to Length(Value) do
  begin
    Code := Ord(Value[I]);
    if (Code < 32) or (Code > 126) or (Value[I] = '"') or (Value[I] = '\') then
      Result := Result + '\u' + Format('%.4x', [Code])
    else
      Result := Result + Value[I];
  end;
  Result := Result + '"';
end;

function CreateSettings: String;
var
  Connection: String;
begin
  Connection := 'Server=' + QuoteConnectionValue(Trim(DatabasePage.Values[0]))
    + ';Port=' + Trim(DatabasePage.Values[1])
    + ';Database=' + QuoteConnectionValue(Trim(DatabasePage.Values[2]))
    + ';User=' + QuoteConnectionValue(Trim(DatabasePage.Values[3]))
    + ';Password=' + QuoteConnectionValue(DatabasePage.Values[4]);
  Result := '{' + #13#10
    + '  "ConnectionStrings": {' + #13#10
    + '    "PerFac": ' + ToJson(Connection) + #13#10
    + '  },' + #13#10
    + '  "Seed": {' + #13#10
    + '    "TemporaryPassword": ' + ToJson(OptionsPage.Values[0]) + #13#10
    + '  },' + #13#10
    + '  "Storage": {' + #13#10
    + '    "Path": ""' + #13#10
    + '  },' + #13#10
    + '  "Gemini": {' + #13#10
    + '    "ApiKey": ' + ToJson(Trim(OptionsPage.Values[1])) + ',' + #13#10
    + '    "Model": "gemini-3.5-flash-lite"' + #13#10
    + '  }' + #13#10
    + '}' + #13#10;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep <> ssPostInstall) or ShouldSkipPage(DatabasePage.ID) then
    Exit;
  if not SaveStringToFile(ExpandConstant('{app}\appsettings.json'), CreateSettings, False) then
    SuppressibleMsgBox('Ayar dosyası yazılamadı. Kurulumu yeniden çalıştırın.', mbError, MB_OK, IDOK);
end;

procedure CurPageChanged(CurPageID: Integer);
var
  Growth: Integer;
begin
  if CurPageID <> wpFinished then
    Exit;
  WizardForm.FinishedLabel.Caption := WizardForm.FinishedLabel.Caption + #13#10#13#10
    + 'ÖNEMLİ: PerFac açılmadan önce MySQL 8 kurulu ve veritabanı oluşturulmuş olmalı.';
  { Uyarı sığsın diye yazı alanı büyür, altındaki onay kutusu aynı kadar aşağı iner. }
  Growth := WizardForm.AdjustLabelHeight(WizardForm.FinishedLabel);
  WizardForm.RunList.Top := WizardForm.RunList.Top + Growth;
  WizardForm.RunList.Height := WizardForm.RunList.Height - Growth;
end;
