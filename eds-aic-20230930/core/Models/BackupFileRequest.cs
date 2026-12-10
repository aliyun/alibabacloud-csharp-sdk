// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_aic20230930.Models
{
    public class BackupFileRequest : TeaModel {
        /// <summary>
        /// <para>The list of instance IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("AndroidInstanceIdList")]
        [Validation(Required=false)]
        public List<string> AndroidInstanceIdList { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a full-device backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("BackupAll")]
        [Validation(Required=false)]
        public bool? BackupAll { get; set; }

        /// <summary>
        /// <para>The name of the backup file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyBackup</para>
        /// </summary>
        [NameInMap("BackupFileName")]
        [Validation(Required=false)]
        public string BackupFileName { get; set; }

        /// <summary>
        /// <para>The upload address of the backup file.</para>
        /// <remarks>
        /// <para>If you upload the file to an OSS bucket, call the describeBuckets operation to obtain the bucketName, and select ossObjectList to obtain the key. The key is the folder path in the OSS bucket. Concatenate them into <c>oss://${bucketName}/${key}</c>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("BackupFilePath")]
        [Validation(Required=false)]
        public string BackupFilePath { get; set; }

        /// <summary>
        /// <para>The full-device backup link mode (optional). Specifies the backup method used for full-device backup. Different methods have different instance version requirements. PARTIAL_FILE (default): if not specified, the system selects based on the existing policy. FULL_FILE: full-device backup, which requires image version &gt; 26.04 and Android system version 12, 14, or 17. FILE_SYSTEM: block-level file system image backup (fully retains file system data to resolve some app compatibility issues), which requires image version &gt;= 26.09 and Android system version 12 or 14. If the corresponding version requirements are not met, the default method is used. This parameter takes effect only for full-device backup of VM instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARTIAL_FILE</para>
        /// </summary>
        [NameInMap("BackupType")]
        [Validation(Required=false)]
        public string BackupType { get; set; }

        /// <summary>
        /// <para>The user-defined backup scripts (optional). If this parameter is not specified, all instances use the built-in scripts of the platform, and the behavior remains exactly the same as before. Each item represents a script: if TestInstanceIds is specified, only the instances in the list use this script (which must be a subset of AndroidInstanceIdList); if not specified, the script serves as the full fallback script for this task (a task can have at most one item without TestInstanceIds). The array limit is 11. Contact Wuying technical support to use this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;OssBucket&quot;:&quot;my-bucket&quot;,&quot;OssObjectKey&quot;:&quot;script/backup.sh&quot;,&quot;OssEndpoint&quot;:&quot;oss-cn-hangzhou-internal.aliyuncs.com&quot;,&quot;OssRegion&quot;:&quot;cn-hangzhou&quot;}]</para>
        /// </summary>
        [NameInMap("CustomScripts")]
        [Validation(Required=false)]
        public List<BackupFileRequestCustomScripts> CustomScripts { get; set; }
        public class BackupFileRequestCustomScripts : TeaModel {
            /// <summary>
            /// <para>The name of the user OSS bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-bucket</para>
            /// </summary>
            [NameInMap("OssBucket")]
            [Validation(Required=false)]
            public string OssBucket { get; set; }

            /// <summary>
            /// <para>The internal endpoint of the user OSS (must end with -internal.aliyuncs.com).</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss-cn-hangzhou-internal.aliyuncs.com</para>
            /// </summary>
            [NameInMap("OssEndpoint")]
            [Validation(Required=false)]
            public string OssEndpoint { get; set; }

            /// <summary>
            /// <para>The objectKey of the user OSS (the path of the script in the bucket).</para>
            /// 
            /// <b>Example:</b>
            /// <para>script/backup.sh</para>
            /// </summary>
            [NameInMap("OssObjectKey")]
            [Validation(Required=false)]
            public string OssObjectKey { get; set; }

            /// <summary>
            /// <para>The region of the user OSS bucket (must be the same as the instance region).</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("OssRegion")]
            [Validation(Required=false)]
            public string OssRegion { get; set; }

            /// <summary>
            /// <para>Optional. The list of instance IDs bound to this script, which must be a subset of the current AndroidInstanceIdList. If this parameter is not specified, the script serves as the full fallback script for this task. Maximum 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;acp-0n4k52uiyon472rq0&quot;]</para>
            /// </summary>
            [NameInMap("TestInstanceIds")]
            [Validation(Required=false)]
            public List<string> TestInstanceIds { get; set; }

        }

        /// <summary>
        /// <para>The description of the backup file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a request to back up /data</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of application package names excluded from full-device backup. For matched applications, only APK collection is skipped, and user data is backed up as usual. If this parameter is not specified, no applications are excluded.</para>
        /// </summary>
        [NameInMap("ExcludeAppList")]
        [Validation(Required=false)]
        public List<string> ExcludeAppList { get; set; }

        /// <summary>
        /// <para>The list of file paths in the Android container to exclude during backup.</para>
        /// </summary>
        [NameInMap("ExcludeSourceFilePathList")]
        [Validation(Required=false)]
        public List<string> ExcludeSourceFilePathList { get; set; }

        /// <summary>
        /// <para>The list of application package names to back up.</para>
        /// </summary>
        [NameInMap("SourceAppList")]
        [Validation(Required=false)]
        public List<string> SourceAppList { get; set; }

        /// <summary>
        /// <para>The list of file paths to back up.</para>
        /// </summary>
        [NameInMap("SourceFilePathList")]
        [Validation(Required=false)]
        public List<string> SourceFilePathList { get; set; }

        /// <summary>
        /// <para>The domain name of the backup address.</para>
        /// <remarks>
        /// <para>If you upload the file to an OSS bucket, call the describeBuckets operation to obtain the bucket. If the cloud phone and the bucket are in the same region, obtain the intranetEndpoint field. If they are in different regions, obtain the extranetEndpoint field.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>oss-cn-shanghai-internal.aliyuncs.com</para>
        /// </summary>
        [NameInMap("UploadEndpoint")]
        [Validation(Required=false)]
        public string UploadEndpoint { get; set; }

        /// <summary>
        /// <para>The backup type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("UploadType")]
        [Validation(Required=false)]
        public string UploadType { get; set; }

    }

}
