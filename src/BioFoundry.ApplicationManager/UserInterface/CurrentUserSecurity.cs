using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.UserInterface
{
    public class CurrentUserSecurity
    {
        private WindowsIdentity _currentUser;

        private WindowsPrincipal _currentPrincipal;

        public CurrentUserSecurity()
        {
            _currentUser = WindowsIdentity.GetCurrent();
            _currentPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
        }

        public bool HasAccess(DirectoryInfo directory, FileSystemRights right)
        {
            AuthorizationRuleCollection accessRules = directory.GetAccessControl().GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier));
            return HasFileOrDirectoryAccess(right, accessRules);
        }

        public bool HasAccess(FileInfo file, FileSystemRights right)
        {
            AuthorizationRuleCollection accessRules = file.GetAccessControl().GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier));
            return HasFileOrDirectoryAccess(right, accessRules);
        }

        private bool HasFileOrDirectoryAccess(FileSystemRights right, AuthorizationRuleCollection acl)
        {
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            for (int i = 0; i < acl.Count; i++)
            {
                FileSystemAccessRule fileSystemAccessRule = (FileSystemAccessRule)acl[i];
                if (!_currentUser.User.Equals(fileSystemAccessRule.IdentityReference) && !_currentPrincipal.IsInRole((SecurityIdentifier)fileSystemAccessRule.IdentityReference))
                {
                    continue;
                }

                if (fileSystemAccessRule.AccessControlType.Equals(AccessControlType.Deny))
                {
                    if ((fileSystemAccessRule.FileSystemRights & right) == right)
                    {
                        if (!fileSystemAccessRule.IsInherited)
                        {
                            return false;
                        }

                        flag3 = true;
                    }
                }
                else if (fileSystemAccessRule.AccessControlType.Equals(AccessControlType.Allow) && (fileSystemAccessRule.FileSystemRights & right) == right)
                {
                    if (fileSystemAccessRule.IsInherited)
                    {
                        flag2 = true;
                    }
                    else
                    {
                        flag = true;
                    }
                }
            }

            if (flag)
            {
                return true;
            }

            if (flag2)
            {
                return !flag3;
            }

            return false;
        }
    }
}
