using System.Configuration;

namespace DVLD_DataAccess
{
    static class clsDataAccessSettings
    {
        static public readonly string ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
    }
}