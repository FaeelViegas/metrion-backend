using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Globalization;
using System.Reflection;
using ProdM.Database.Context;
using ProdM.Domain.Entity.User;
using ProdM.Domain.Interface;

namespace ProdM.Database.Repository.Base;

public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    public virtual async Task<List<T>> Get(int accountId)
    {
        string tableName = typeof(T).Name;
        string sql = $@"SELECT * FROM ""{tableName}""";

        PropertyInfo field = Activator.CreateInstance<T>().GetType().GetProperty("AccountId");
        if (field != null)
        {
            sql += $@" WHERE ""AccountId"" = {accountId}";
        }

        DataTable dt = await PostgresContext.GetSql(sql);
        return PopularList(Activator.CreateInstance<T>(), dt);
    }

    public virtual async Task<T> GetById(int accountId, int id)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        string tableName = typeof(T).Name;
        string fieldWhere = "";
        string sql = $@"SELECT * FROM ""{tableName}""";

        foreach (var property in properties)
        {
            var keyAttribute = property.GetCustomAttribute(typeof(KeyAttribute));
            if (keyAttribute != null)
            {
                if (fieldWhere != "")
                    fieldWhere += $@" AND ""{property.Name}"" = {id}";
                else
                    fieldWhere = $@"""{property.Name}"" = {id}";
            }
        }

        PropertyInfo field = Activator.CreateInstance<T>().GetType().GetProperty("AccountId");
        if (field != null)
        {
            if (fieldWhere != "")
                fieldWhere += $@" AND ""AccountId"" = {accountId}";
            else
                fieldWhere = $@"""AccountId"" = {accountId}";
        }

        sql += $@" WHERE {fieldWhere}";

        DataTable dt = await PostgresContext.GetSql(sql);

        if (dt != null && dt.Rows.Count > 0)
        {
            return Popular(Activator.CreateInstance<T>(), dt.Rows[0]);
        }

        return null;
    }

    public virtual async Task<List<T>> GetRecords(int accountId, string fieldSearch, string text)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        string tableName = typeof(T).Name;
        string sql = $@"SELECT * FROM ""{tableName}""";
        string where = " WHERE ";

        PropertyInfo field = Activator.CreateInstance<T>().GetType().GetProperty(fieldSearch);
        switch (Type.GetTypeCode(field.GetMethod.ReturnType))
        {
            case TypeCode.Int32:
            case TypeCode.Double:
            case TypeCode.Decimal:
                where += $@"""{fieldSearch}"" = {text}";
                break;
            case TypeCode.String:
                where += $@"UPPER(""{fieldSearch}"") LIKE UPPER('%{text}%')";
                break;
            case TypeCode.DateTime:
                DateTime dtFilter = Convert.ToDateTime(text);
                where += $@"DATE_PART('year', ""{fieldSearch}"") = {dtFilter.Year} " +
                         $@"AND DATE_PART('month', ""{fieldSearch}"") = {dtFilter.Month} " +
                         $@"AND DATE_PART('day', ""{fieldSearch}"") = {dtFilter.Day}";
                break;
        }

        field = Activator.CreateInstance<T>().GetType().GetProperty("AccountId");
        if (field != null)
        {
            where += $@" AND ""AccountId"" = {accountId}";
        }

        DataTable dt = await PostgresContext.GetSql(sql + where);
        return PopularList(Activator.CreateInstance<T>(), dt);
    }

    public virtual async Task<T> Post(int accountId, int userId, T obj)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        string tableName = typeof(T).Name;
        string fields = "";
        string values = "";
        int insertedId = 0;

        for (int i = 0; i < properties.Length; i++)
        {
            PropertyInfo field = obj.GetType().GetProperty(properties[i].Name);

            var notMappedAttribute = field.GetCustomAttribute(typeof(NotMappedAttribute));
            var keyAttribute = field.GetCustomAttribute(typeof(KeyAttribute));

            // Pular NotMapped fields e Primary Keys (SERIAL vai auto incrementar)
            if (notMappedAttribute != null || keyAttribute != null)
                continue;

            Type propertyType = field.PropertyType;
            if (Nullable.GetUnderlyingType(propertyType) != null)
            {
                propertyType = Nullable.GetUnderlyingType(propertyType);
            }

            if (field.GetValue(obj) != null)
            {
                switch (Type.GetTypeCode(propertyType))
                {
                    case TypeCode.Int32:
                        if (field.Name.ToUpper() == "USERID")
                        {
                            fields += $@", ""{field.Name}""";
                            values += $", {userId}";
                        }
                        else if (field.Name.ToUpper() == "ACCOUNTID")
                        {
                            var valueInt = field.GetValue(obj).ToString();
                            fields += $@", ""{field.Name}""";
                            if (int.TryParse(valueInt, out int v) && v > 0)
                                values += $", {valueInt}";
                            else
                                values += $", {accountId}";
                        }
                        else
                        {
                            var valueInt = field.GetValue(obj).ToString();
                            if (int.TryParse(valueInt, out int v) && v >= 0)
                            {
                                fields += $@", ""{field.Name}""";
                                values += $", {valueInt}";
                            }
                        }

                        break;

                    case TypeCode.Double:
                        var valueDouble = field.GetValue(obj).ToString();
                        if (double.TryParse(valueDouble, out double vd) && vd > 0)
                        {
                            fields += $@", ""{field.Name}""";
                            values += $", {valueDouble.Replace(",", ".")}";
                        }

                        break;

                    case TypeCode.Decimal:
                        var valueDec = field.GetValue(obj).ToString();
                        if (decimal.TryParse(valueDec, out decimal vdec))
                        {
                            fields += $@", ""{field.Name}""";
                            values += $", {vdec.ToString(CultureInfo.InvariantCulture)}";
                        }

                        break;

                    case TypeCode.String:
                        var valueStr = field.GetValue(obj).ToString();
                        if (!string.IsNullOrEmpty(valueStr))
                        {
                            fields += $@", ""{field.Name}""";
                            values += $", '{valueStr.Replace("'", "''")}'";
                        }

                        break;

                    case TypeCode.DateTime:
                        if (field.Name == "CreateDate" || field.Name == "ChangeDate")
                        {
                            fields += $@", ""{field.Name}""";
                            values += $", '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'";
                        }
                        else
                        {
                            var valueDt = field.GetValue(obj);
                            if (valueDt != null)
                            {
                                DateTime dt = Convert.ToDateTime(valueDt);
                                fields += $@", ""{field.Name}""";
                                values += $", '{dt:yyyy-MM-dd HH:mm:ss}'::timestamp";
                            }
                        }

                        break;
                }
            }
        }

        if (string.IsNullOrEmpty(fields))
            return null;

        string primaryKeyField = GetPrimaryKeyFieldName();

        string vSQL = $@"INSERT INTO ""{tableName}"" ({fields.Substring(2)}) 
                           VALUES ({values.Substring(2)}) 
                           RETURNING ""{primaryKeyField}""";

        DataTable result = await PostgresContext.GetSql(vSQL);

        if (result != null && result.Rows.Count > 0)
        {
            insertedId = Convert.ToInt32(result.Rows[0][0]);

            if (tableName.ToUpper() == "ACCOUNT")
                accountId = insertedId;

            return await GetById(accountId, insertedId);
        }

        return null;
    }

    public virtual async Task<T> Put(int accountId, int userId, T obj)
    {
        try
        {
            PropertyInfo[] properties = typeof(T).GetProperties();
            string tableName = typeof(T).Name;
            string fields = "";
            string fieldWhere = "";

            foreach (var property in properties)
            {
                var keyAttribute = property.GetCustomAttribute(typeof(KeyAttribute));
                if (keyAttribute != null)
                {
                    if (Type.GetTypeCode(property.GetMethod.ReturnType) == TypeCode.String)
                        fieldWhere +=
                            $@" AND ""{property.Name}"" = '{obj.GetType().GetProperty(property.Name).GetValue(obj)}'";
                    else
                        fieldWhere +=
                            $@" AND ""{property.Name}"" = {obj.GetType().GetProperty(property.Name).GetValue(obj)}";
                }
            }

            for (int i = 0; i < properties.Length; i++)
            {
                PropertyInfo field = obj.GetType().GetProperty(properties[i].Name);
                var notMappedAttribute = field.GetCustomAttribute(typeof(NotMappedAttribute));
                var keyAttribute = field.GetCustomAttribute(typeof(KeyAttribute));
                
                if (notMappedAttribute != null || keyAttribute != null)
                    continue;

                Type propertyType = field.PropertyType;
                if (Nullable.GetUnderlyingType(propertyType) != null)
                {
                    propertyType = Nullable.GetUnderlyingType(propertyType);
                }

                if (field.GetValue(obj) != null)
                {
                    switch (Type.GetTypeCode(propertyType))
                    {
                        case TypeCode.Int32:
                            if (field.Name.ToUpper() == "USERID")
                            {
                                fields += $@", ""{field.Name}"" = {userId}";
                            }
                            else if (field.Name.ToUpper() == "ACCOUNTID")
                            {
                                var valueInt = field.GetValue(obj).ToString();
                                if (int.TryParse(valueInt, out int v) && v > 0)
                                    fields += $@", ""{field.Name}"" = {valueInt}";
                                else
                                    fields += $@", ""{field.Name}"" = {accountId}";
                            }
                            else
                            {
                                var valueInt = field.GetValue(obj).ToString();
                                if (int.TryParse(valueInt, out int v))
                                {
                                    if (v >= 0)
                                        fields += $@", ""{field.Name}"" = {valueInt}";
                                    else
                                        fields += $@", ""{field.Name}"" = NULL";
                                }
                            }

                            break;

                        case TypeCode.Double:
                            var valueDouble = field.GetValue(obj).ToString();
                            if (double.TryParse(valueDouble, out double vd))
                            {
                                if (vd > 0)
                                    fields += $@", ""{field.Name}"" = {valueDouble.Replace(",", ".")}";
                                else
                                    fields += $@", ""{field.Name}"" = NULL";
                            }

                            break;

                        case TypeCode.Decimal:
                            var valueDec = field.GetValue(obj)?.ToString();
                            if (!string.IsNullOrEmpty(valueDec) &&
                                decimal.TryParse(valueDec, out decimal vdec))
                            {
                                fields +=
                                    $@", ""{field.Name}"" = {vdec.ToString(CultureInfo.InvariantCulture)}";
                            }
                            else
                            {
                                fields += $@", ""{field.Name}"" = NULL";
                            }

                            break;

                        case TypeCode.String:
                            var valueStr = field.GetValue(obj)?.ToString();
                            if (!string.IsNullOrEmpty(valueStr))
                                fields += $@", ""{field.Name}"" = '{valueStr.Replace("'", "''")}'";
                            else
                                fields += $@", ""{field.Name}"" = NULL";
                            break;

                        case TypeCode.DateTime:
                            var value = field.GetValue(obj);
                            if (value != null)
                            {
                                var valueDt = Convert.ToDateTime(value);
                                switch (field.Name)
                                {
                                    case "CreateDate":
                                        break;
                                    case "ChangeDate":
                                        fields +=
                                            $@", ""{field.Name}"" = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'";
                                        break;
                                    default:
                                        fields += $@", ""{field.Name}"" = '{valueDt:yyyy-MM-dd HH:mm:ss}'::timestamp";
                                        break;
                                }
                            }
                            else
                            {
                                fields += $@", ""{field.Name}"" = NULL";
                            }

                            break;
                    }
                }
                else
                {
                    fields += $@", ""{field.Name}"" = NULL";
                }
            }

            if (string.IsNullOrEmpty(fieldWhere))
            {
                PropertyInfo prop = obj.GetType().GetProperty("SentMailId");
                if (prop != null)
                {
                    var value = prop.GetValue(obj);
                    fieldWhere = $@" AND ""SentMailId"" = {value}";
                }
            }

            string vSQL = $@"UPDATE ""{tableName}"" SET {fields.Substring(2)} WHERE {fieldWhere.Substring(5)}";
            int r = await PostgresContext.ExecuteSql(vSQL);

            if (r > 0)
            {
                vSQL = $@"SELECT * FROM ""{tableName}"" WHERE {fieldWhere.Substring(5)}";
                DataTable dt = await PostgresContext.GetSql(vSQL);
                return PopularRecord(Activator.CreateInstance<T>(), dt);
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Falha ao atualizar registro: " + ex.Message);
            return null;
        }
    }

    public async Task<int> Delete(int accountId, int id)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        string tableName = typeof(T).Name;
        string fieldWhere = "";

        foreach (var property in properties)
        {
            var keyAttribute = property.GetCustomAttribute(typeof(KeyAttribute));
            if (keyAttribute != null)
                fieldWhere += $@" AND ""{property.Name}"" = {id}";
        }

        Users userses = new Users();
        UserRepository repository = new UserRepository();
        userses = await repository.GetByAccount(accountId);

        PropertyInfo field = Activator.CreateInstance<T>().GetType().GetProperty("AccountId");
        if (field != null && userses.Master != 1)
        {
            fieldWhere += $@" AND ""AccountId"" = {accountId}";
        }

        string vSQL = $@"DELETE FROM ""{tableName}"" WHERE {fieldWhere.Substring(5)}";
        return await PostgresContext.ExecuteSql(vSQL);
    }

    private string GetPrimaryKeyFieldName()
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        foreach (var property in properties)
        {
            var keyAttribute = property.GetCustomAttribute(typeof(KeyAttribute));
            if (keyAttribute != null)
                return property.Name;
        }

        return "Id"; // Fallback
    }

    public T PopularRecord(T obj, DataTable dt)
    {
        if (dt != null && dt.Rows.Count > 0)
        {
            return Popular(obj, dt.Rows[0]);
        }

        obj = default(T);
        obj = Activator.CreateInstance<T>();
        return obj;
    }

    private T Popular(T obj, DataRow item)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        obj = default(T);
        obj = Activator.CreateInstance<T>();

        foreach (var propertyInfo in properties)
        {
            var keyAttribute = propertyInfo.GetCustomAttribute(typeof(NotMappedAttribute));
            if (keyAttribute == null)
            {
                try
                {
                    if (item[propertyInfo.Name].ToString() != string.Empty)
                        obj.GetType().GetProperty(propertyInfo.Name).SetValue(obj, item[propertyInfo.Name]);
                }
                catch (Exception e)
                {
                    Console.WriteLine(propertyInfo.Name + ": " + e.Message);
                }
            }
        }

        return obj;
    }

    public List<T> PopularList(T obj, DataTable dt)
    {
        PropertyInfo[] properties = typeof(T).GetProperties();
        List<T> list = new List<T>();

        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (DataRow item in dt.Rows)
            {
                list.Add(Popular(obj, item));
            }
        }

        return list;
    }
}