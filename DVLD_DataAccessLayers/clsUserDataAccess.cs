using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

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
        public static short GetUserIDbyUsername(string Username)
        {
            short UserID = -1;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT UserID from USERS WHERE Username=@Username
                        SELECT SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username", Username);

            try
            {
                con.Open();
                object obj = cmd.ExecuteScalar();
                UserID = (obj != null&&short.TryParse(obj.ToString(),out short ID)?ID:(short)-1);

            }
            catch (Exception ex)
            {

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
            }

            return UserID;
        }
        public static bool IsUsernameExist(string Username)
        {
            bool isfound = false;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT 1 from USERS WHERE Username=@Username";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username", Username);

            try
            {
                con.Open();
                object obj = cmd.ExecuteScalar();
                isfound=(obj != null);
                 
            }
            catch(Exception ex)
            {

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
            }

            return isfound;
        }
        public static bool IsPasswordCorrect(string Username,string Password)
        {
            bool isfound = false;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT 1 from USERS WHERE Username=@Username and Password=@Password";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Password", Password);

            try
            {
                con.Open();
                object obj = cmd.ExecuteScalar();
                isfound = (obj != null);

            }
            catch (Exception ex)
            {

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
            }

            return isfound;
        }
        public static bool IsUserActive(string Username)
        {
            bool isfound = false;
            SqlConnection con = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT 1 from USERS WHERE Username=@Username and IsActive=1";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username", Username);

            try
            {
                con.Open();
                object obj = cmd.ExecuteScalar();
                isfound = (obj != null);

            }
            catch (Exception ex)
            {

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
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

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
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

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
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

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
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

                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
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
