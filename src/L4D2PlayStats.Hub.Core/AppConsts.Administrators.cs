namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const string AdministratorFlagLetters = "abcdefghijklmnopqrstz";
    public const char AdministratorRootFlag = 'z';
    public const string AdministratorFullFlags = "abcdefghijklmn";
    public const int AdministratorFlagsMaxLength = 32;
    public const string AdministratorCustomFlag = "Custom flag {0}";
    public const string AdministratorCustomFlagDescription = "Free for plugins that ask for it.";
    public const int AdministratorImmunityMax = 100;
    public const string AdministratorSyncCommand = "sm_playstats_admins_sync";
    public const string AdministratorFileCommentPrefix = "//";
    public const string AdministratorFileTokenPattern = @"""([^""]*)""|(\S+)";
    public const char AdministratorFileImmunitySeparator = ':';
    public const char AdministratorFileGroupPrefix = '@';
}
