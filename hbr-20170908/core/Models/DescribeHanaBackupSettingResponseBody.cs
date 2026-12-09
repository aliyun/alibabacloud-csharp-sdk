// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribeHanaBackupSettingResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The backup settings.</para>
        /// </summary>
        [NameInMap("HanaBackupSetting")]
        [Validation(Required=false)]
        public DescribeHanaBackupSettingResponseBodyHanaBackupSetting HanaBackupSetting { get; set; }
        public class DescribeHanaBackupSettingResponseBodyHanaBackupSetting : TeaModel {
            /// <summary>
            /// <para>The configuration file for catalog backups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/sap/SID/SYS/global/hdb/opt/hdbconfig/param</para>
            /// </summary>
            [NameInMap("CatalogBackupParameterFile")]
            [Validation(Required=false)]
            public string CatalogBackupParameterFile { get; set; }

            /// <summary>
            /// <para>Indicates whether Backint is used for catalog backups. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Backint is used.</description></item>
            /// <item><description>false: Backint is not used.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CatalogBackupUsingBackint")]
            [Validation(Required=false)]
            public bool? CatalogBackupUsingBackint { get; set; }

            /// <summary>
            /// <para>The configuration file for data backups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/sap/SID/SYS/global/hdb/opt/hdbconfig/param</para>
            /// </summary>
            [NameInMap("DataBackupParameterFile")]
            [Validation(Required=false)]
            public string DataBackupParameterFile { get; set; }

            /// <summary>
            /// <para>The name of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SYSTEMDB</para>
            /// </summary>
            [NameInMap("DatabaseName")]
            [Validation(Required=false)]
            public string DatabaseName { get; set; }

            /// <summary>
            /// <para>Indicates whether automatic log backup is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Automatic log backup is enabled.</description></item>
            /// <item><description><b>false</b>: Automatic log backup is not enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAutoLogBackup")]
            [Validation(Required=false)]
            public bool? EnableAutoLogBackup { get; set; }

            /// <summary>
            /// <para>The configuration file for log backups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/usr/sap/SID/SYS/global/hdb/opt/hdbconfig/param</para>
            /// </summary>
            [NameInMap("LogBackupParameterFile")]
            [Validation(Required=false)]
            public string LogBackupParameterFile { get; set; }

            /// <summary>
            /// <para>The log backup time interval, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>900</para>
            /// </summary>
            [NameInMap("LogBackupTimeout")]
            [Validation(Required=false)]
            public long? LogBackupTimeout { get; set; }

            /// <summary>
            /// <para>Indicates whether log backups are stored in Backint. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Log backups are stored in Backint.</description></item>
            /// <item><description>false: Log backups are not stored in Backint.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("LogBackupUsingBackint")]
            [Validation(Required=false)]
            public bool? LogBackupUsingBackint { get; set; }

        }

        /// <summary>
        /// <para>The returned message. If the request is successful, &quot;successful&quot; is returned. If an error occurs, the corresponding error message is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9D0DB5BC-5071-5ADF-BCD1-14EBB0C17C54</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Successful.</description></item>
        /// <item><description>false: Failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
