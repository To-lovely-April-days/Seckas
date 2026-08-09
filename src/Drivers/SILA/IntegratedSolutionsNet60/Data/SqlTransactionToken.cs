using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60.Data
{
    public class SqlTransactionToken : ISqlTransactionToken, IDisposable
    {
        public SqlTransactionToken(SqlConnection connection) : this(connection, false)
        {
        }


        public SqlTransactionToken(SqlConnection connection, bool isConnectionOwner)
        {
            this.IsConnectionOwner = isConnectionOwner;
            this._Connection = connection;
            this.StartTransaction();
        }


        public SqlTransactionToken(string connectionString)
        {
            this.IsConnectionOwner = true;
            this._Connection = new SqlConnection(connectionString);
            this._Connection.Open();
            this.StartTransaction();
        }


        private void StartTransaction()
        {
            if (!SqlUtilities.IsOpenConnection(this._Connection))
            {
                throw new InvalidOperationException("Cannot perform a logical transaction without an open connection to the database.");
            }
            this._WasCommitted = false;
            try
            {
                this._Transaction = this._Connection.BeginTransaction();
            }
            catch
            {
                this._Transaction = null;
                if (this.IsConnectionOwner && SqlUtilities.IsOpenConnection(this._Connection))
                {
                    this._Connection.Close();
                    this._Connection = null;
                }
                throw;
            }
        }


        ~SqlTransactionToken()
        {
            this.Dispose(false);
        }


        public void Dispose()
        {
            this.Dispose(true);
        }


        protected virtual void Dispose(bool canDisposeManagedMembers)
        {
            if (canDisposeManagedMembers)
            {
                if (this._Transaction != null)
                {
                    if (!this._WasCommitted)
                    {
                        this._Transaction.Rollback();
                    }
                    this._Transaction.Dispose();
                    this._Transaction = null;
                }
                if (this._Connection != null)
                {
                    if (this.IsConnectionOwner)
                    {
                        this._Connection.Close();
                    }
                    this._Connection = null;
                }
            }
        }


        public SqlConnection Connection
        {
            get
            {
                return this._Connection;
            }
        }


        public SqlTransaction Transaction
        {
            get
            {
                if (this._WasCommitted)
                {
                    throw new InvalidOperationException("Cannot use the transaction after it has been committed.");
                }
                return this._Transaction;
            }
        }


        public bool IsConnectionOwner
        {
            get
            {
                return this._IsConnectionOwner;
            }
            set
            {
                this._IsConnectionOwner = value;
            }
        }


        public SqlCommand MakeStoredProcedure(string procedureName)
        {
            return SqlUtilities.MakeStoredProcedure(procedureName, this.Connection, this.Transaction);
        }


        public void CommitTransaction()
        {
            this._Transaction.Commit();
            this._WasCommitted = true;
        }


        public static void Validate(SqlTransactionToken token)
        {
            if (token == null)
            {
                throw new InvalidOperationException("Cannot perform a logical transaction without a transaction token.");
            }
            token.Validate();
        }


        protected virtual void Validate()
        {
            if (!SqlUtilities.IsOpenConnection(this.Connection))
            {
                throw new InvalidOperationException("Cannot perform a logical transaction without an open connection to the database.");
            }
            if (this.Transaction == null)
            {
                throw new InvalidOperationException("The logical transaction has already finished.");
            }
        }


        private SqlConnection _Connection;


        private SqlTransaction _Transaction;


        private bool _WasCommitted;


        private bool _IsConnectionOwner;
    }
}
