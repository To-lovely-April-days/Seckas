using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    public abstract class SqlUtilities : SqlUtilitiesBase
    {
        private SqlUtilities()
        {
        }


        public static string ConvertForLikeComparision(string value, bool isForPartialMatch)
        {
            value = SqlUtilitiesBase.EscapeSingleQuotes(value);
            value = value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            string result;
            if (isForPartialMatch)
            {
                result = string.Format("%{0}%", value);
            }
            else
            {
                result = value;
            }
            return result;
        }

 
        public static object ReadField(SqlDataReader reader, string fieldName, bool allowNull)
        {
            if (reader == null)
            {
                throw new ArgumentNullException("reader");
            }
            if (fieldName == null)
            {
                throw new ArgumentNullException("fieldName");
            }
            if (reader.IsClosed)
            {
                throw new ArgumentException("The SqlDataReader is closed.", "reader");
            }
            if (!reader.HasRows)
            {
                throw new ArgumentException("The SqlDataReader does not have any rows.", "reader");
            }
            object obj;
            try
            {
                obj = reader[fieldName];
            }
            catch (IndexOutOfRangeException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader does not have a field named '{0}'.", fieldName), "fieldName", innerException);
            }
            object result;
            if (obj is DBNull)
            {
                if (!allowNull)
                {
                    throw new ArgumentException(string.Format("The SqlDataReader has a null value in the field named '{0}'.", fieldName), "allowNulls");
                }
                result = null;
            }
            else
            {
                result = obj;
            }
            return result;
        }


        public static int ReadInteger(SqlDataReader reader, string fieldName)
        {
            object value = SqlUtilities.ReadField(reader, fieldName, false);
            int result;
            try
            {
                result = GeneralUtilities.ConvertToInt32(value);
            }
            catch (InvalidCastException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader has a non-integer value in the field named '{0}'.", fieldName), "fieldName", innerException);
            }
            return result;
        }


        public static double ReadDouble(SqlDataReader reader, string fieldName)
        {
            object value = SqlUtilities.ReadField(reader, fieldName, false);
            double result;
            try
            {
                result = Convert.ToDouble(value);
            }
            catch (InvalidCastException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader has a non-double value in the field named '{0}'.", fieldName), "fieldName", innerException);
            }
            return result;
        }

 
        public static SqlInt32 ReadSqlInteger(SqlDataReader reader, string fieldName)
        {
            object obj = SqlUtilities.ReadField(reader, fieldName, true);
            SqlInt32 result;
            try
            {
                if (obj == null)
                {
                    result = SqlInt32.Null;
                }
                else
                {
                    result = GeneralUtilities.ConvertToInt32(obj);
                }
            }
            catch (InvalidCastException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader has a non-integer value in the field named '{0}'.", fieldName), "fieldName", innerException);
            }
            return result;
        }


        public static string ReadString(SqlDataReader reader, string fieldName)
        {
            return SqlUtilities.ReadString(reader, fieldName, false);
        }


        public static string ReadString(SqlDataReader reader, string fieldName, bool allowNull)
        {
            object obj = SqlUtilities.ReadField(reader, fieldName, allowNull);
            string result;
            if (obj == null)
            {
                result = null;
            }
            else
            {
                result = obj.ToString();
            }
            return result;
        }


        public static bool ReadBoolean(SqlDataReader reader, string fieldName)
        {
            object value = SqlUtilities.ReadField(reader, fieldName, false);
            bool result;
            try
            {
                result = Convert.ToBoolean(value);
            }
            catch (InvalidCastException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader has a non-boolean value in the field named '{0}'.", fieldName), "fieldName", innerException);
            }
            return result;
        }


        public static DateTime ReadDateTime(SqlDataReader reader, string fieldName)
        {
            object value = SqlUtilities.ReadField(reader, fieldName, false);
            DateTime result;
            try
            {
                result = Convert.ToDateTime(value);
            }
            catch (InvalidCastException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader has a non-datetime value in the field named '{0}'.", fieldName), "fieldName", innerException);
            }
            return result;
        }


        public static byte[] ReadByteArray(SqlDataReader reader, string fieldName)
        {
            object obj = SqlUtilities.ReadField(reader, fieldName, false);
            byte[] result;
            try
            {
                result = (byte[])obj;
            }
            catch (InvalidCastException innerException)
            {
                throw new ArgumentException(string.Format("The SqlDataReader has a non-byte array value in the field named '{0}'.", fieldName), "fieldName", innerException);
            }
            return result;
        }


        public static SqlCommand MakeStoredProcedure(string procedureName, SqlConnection connection)
        {
            return SqlUtilities.MakeStoredProcedure(procedureName, connection, null);
        }


        public static SqlCommand MakeStoredProcedure(string procedureName, SqlConnection connection, SqlTransaction transaction)
        {
            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            SqlCommand sqlCommand = new SqlCommand(procedureName, connection);
            if (transaction != null)
            {
                sqlCommand.Transaction = transaction;
            }
            sqlCommand.CommandType = CommandType.StoredProcedure;
            return sqlCommand;
        }


        public static SqlParameter AddParameter(SqlCommand command, string parameterName, object parameterValue, SqlDbType parameterType)
        {
            return command.Parameters.Add(SqlUtilities.MakeParameter(parameterName, parameterValue, parameterType));
        }


        public static SqlParameter AddParameter(SqlCommand command, string parameterName, object parameterValue, SqlDbType parameterType, int parameterSize)
        {
            return command.Parameters.Add(SqlUtilities.MakeParameter(parameterName, parameterValue, parameterType, parameterSize));
        }


        public static SqlParameter MakeParameter(string parameterName, object parameterValue, SqlDbType parameterType)
        {
            return new SqlParameter(parameterName, parameterType)
            {
                Value = parameterValue
            };
        }


        public static SqlParameter MakeParameter(string parameterName, object parameterValue, SqlDbType parameterType, int parameterSize)
        {
            SqlParameter sqlParameter = SqlUtilities.MakeParameter(parameterName, parameterValue, parameterType);
            sqlParameter.Size = parameterSize;
            return sqlParameter;
        }


        public static bool ConnectionStateMatches(SqlConnection connection, ConnectionState state)
        {
            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }
            return (connection.State & state) == state;
        }


        public static bool ConnectionStateMatchesAll(SqlConnection connection, params ConnectionState[] states)
        {
            if (states == null)
            {
                states = new ConnectionState[0];
            }
            for (int i = 0; i < states.Length; i++)
            {
                if (!SqlUtilities.ConnectionStateMatches(connection, states[i]))
                {
                    return false;
                }
            }
            return true;
        }


        public static bool ConnectionStateMatchesAny(SqlConnection connection, params ConnectionState[] states)
        {
            if (states == null)
            {
                states = new ConnectionState[0];
            }
            for (int i = 0; i < states.Length; i++)
            {
                if (SqlUtilities.ConnectionStateMatches(connection, states[i]))
                {
                    return true;
                }
            }
            return false;
        }


        public static bool IsOpenConnection(SqlConnection connection)
        {
            return connection != null && SqlUtilities.ConnectionStateMatches(connection, ConnectionState.Open) && !SqlUtilities.ConnectionStateMatchesAny(connection, new ConnectionState[]
            {
                ConnectionState.Broken,
                ConnectionState.Executing,
                ConnectionState.Fetching
            });
        }
    }
}
