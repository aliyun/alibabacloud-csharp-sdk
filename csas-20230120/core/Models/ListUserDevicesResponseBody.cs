// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class ListUserDevicesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of endpoint devices.</para>
        /// </summary>
        [NameInMap("Devices")]
        [Validation(Required=false)]
        public List<ListUserDevicesResponseBodyDevices> Devices { get; set; }
        public class ListUserDevicesResponseBodyDevices : TeaModel {
            /// <summary>
            /// <para>The client status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Online</b>: Online.</description></item>
            /// <item><description><b>Offline</b>: Offline.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Online</para>
            /// </summary>
            [NameInMap("AppStatus")]
            [Validation(Required=false)]
            public string AppStatus { get; set; }

            /// <summary>
            /// <para>The client version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.2.0</para>
            /// </summary>
            [NameInMap("AppVersion")]
            [Validation(Required=false)]
            public string AppVersion { get; set; }

            /// <summary>
            /// <para>The auto-login status of the client.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("AutoLoginStatus")]
            [Validation(Required=false)]
            public string AutoLoginStatus { get; set; }

            /// <summary>
            /// <para>The CPU model of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Apple M1</para>
            /// </summary>
            [NameInMap("CPU")]
            [Validation(Required=false)]
            public string CPU { get; set; }

            /// <summary>
            /// <para>The city to which the public IP address belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hangzhou City</para>
            /// </summary>
            [NameInMap("City")]
            [Validation(Required=false)]
            public string City { get; set; }

            /// <summary>
            /// <para>The city in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Beijing City</para>
            /// </summary>
            [NameInMap("CityEn")]
            [Validation(Required=false)]
            public string CityEn { get; set; }

            /// <summary>
            /// <para>The city in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>北京市</para>
            /// </summary>
            [NameInMap("CityZh")]
            [Validation(Required=false)]
            public string CityZh { get; set; }

            /// <summary>
            /// <para>The continent to which the public IP address belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Asia</para>
            /// </summary>
            [NameInMap("Continent")]
            [Validation(Required=false)]
            public string Continent { get; set; }

            /// <summary>
            /// <para>The continent in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Asia</para>
            /// </summary>
            [NameInMap("ContinentEn")]
            [Validation(Required=false)]
            public string ContinentEn { get; set; }

            /// <summary>
            /// <para>The continent in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>亚洲</para>
            /// </summary>
            [NameInMap("ContinentZh")]
            [Validation(Required=false)]
            public string ContinentZh { get; set; }

            /// <summary>
            /// <para>The country to which the public IP address belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China</para>
            /// </summary>
            [NameInMap("Country")]
            [Validation(Required=false)]
            public string Country { get; set; }

            /// <summary>
            /// <para>The country in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China</para>
            /// </summary>
            [NameInMap("CountryEn")]
            [Validation(Required=false)]
            public string CountryEn { get; set; }

            /// <summary>
            /// <para>The country in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>中国</para>
            /// </summary>
            [NameInMap("CountryZh")]
            [Validation(Required=false)]
            public string CountryZh { get; set; }

            /// <summary>
            /// <para>The registration time of the endpoint device. Format: YYYY-MM-DD HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-07-17 18:46:55</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The department to which the user belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test Department</para>
            /// </summary>
            [NameInMap("Department")]
            [Validation(Required=false)]
            public string Department { get; set; }

            /// <summary>
            /// <para>The ownership of the endpoint device. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Personal</b>: Personal device.</description></item>
            /// <item><description><b>Company</b>: Corporate device.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Company</para>
            /// </summary>
            [NameInMap("DeviceBelong")]
            [Validation(Required=false)]
            public string DeviceBelong { get; set; }

            /// <summary>
            /// <para>The model of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MacBookPro17,1</para>
            /// </summary>
            [NameInMap("DeviceModel")]
            [Validation(Required=false)]
            public string DeviceModel { get; set; }

            /// <summary>
            /// <para>The status of the endpoint device. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Online</b>: Online.</description></item>
            /// <item><description><b>Offline</b>: Offline.</description></item>
            /// <item><description><b>LongTermOffline</b>: Long-term offline.</description></item>
            /// <item><description><b>Locked</b>: Locked.</description></item>
            /// <item><description><b>Lost</b>: Reported as lost.</description></item>
            /// <item><description><b>Unbound</b>: Unbound.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Online</para>
            /// </summary>
            [NameInMap("DeviceStatus")]
            [Validation(Required=false)]
            public string DeviceStatus { get; set; }

            /// <summary>
            /// <para>The ID of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>36efa42d-2c32-c4dc-e3fc-8541e33a****</para>
            /// </summary>
            [NameInMap("DeviceTag")]
            [Validation(Required=false)]
            public string DeviceTag { get; set; }

            /// <summary>
            /// <para>The operating system type of the endpoint device. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Windows</b>: Windows.</description></item>
            /// <item><description><b>macOS</b>: macOS.</description></item>
            /// <item><description><b>Linux</b>: Linux.</description></item>
            /// <item><description><b>Android</b>: Android.</description></item>
            /// <item><description><b>iOS</b>: iOS.</description></item>
            /// <item><description><b>Windows_Wuying</b>: WUYING Workspace.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Windows</para>
            /// </summary>
            [NameInMap("DeviceType")]
            [Validation(Required=false)]
            public string DeviceType { get; set; }

            /// <summary>
            /// <para>The operating system version of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3.5.1</para>
            /// </summary>
            [NameInMap("DeviceVersion")]
            [Validation(Required=false)]
            public string DeviceVersion { get; set; }

            /// <summary>
            /// <para>The disk model of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>APPLE SSD AP0512Q Media</para>
            /// </summary>
            [NameInMap("Disk")]
            [Validation(Required=false)]
            public string Disk { get; set; }

            /// <summary>
            /// <para>The disk encryption status of the user endpoint device. Valid values: Unsupported (not supported), Unencrypted (not encrypted), Encrypting (encrypting), Encrypted (encrypted), and EncryptFailed (encryption failed). If the status is not reported, is null, or is unknown, Unencrypted is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Unsupported</para>
            /// </summary>
            [NameInMap("DiskEncryptStatus")]
            [Validation(Required=false)]
            public string DiskEncryptStatus { get; set; }

            /// <summary>
            /// <para>The reason why disk encryption failed or is not supported on the user endpoint device. This reason is returned only when DiskEncryptStatus is Unsupported or EncryptFailed. For other statuses, an empty string is returned. Maximum length: 512 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The current operating system version does not support BitLocker</para>
            /// </summary>
            [NameInMap("DiskEncryptStatusReason")]
            [Validation(Required=false)]
            public string DiskEncryptStatusReason { get; set; }

            /// <summary>
            /// <para>The office data protection status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: Enabled.</description></item>
            /// <item><description><b>Disabled</b>: Disabled.</description></item>
            /// <item><description><b>Unprovisioned</b>: Unprovisioned.</description></item>
            /// <item><description><b>Unauthorized</b>: Unauthorized.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("DlpStatus")]
            [Validation(Required=false)]
            public string DlpStatus { get; set; }

            /// <summary>
            /// <para>The anti-intrusion status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: Enabled.</description></item>
            /// <item><description><b>Disabled</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("EdrStatus")]
            [Validation(Required=false)]
            public string EdrStatus { get; set; }

            /// <summary>
            /// <para>The list of full department paths.</para>
            /// </summary>
            [NameInMap("FullDepartment")]
            [Validation(Required=false)]
            public List<string> FullDepartment { get; set; }

            /// <summary>
            /// <para>The name of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>win10-64bit</para>
            /// </summary>
            [NameInMap("Hostname")]
            [Validation(Required=false)]
            public string Hostname { get; set; }

            /// <summary>
            /// <para>The Internet access status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: Enabled.</description></item>
            /// <item><description><b>Disabled</b>: Disabled.</description></item>
            /// <item><description><b>Unprovisioned</b>: Unprovisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("IaStatus")]
            [Validation(Required=false)]
            public string IaStatus { get; set; }

            /// <summary>
            /// <para>The internal IP address of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.XX.XX</para>
            /// </summary>
            [NameInMap("InnerIP")]
            [Validation(Required=false)]
            public string InnerIP { get; set; }

            /// <summary>
            /// <para>Indicates whether the device is added to an Active Directory (AD) domain.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("JoinAdDomain")]
            [Validation(Required=false)]
            public bool? JoinAdDomain { get; set; }

            /// <summary>
            /// <para>The MAC address of the endpoint device.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00:16:XX:XX:7c:46</para>
            /// </summary>
            [NameInMap("Mac")]
            [Validation(Required=false)]
            public string Mac { get; set; }

            /// <summary>
            /// <para>The IDs of the matched device groups.</para>
            /// </summary>
            [NameInMap("MatchDeviceGroupIds")]
            [Validation(Required=false)]
            public List<string> MatchDeviceGroupIds { get; set; }

            /// <summary>
            /// <para>The memory capacity of the endpoint device. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16</para>
            /// </summary>
            [NameInMap("Memory")]
            [Validation(Required=false)]
            public string Memory { get; set; }

            /// <summary>
            /// <para>The network access control status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: Enabled.</description></item>
            /// <item><description><b>Disabled</b>: Disabled.</description></item>
            /// <item><description><b>Unprovisioned</b>: Unprovisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("NacStatus")]
            [Validation(Required=false)]
            public string NacStatus { get; set; }

            /// <summary>
            /// <para>The list of network interface cards (NICs) on the endpoint.</para>
            /// </summary>
            [NameInMap("NetInterfaceInfo")]
            [Validation(Required=false)]
            public List<ListUserDevicesResponseBodyDevicesNetInterfaceInfo> NetInterfaceInfo { get; set; }
            public class ListUserDevicesResponseBodyDevicesNetInterfaceInfo : TeaModel {
                /// <summary>
                /// <para>The MAC address of the NIC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>00:16:XX:XX:7c:46</para>
                /// </summary>
                [NameInMap("Mac")]
                [Validation(Required=false)]
                public string Mac { get; set; }

                /// <summary>
                /// <para>The name of the NIC. Windows returns the device description of the NIC, while macOS and Linux return the network interface name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eth0</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The internal network access status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Enabled</b>: Enabled.</description></item>
            /// <item><description><b>Disabled</b>: Disabled.</description></item>
            /// <item><description><b>Unprovisioned</b>: Unprovisioned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("PaStatus")]
            [Validation(Required=false)]
            public string PaStatus { get; set; }

            /// <summary>
            /// <para>The province to which the public IP address belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhejiang</para>
            /// </summary>
            [NameInMap("Province")]
            [Validation(Required=false)]
            public string Province { get; set; }

            /// <summary>
            /// <para>The province in English.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Beijing</para>
            /// </summary>
            [NameInMap("ProvinceEn")]
            [Validation(Required=false)]
            public string ProvinceEn { get; set; }

            /// <summary>
            /// <para>The province in Chinese.</para>
            /// 
            /// <b>Example:</b>
            /// <para>北京市</para>
            /// </summary>
            [NameInMap("ProvinceZh")]
            [Validation(Required=false)]
            public string ProvinceZh { get; set; }

            /// <summary>
            /// <para>The user ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>su_e8f218fb171edd167c2ad917d21f53148bdefc510ca1f3c3cc0249d3643d****</para>
            /// </summary>
            [NameInMap("SaseUserId")]
            [Validation(Required=false)]
            public string SaseUserId { get; set; }

            /// <summary>
            /// <para>Specifies whether sharing is enabled for the device. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Enabled.</description></item>
            /// <item><description><b>false</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SharingStatus")]
            [Validation(Required=false)]
            public bool? SharingStatus { get; set; }

            /// <summary>
            /// <para>The serial number of the baseboard.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PJGGU00WBD****</para>
            /// </summary>
            [NameInMap("SnBaseBoard")]
            [Validation(Required=false)]
            public string SnBaseBoard { get; set; }

            /// <summary>
            /// <para>The serial number of the BIOS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5CG003****</para>
            /// </summary>
            [NameInMap("SnBios")]
            [Validation(Required=false)]
            public string SnBios { get; set; }

            /// <summary>
            /// <para>The serial number of the disk drive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WD-WXR1A99A****</para>
            /// </summary>
            [NameInMap("SnDiskDrive")]
            [Validation(Required=false)]
            public string SnDiskDrive { get; set; }

            /// <summary>
            /// <para>The serial number of the processor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BFEBFBFF0008****</para>
            /// </summary>
            [NameInMap("SnProcessor")]
            [Validation(Required=false)]
            public string SnProcessor { get; set; }

            /// <summary>
            /// <para>The system serial number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KVN9C9****</para>
            /// </summary>
            [NameInMap("SnSystem")]
            [Validation(Required=false)]
            public string SnSystem { get; set; }

            /// <summary>
            /// <para>The logon IP address of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11.49.XX.XX</para>
            /// </summary>
            [NameInMap("SrcIP")]
            [Validation(Required=false)]
            public string SrcIP { get; set; }

            /// <summary>
            /// <para>The last time the endpoint was online, in the YYYY-MM-DD HH:mm:ss format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-08-24 19:04:42</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The username.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Mr. Wang</para>
            /// </summary>
            [NameInMap("Username")]
            [Validation(Required=false)]
            public string Username { get; set; }

            /// <summary>
            /// <para>The name of the office zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test Office Zone</para>
            /// </summary>
            [NameInMap("Workshop")]
            [Validation(Required=false)]
            public string Workshop { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5FEF5CFA-14CC-5DE5-BD1F-AFFE0996E71D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of endpoints.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalNum")]
        [Validation(Required=false)]
        public long? TotalNum { get; set; }

    }

}
