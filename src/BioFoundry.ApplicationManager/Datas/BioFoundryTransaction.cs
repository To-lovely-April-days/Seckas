using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class BioFoundryTransaction : IDisposable
    {
        public object TransactionLifetCycleLocker = new object();

        private bool CompletePrivate;

        private Stopwatch Stopwatch;

        public bool Complete
        {
            get
            {
                lock (TransactionLifetCycleLocker)
                {
                    return CompletePrivate;
                }
            }
            private set
            {
                if (CompletePrivate != value)
                {
                    CompletePrivate = value;
                }
            }
        }

        public DbTransaction BaseTransaction { get; private set; }

        public BioFoundryTransaction(DbTransaction transaction)
        {
            BaseTransaction = transaction;
        }

        public BioFoundryTransaction()
        {
        }

        public void Commit()
        {
        }

        public void Rollback()
        {
            lock (TransactionLifetCycleLocker)
            {
                BaseTransaction.Rollback();
                Complete = true;
            }
        }

        public void Dispose()
        {
        }
    }
}
