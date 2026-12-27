using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayers
{
    public class clsUserDataAccess
    {
        public static bool GetUserById(short UserID, ref short PersonID,ref string UserName, ref string Password
            , ref bool IsActive)
        {
            bool isfound = false;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"select * from Users where UserID=@UserID";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    PersonID = Convert.ToInt16(reader["PersonID"]);
                    IsActive = (bool)reader["IsActive"];
                    isfound = true;
                }
                else
                    isfound = false;
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);

            }
            finally
            {
                con.Close();
            }
            return isfound;
        }

        public static short AddNewUser(short PersonID, string UserName,  string Password,  bool IsActive)
        {
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Insert into Users (PersonID,UserName,Password,IsActive)
                    values(@PersonID,@UserName,@Password,@IsActive)
                    select scope_identity()";

            short NewUserID = -1;
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                con.Open();
            object obj = cmd.ExecuteScalar();
                NewUserID = (obj != null && short.TryParse(obj.ToString(), out short result) ? result : (short)-1);
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("error: " + ex);
            }
            finally
            {
                con.Close();
            }
            return NewUserID;
        }


        public static bool UpdateUser(short UserID,short PersonID, string UserName, string Password, bool IsActive)
        {
            short AffectedRows = 0;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Users
                 SET PersonID = @PersonID,
                     UserName = @UserName,
                     Password = @Password,
                     IsActive = @IsActive
                 WHERE UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query,con );

            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                con.Open();
                AffectedRows= (short)cmd.ExecuteNonQuery();

            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex);
            }
            finally
            {
                con.Close();
            }
            return (AffectedRows > 0);

        }
        public static bool DeleteUser(short UserID)
        {
            short AffectedRows = 0;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "delete users where @UserID=UserID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                con.Open();
                AffectedRows = (short)cmd.ExecuteNonQuery();
                
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("error: " + ex);
            }
            finally
            {
                con.Close();
            }
            return AffectedRows > 0;
        }

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select Users.UserID,Users.PersonID,FullName=People.FirstName + ' '" +
                "+ People.SecondName + ' ' + ISNULL(People.ThirdName + ' ','') +People.LastName," +
                "Users.UserName , Users.IsActive from Users INNER JOIN People " +
                "ON Users.PersonID= People.PersonID";   

            SqlCommand cmd = new SqlCommand(query, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load( reader);
                }
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public static bool IsUserNameTaken(string Username)
        {
            bool isTaken = false;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select 1 from Users where Username= @Username";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", Username);

            try
            {
                con.Open();
                object obj = cmd.ExecuteScalar();
                isTaken = (obj != null);   
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return isTaken;
       
    }
        public static bool IsPersonHasUser(short PersonID)
        {
            bool HasPerson = false;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "select 1 from Users where PersonID= @PersonID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                con.Open();
                object obj = cmd.ExecuteScalar();
                HasPerson = (obj != null);
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);

            }
            finally
            {
                con.Close();
            }
            return HasPerson;
        }


    }
}
