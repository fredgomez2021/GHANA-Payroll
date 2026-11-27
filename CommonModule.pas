unit CommonModule;

interface

uses
  SysUtils, Forms, inifiles, Dialogs, Winsock;

  function ToConnect(const ConnTo:string): string;
  function ReadInitConn(const ConnTo:string): string;
  function GetIPFromHost(var HostName, IPaddr, WSAErr: string): Boolean;

  function ReadInitConn_Snacks(const ConnTo:string): string;
  function ReadInitConn_ESS(const ConnTo:string): string;

var
  ActiveUserId : String;
  ActiveUserName : String;
  sVersion : String;

  //log file variables
  varUser, varModule, varCommand, varTable, varId, varFieldName : String;
  varDate, varDate1, varPIN1, varPrevValue, varNewValue, varRemarks : String;

implementation

function ToConnect(const ConnTo:string): string;
var
  IniFile : TMemIniFile;
begin
  IniFile := TMemIniFile.Create('AppIniFile.ini');
  Result := IniFile.ReadString('ToConn','strConn',ConnTo);
end;

function ReadInitConn(const ConnTo:string): string;
var
  IniFile : TMemIniFile;
  ConnTo2, strConn, sCorrectDir : string;
begin
  sCorrectDir := ExtractFilePath(ParamStr(0));
  SetCurrentDir(sCorrectDir);

  IniFile := nil;

  try
    if (FileExists('AppIniFile.ini')) then
    begin
      IniFile := TMemIniFile.Create('AppIniFile.ini');
      ConnTo2 := 'Conn2';

      strConn :=  'Provider=' + IniFile.ReadString(ConnTo2, 'Provider','') +
             'Password =sql2026*gh;' +
             'Persist Security Info=' + IniFile.ReadString(ConnTo2,'Persist Security Info','') +
             'User ID=' + IniFile.ReadString(ConnTo2,'User ID','') +
             'Initial Catalog=' + IniFile.ReadString(ConnTo2,'Initial Catalog','') +
             'Data Source=' + IniFile.ReadString(ConnTo2,'Data Source','');

      sVersion := IniFile.ReadString(ConnTo2,'Version','');
      Result := strConn;

    end;
  finally
    IniFile.Free;
  end;
end;

function ReadInitConn_Snacks(const ConnTo:string): string;
var
  IniFile : TMemIniFile;
  ConnToSnacks, strConn, sCorrectDir : string;
begin
  sCorrectDir := ExtractFilePath(ParamStr(0));
  SetCurrentDir(sCorrectDir);

  IniFile := nil;
  
  try
    if (FileExists('AppIniFile.ini')) then
    begin
      IniFile := TMemIniFile.Create('AppIniFile.ini');
      ConnToSnacks := 'ConnSnacks';

      strConn :=  'Provider=' + IniFile.ReadString(ConnToSnacks, 'Provider','') +
             'Password=sql2026*gh;' +
             'Persist Security Info=' + IniFile.ReadString(ConnToSnacks,'Persist Security Info','') +
             'User ID=' + IniFile.ReadString(ConnToSnacks,'User ID','') +
             'Initial Catalog=' + IniFile.ReadString(ConnToSnacks,'Initial Catalog','') +
             'Data Source=' + IniFile.ReadString(ConnToSnacks,'Data Source','');

      //sVersion := IniFile.ReadString(ConnToSnacks,'Version','');
      Result := strConn;

    end;
  finally
    IniFile.Free;
  end;
end;

function ReadInitConn_ESS(const ConnTo:string): string;
var
  IniFile : TMemIniFile;
  ConnToESS, strConn, sCorrectDir : string;
begin
  sCorrectDir := ExtractFilePath(ParamStr(0));
  SetCurrentDir(sCorrectDir);

  IniFile := nil;
  
  try
    if (FileExists('AppIniFile.ini')) then
    begin
      IniFile := TMemIniFile.Create('AppIniFile.ini');
      ConnToESS := 'ConnESS';

      strConn :=  'Provider=' + IniFile.ReadString(ConnToESS, 'Provider','') +
             'Password=sql2026*gh;' +
             'Persist Security Info=' + IniFile.ReadString(ConnToESS,'Persist Security Info','') +
             'User ID=' + IniFile.ReadString(ConnToESS,'User ID','') +
             'Initial Catalog=' + IniFile.ReadString(ConnToESS,'Initial Catalog','') +
             'Data Source=' + IniFile.ReadString(ConnToESS,'Data Source','');

      Result := strConn;

    end;
  finally
    IniFile.Free;
  end;
end;

function GetIPFromHost(var HostName, IPaddr, WSAErr: string): Boolean;
type
  Name = array[0..100] of Char;
  PName = ^Name;
var
  HEnt: pHostEnt;
  HName: PName;
  WSAData: TWSAData;
  i: Integer;
begin 
  Result := False;     
  if WSAStartup($0101, WSAData) <> 0 then begin 
    WSAErr := 'Winsock is not responding."'; 
    Exit;
  end; 
  IPaddr := ''; 
  New(HName); 
  if GetHostName(HName^, SizeOf(Name)) = 0 then
  begin 
    HostName := StrPas(HName^); 
    HEnt := GetHostByName(HName^); 
    for i := 0 to HEnt^.h_length - 1 do 
     IPaddr :=
      Concat(IPaddr,
      IntToStr(Ord(HEnt^.h_addr_list^[i])) + '.'); 
    SetLength(IPaddr, Length(IPaddr) - 1); 
    Result := True; 
  end
  else begin 
   case WSAGetLastError of
    WSANOTINITIALISED:WSAErr:='WSANotInitialised'; 
    WSAENETDOWN      :WSAErr:='WSAENetDown'; 
    WSAEINPROGRESS   :WSAErr:='WSAEInProgress'; 
   end; 
  end; 
  Dispose(HName); 
  WSACleanup; 
end;

end.
