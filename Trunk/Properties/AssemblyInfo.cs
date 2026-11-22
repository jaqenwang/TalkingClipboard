using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following 
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("TalkingClipboard")]
[assembly: AssemblyDescription("TTS")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("joe")]
[assembly: AssemblyProduct("TalkingClipboard")]
[assembly: AssemblyCopyright("Copyright ©  2013")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible 
// to COM components.  If you need to access a type in this assembly from 
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("0312b131-4fd4-453e-ac49-1e5afd7e7473")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version 
//      Build Number
//      Revision
//
// You can specify all the values or you can default the Build and Revision Numbers 
// by using the '*' as shown below:
// 注意：这里必须固定版本号，不能用通配符（例如 1.0.0.*）。
// .NET Framework 的 user.config 路径形如
//   %LOCALAPPDATA%\<Company>\<Product>_<hash>\<AssemblyVersion>\user.config
// 通配符会让每次编译得到不同的版本号，于是每次重新编译后所有用户设置
// （语速、音量、语音、主题…）都会指向一份新的空配置，看起来就是「记不住」。
// 需要迁移旧版本设置时，由 Program.Main 里的 Settings.Upgrade() 负责。
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
