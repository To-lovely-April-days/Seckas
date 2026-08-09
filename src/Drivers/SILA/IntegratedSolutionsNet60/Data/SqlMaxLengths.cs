using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    public abstract class SqlMaxLengths
    {
        public SqlMaxLengths()
        {
            this._Fields = new Hashtable();
            this._InitializeFailures = new StringCollection();
            this._WasInitialized = false;
            this.Reset();
        }


        public bool WasInitialized
        {
            get
            {
                return this._WasInitialized;
            }
        }


        public StringCollection Reset()
        {
            StringCollection stringCollection = new StringCollection();
            this._Fields.Clear();
            this._InitializeFailures.Clear();
            this._WasInitialized = false;
            foreach (FieldInfo fieldInfo in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
            {
                object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(SqlFieldLengthAttribute), false);
                if (customAttributes != null && customAttributes.Length > 0)
                {
                    this.ResetLengthField(fieldInfo, customAttributes[0] as SqlFieldLengthAttribute, stringCollection);
                }
                customAttributes = fieldInfo.GetCustomAttributes(typeof(SqlUserTypeLengthAttribute), false);
                if (customAttributes != null && customAttributes.Length > 0)
                {
                    this.ResetLengthField(fieldInfo, customAttributes[0] as SqlUserTypeLengthAttribute, stringCollection);
                }
            }
            return stringCollection;
        }

  
        private void ResetLengthField(FieldInfo fi, ISqlLengthAttribute attr, StringCollection checkList)
        {
            if (fi != null && attr != null)
            {
                string text = attr.AsCheckListItem();
                this._Fields[text] = fi;
                fi.SetValue(this, attr.DefaultLength);
                checkList.Add(text);
            }
        }


        public StringCollection Initialize(string connectionString)
        {
            StringCollection result;
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                result = this.Initialize(sqlConnection);
            }
            return result;
        }


        public StringCollection Initialize(SqlConnection connection)
        {
            StringCollection stringCollection = this.Reset();
            if (stringCollection.Count > 0)
            {
                SqlCommand sqlCommand = new SqlCommand("select domain_name, data_type, character_maximum_length from information_schema.domains", connection);
                using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                {
                    while (sqlDataReader.Read())
                    {
                        string typeName = sqlDataReader["domain_name"].ToString();
                        int length = Convert.ToInt32(sqlDataReader["character_maximum_length"]);
                        this.SetLengthField(new SqlUserTypeLengthAttribute(typeName, 0), length, stringCollection);
                    }
                }
            }
            if (stringCollection.Count > 0)
            {
                SqlCommand sqlCommand = new SqlCommand("select table_name, column_name, character_maximum_length from information_schema.columns where table_name != 'dtproperties' and data_type = 'varchar'", connection);
                using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                {
                    while (sqlDataReader.Read())
                    {
                        string tableName = sqlDataReader["table_name"].ToString();
                        string fieldName = sqlDataReader["column_name"].ToString();
                        int length = Convert.ToInt32(sqlDataReader["character_maximum_length"]);
                        this.SetLengthField(new SqlFieldLengthAttribute(tableName, fieldName, 0), length, stringCollection);
                    }
                }
            }
            this._InitializeFailures = stringCollection;
            this._WasInitialized = true;
            return stringCollection;
        }


        private void SetLengthField(ISqlLengthAttribute attr, int length, StringCollection checkList)
        {
            if (attr != null)
            {
                string text = attr.AsCheckListItem();
                if (this._Fields.ContainsKey(text))
                {
                    FieldInfo fieldInfo = this._Fields[text] as FieldInfo;
                    if (fieldInfo != null)
                    {
                        fieldInfo.SetValue(this, length);
                        checkList.Remove(text);
                    }
                }
            }
        }


        public string[] GetInitializeFailures()
        {
            if (!this._WasInitialized)
            {
                throw new InvalidOperationException("The database maximum field lengths have not been initialized.");
            }
            string[] array = new string[this._InitializeFailures.Count];
            this._InitializeFailures.CopyTo(array, 0);
            return array;
        }


        private const string SqlTypeLengthQueryString = "select domain_name, data_type, character_maximum_length from information_schema.domains";


        private const string SqlFieldLengthQueryString = "select table_name, column_name, character_maximum_length from information_schema.columns where table_name != 'dtproperties' and data_type = 'varchar'";

 
        private const string TableNameField = "table_name";


        private const string ColumnNameField = "column_name";


        private const string TypeNameField = "domain_name";


        private const string CharacterLengthField = "character_maximum_length";


        private bool _WasInitialized = false;


        private Hashtable _Fields;


        private StringCollection _InitializeFailures;
    }
}
