using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode { get; private set; } = enMode.AddNew;

        public int DetainID { get; private set; }
        public int LicenseID { get; private set; }
        public DateTime DetainDate { get; private set; }
        public decimal FineFees { get; private set; }

        public int CreatedByUserID { get; private set; }
        public clsUser CreatedByUserInfo { get; private set; }

        public bool IsReleased { get; private set; }
        public DateTime ReleaseDate { get; private set; }

        public int ReleasedByUserID { get; private set; }
        public clsUser ReleasedByUserInfo { get; private set; }

        public int ReleaseApplicationID { get; private set; }

        public clsDetainedLicense()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = DateTime.Now;
            FineFees = 0;
            CreatedByUserID = -1;
            IsReleased = false;
            ReleaseDate = DateTime.MaxValue;
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;

            Mode = enMode.AddNew;
        }

        public clsDetainedLicense(int detainID, int licenseID, DateTime detainDate, decimal fineFees, int createdByUserID, bool isReleased, DateTime releaseDate, int releasedByUserID, 
            int releaseApplicationID)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleaseApplicationID = releaseApplicationID;

            CreatedByUserInfo = clsUser.FindByUserID(CreatedByUserID);
            ReleasedByUserInfo = clsUser.FindByUserID(ReleasedByUserID);

            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            DetainID = clsDetainedLicenseData.AddNewDetainedLicense(LicenseID, DetainDate, FineFees, CreatedByUserID);

            return (DetainID != -1);
        }

        private bool _Update()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID);
        }

        public static clsDetainedLicense FindByID(int detainID)
        {
            int licenseID = -1, createdByUserID = -1, releasedByUserID = -1, releaseApplicationID = -1;
            DateTime detainDate = DateTime.MinValue, releaseDate = DateTime.MaxValue;
            decimal fineFees = 0;
            bool isReleased = false;

            bool isFound = clsDetainedLicenseData.GetDetainedLicenseInfoByID(detainID, ref licenseID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate, 
                ref releasedByUserID, ref releaseApplicationID);

            if (isFound)
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees, createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }
            else
            {
                return null;
            }
        }

        public static clsDetainedLicense FindByLicenseID(int licenseID)
        {
            int detainID = -1, createdByUserID = -1, releasedByUserID = -1, releaseApplicationID = -1;
            DateTime detainDate = DateTime.MinValue, releaseDate = DateTime.MaxValue;
            decimal fineFees = 0;
            bool isReleased = false;

            bool isFound = clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(licenseID, ref detainID, ref detainDate, ref fineFees, ref createdByUserID, ref isReleased, ref releaseDate,
                ref releasedByUserID, ref releaseApplicationID);

            if (isFound)
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees, createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _Update();

            }

            return false;
        }

        public static bool IsLicenseDetained(int licenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(licenseID);
        }

        public bool ReleaseDetainedLicense(int releasedByUserID, int releaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(DetainID, releasedByUserID, releaseApplicationID);
        }
    }
}