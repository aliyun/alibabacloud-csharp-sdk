// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_aic20230930.Models
{
    public class BackupAndroidInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The list of instance IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("AndroidInstanceIdList")]
        [Validation(Required=false)]
        public List<string> AndroidInstanceIdList { get; set; }

        /// <summary>
        /// <para>The name of the backup file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abc</para>
        /// </summary>
        [NameInMap("BackupFileName")]
        [Validation(Required=false)]
        public string BackupFileName { get; set; }

        /// <summary>
        /// <para>The upload URL of the backup file.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("BackupFilePath")]
        [Validation(Required=false)]
        public string BackupFilePath { get; set; }

        /// <summary>
        /// <para>The full instance backup mode. This parameter is optional and specifies the backup method used for the full instance backup. Different methods have different instance version requirements. PARTIAL_FILE (default): if not specified, the system selects the method based on existing policies. FULL_FILE: full instance backup, which requires an image version later than 26.04 and Android 12, 14, or 17. FILE_SYSTEM: block-level file system image backup, which fully retains file system data to resolve application compatibility issues and requires an image version of 26.09 or later and Android 12 or 14. If the corresponding version requirements are not met, the default method is used. This parameter takes effect only for full instance backups of VM instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARTIAL_FILE</para>
        /// </summary>
        [NameInMap("BackupType")]
        [Validation(Required=false)]
        public string BackupType { get; set; }

        /// <summary>
        /// <para>The description of the full instance backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>this is a backup android instance</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of excluded application package names for full instance backup. Matched applications skip APK collection while user data is backed up as usual. If this parameter is not specified, no applications are excluded.</para>
        /// </summary>
        [NameInMap("ExcludeAppList")]
        [Validation(Required=false)]
        public List<string> ExcludeAppList { get; set; }

        /// <summary>
        /// <para>The backup region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss-cn-hangzhou-internal.aliyuncs.com</para>
        /// </summary>
        [NameInMap("UploadEndpoint")]
        [Validation(Required=false)]
        public string UploadEndpoint { get; set; }

    }

}
