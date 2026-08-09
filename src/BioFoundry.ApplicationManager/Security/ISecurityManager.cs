using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Security
{
    public interface ISecurityManager
    {
        XRelayCommand AddUser { get; }

        bool CanDeleteUser { get; set; }

        User CurrentUser { get; set; }

        XRelayCommand DeleteUser { get; }

        XRelayCommand EditUser { get; }

        bool LoggedIn { get; }

        User SelectedUser { get; set; }

        bool UserHasAdministrativeRights { get; }

        bool UserHasEditRights { get; }

        ObservableCollection<User> Users { get; set; }

        bool AuthenticateBeforeRun();

        void CheckExpirationOfPassword();

        bool Login();

        bool LoginIfNecessary();

        bool LoginIfNecessary(List<string> programArguments);

        void LogOff();

        void ManageUsers();

        User SwitchUser();

        bool TryLogin(string userName, string password);

        void UpdateFile();
    }
}
