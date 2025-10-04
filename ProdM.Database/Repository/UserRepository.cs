using System.Data;
using ProdM.Database.Context;
using ProdM.Database.Repository.Base;
using ProdM.Domain.Entity.User;

namespace ProdM.Database.Repository;

public sealed class UserRepository : BaseRepository<Users>
{
    public async Task<Users> GetByAccount(int accountId)
    {
        try
        {
            string sql = $@"SELECT * FROM ""Users"" WHERE ""AccountId"" = {accountId}";
            DataTable dt = await PostgresContext.GetSql(sql);

            var user = PopularRecord(new Users(), dt);
            user.Pwd = "***";

            return user;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    public async Task<Users> GetUser(int userId)
    {
        try
        {
            string sql = $@"SELECT u.""UserId"", u.""AccountId"", u.""Name"", u.""Mail"", u.""Master"", u.""Pwd"", u.""Active"" 
                               FROM ""Users"" u 
                               WHERE ""UserId"" = {userId}";

            DataTable dt = await PostgresContext.GetSql(sql);
            return PopularRecord(new Users(), dt);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public async Task<Users> GetUser(Users user)
    {
        try
        {
            string sql = $@"SELECT * FROM ""Users"" WHERE ""Active"" = 1 AND ""Mail"" = '{user.Mail}' AND ""Pwd"" = '{user.Pwd}'";
            DataTable dr = await PostgresContext.GetSql(sql);
                
            if (dr.Rows.Count > 0)
            {
                user.UserId = Convert.ToInt32(dr.Rows[0]["UserId"]);
                user.Name = dr.Rows[0]["Name"].ToString();
                user.AccountId = Convert.ToInt32(dr.Rows[0]["AccountId"]);
                user.Master = Convert.ToInt32(dr.Rows[0]["Master"]);

                return user;
            }

            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }



    public async Task<bool> MailAlreadyExists(string mail)
    {
        try
        {
            int amount;
            string sql = $@"SELECT COUNT(""Mail"") AS amount FROM ""Users"" WHERE ""Mail"" = '{mail}'";
            DataTable dr = await PostgresContext.GetSql(sql);

            if (dr.Rows.Count > 0)
            {
                amount = Convert.ToInt32(dr.Rows[0]["amount"]);
                return amount > 0;
            }

            return false;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}